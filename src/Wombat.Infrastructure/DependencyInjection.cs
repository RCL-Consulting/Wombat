using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Wombat.Application.Audit;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Activities.Services;
using Wombat.Application.Features.Reporting;
using Wombat.Application.Scheduling;
using Wombat.Application.Features.DataRights;
using Wombat.Application.Features.DataRights.Commands;
using Wombat.Application.Features.DataRights.Queries;
using Wombat.Infrastructure.Activities;
using Wombat.Infrastructure.Audit;
using Wombat.Infrastructure.Email;
using Wombat.Infrastructure.Invitations;
using Wombat.Infrastructure.MultiSourceFeedback;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Infrastructure.Identity;
using Wombat.Infrastructure.Persistence;
using Wombat.Infrastructure.Reporting;
using Wombat.Infrastructure.Scheduling;
using Wombat.Infrastructure.DataRights;
using Wombat.Infrastructure.Scheduling.Jobs;

namespace Wombat.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found. Configure ConnectionStrings:DefaultConnection before starting the app.");
        }

        services.Configure<WombatOptions>(configuration.GetSection(WombatOptions.SectionName));
        services.Configure<DashboardThresholds>(configuration.GetSection(DashboardThresholds.SectionName));
        services.Configure<SsoOptions>(configuration.GetSection(SsoOptions.SectionName));

        services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IAuditWriter, AuditWriter>();
        services.AddScoped<IAuditContextProvider, HttpAuditContextProvider>();

        services.AddIdentity<WombatIdentityUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 12;
            options.Password.RequiredUniqueChars = 4;
            options.SignIn.RequireConfirmedAccount = false;

            // Per-account brute-force protection. The login endpoint passes
            // lockoutOnFailure: true, so these bounds are what actually apply.
            // Enabled for every new user, including the seeded administrator.
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);

            // The password reset's tokens are the reset link's own provider's, so their lifespan is the link's hour, not
            // the day of Identity's default provider (T340; PasswordResetTokenProvider).
            options.Tokens.PasswordResetTokenProvider = PasswordResetTokenProvider.ProviderName;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddClaimsPrincipalFactory<WombatUserClaimsPrincipalFactory>()
        // A password rule's words are Wombat's, one sentence per rule, wherever Identity's errors are read (T339, flow 02).
        .AddErrorDescriber<WombatIdentityErrorDescriber>()
        .AddDefaultTokenProviders()
        .AddTokenProvider<PasswordResetTokenProvider>(PasswordResetTokenProvider.ProviderName);

        services.ConfigureApplicationCookie(options =>
        {
            // A __Host- cookie (T287), as the external cookie is (ExternalSignInCookie): taken by a browser only from this
            // host, over a secure connection, for the whole site, with no Domain, so another rcl.co.za subdomain cannot
            // plant a sign-in under its name. The prefix requires Secure, so it is issued Secure always; behind Caddy the
            // request is HTTPS (forwarded headers), and a browser treats http://localhost as a secure origin.
            options.Cookie.Name = AppCookies.SignIn;
            options.Cookie.Path = "/";
            options.Cookie.Domain = null;
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.LoginPath = "/account/login";
            options.AccessDeniedPath = "/access-denied";
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
        });

        // The cookie's security stamp is checked against the account within a minute, not Identity's thirty, so a lock, an
        // erasure or a change of roles or scope ends the sessions already signed in within a minute (T279).
        services.Configure<SecurityStampValidatorOptions>(SessionRevalidation.Configure);

        // The external cookie holds an institutional sign-in between the provider's callback and the account it signs in
        // or is linked to (T156). See ExternalSignInCookie.
        services.Configure<CookieAuthenticationOptions>(IdentityConstants.ExternalScheme, ExternalSignInCookie.Configure);

        services.AddWombatAuthorization();
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddSingleton<EmailQueue>();
        services.AddTransient<ISmtpSender, MailKitEmailSender>();
        var smtpHost = configuration[$"{EmailSettings.SectionName}:SmtpHost"];
        var mailConfigured = !string.IsNullOrWhiteSpace(smtpHost);
        if (!mailConfigured)
        {
            services.AddScoped<IEmailSender, LoggingEmailSender>();
        }
        else
        {
            services.AddScoped<IEmailSender, QueuedEmailSender>();
            services.AddHostedService<EmailWorker>();
            // Each mail's outcome, for Home's Mail line (T400, flow 18, Q18, K3): only where the worker runs, so a host that
            // writes its mail to the log records none.
            services.AddScoped<EmailOutcomeRecorder>();
        }

        // What Home's Mail line reads in-process (T400, flow 18, Q2): whether a mail server is set, and this host's queue.
        // Both hosts, whichever branch: Home says "Not configured" from it.
        services.AddSingleton<IEmailHealth>(provider => new EmailHealth(mailConfigured, provider.GetRequiredService<EmailQueue>()));

        // What the mail worker reports about a mail that asks (T251): an MSF link's is recorded onto its invitation, and so
        // is an account invitation's (T283); a nudge's or a digest's is counted for its job's run and logged (T283).
        services.AddScoped<IEmailDeliveryObserver, MsfLinkDeliveryRecorder>();
        services.AddScoped<IEmailDeliveryObserver, AccountInvitationDeliveryRecorder>();
        services.AddSingleton<ScheduledJobMailTally>();
        services.AddSingleton<IEmailDeliveryObserver>(provider => provider.GetRequiredService<ScheduledJobMailTally>());
        services.AddScoped<IInvitedUserProvisioner, InvitedUserProvisioner>();
        services.AddScoped<SsoGroupMapper>();
        services.AddScoped<ExternalLoginHandler>();
        // The password check that checks nothing, so a refused sign-in or link takes as long whatever refused it (T339,
        // flow 02, E5): the sign-in endpoint's and the link handler's.
        services.AddSingleton<SignInTiming>();
        services.AddScoped<IUserAdministrationService, UserAdministrationService>();

        // The self-service password reset by emailed link (T340): the account an address names, and the reset token.
        services.AddScoped<IPasswordResetAccounts, PasswordResetAccounts>();
        services.AddScoped<IReminderRecipients, ReminderRecipients>(); // T358: a staff reminder's recipient, as the digests read it
        // The clock the activity write path judges the encounter date's "today" by (T160). TryAdd: a host that already
        // registers one keeps it.
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IActivityReferenceDataService, ActivityReferenceDataService>();
        services.AddScoped<ISchemaValidator, SchemaValidator>();
        services.AddScoped<IWorkflowEvaluator, WorkflowEvaluator>();
        services.AddScoped<IFieldPermissionEvaluator, FieldPermissionEvaluator>();
        services.AddScoped<ICreditApplier, CreditApplier>();
        // T230: a completion's credit and its EPA's deactivation or reactivation are serialised on the EPA's row.
        services.AddScoped<IEpaCreditLock, EpaCreditLock>();
        // T281: a completion's credit and the recording of its trainee's programme end are serialised on the profile's row.
        services.AddScoped<ITraineeCreditLock, TraineeCreditLock>();
        // T271: a scale's delete and a publish binding the scale are serialised on the scale's row; T396: its update and a pin too.
        services.AddScoped<IEntrustmentScaleLock, EntrustmentScaleLock>();
        // T396: a curriculum version's change of sub-speciality and its first item or adoption are serialised on its row.
        services.AddScoped<ICurriculumLock, CurriculumLock>();
        services.AddScoped<IPersonErasureLock, PersonErasureLock>();

        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        // The PDFs draw only the faces shipped in Reporting/Fonts, host fonts off; a missing file stops startup (T405, W-011).
        Reporting.PdfFonts.EnsureRegistered();
        services.AddScoped<IPortfolioPdfService, PortfolioPdfService>();
        services.AddScoped<IEntrustmentCertificatePdfService, EntrustmentCertificatePdfService>();
        services.AddScoped<IErasureExecutor, ErasureExecutor>();
        services.AddScoped<IAccessReportBuilder, AccessReportBuilder>();
        services.AddScoped<IObjectionFlagUpdater, ObjectionFlagService>();
        services.AddScoped<IObjectionFlagReader, ObjectionFlagService>();

        services.AddScoped<RoleSeeder>();
        services.AddScoped<AdminSeeder>();
        services.AddScoped<DataSeeder>();
        services.AddScoped<PaediatricCatalogueSeeder>();
        services.AddScoped<ActivityTypeSeedRefresher>();
        services.AddScoped<CurriculumProgressBootstrapper>();
        services.AddScoped<DevUserSeeder>();

        services.AddScheduledJob<ActivityDraftNudgeJob>();
        services.AddScheduledJob<AssessorPendingNudgeJob>();
        services.AddScheduledJob<MsfCampaignAutoCloseJob>();
        services.AddScheduledJob<MsfInvitationExpiryReminderJob>();
        services.AddScheduledJob<WeeklyCoordinatorDigestJob>();
        services.AddScheduledJob<AuditLogRetentionJob>();
        services.AddScheduledJob<ScheduledJobRunRetentionJob>();
        services.AddScheduledJob<EntrustmentDecisionExpiryJob>();

        services.AddSingleton<IScheduledJobRegistry>(provider =>
        {
            var registry = new ScheduledJobRegistry();
            foreach (var job in provider.GetServices<IScheduledJob>())
            {
                registry.Register(job);
            }
            return registry;
        });
        services.AddSingleton<ScheduledJobLocks>();
        services.AddSingleton<IScheduledJobDispatcher, ScheduledJobDispatcher>();
        services.AddHostedService<ScheduledJobHost>();

        return services;
    }
}
