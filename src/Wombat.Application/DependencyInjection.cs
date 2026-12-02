using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application.Audit;
using Wombat.Application.Common.Behaviours;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Security;
using Wombat.Application.Features.CommitteeDecisions;
using Wombat.Application.Features.MultiSourceFeedback;

namespace Wombat.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // AuditPipelineBehavior must be first — it is the outermost wrapper, so it audits every
        // command outcome including validation failures. ValidationBehavior runs next (inside audit,
        // before the handler) so invalid commands are rejected before any handler/domain mutation.
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            configuration.AddOpenBehavior(typeof(AuditPipelineBehavior<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            // T362: innermost, so only a command the handler carried out tells a review's open pages.
            configuration.AddOpenBehavior(typeof(CommitteeReviewChangeBehavior<,>));
        });
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddSingleton<IInvitationTokenService, InvitationTokenService>();
        services.AddScoped<IMsfAggregationService, MsfAggregationService>();
        services.AddScoped<AccountNotices>();
        services.AddScoped<AccountLockNotices>();
        services.AddSingleton<ICommitteeReviewChangeNotifier, CommitteeReviewChangeNotifier>();

        return services;
    }
}
