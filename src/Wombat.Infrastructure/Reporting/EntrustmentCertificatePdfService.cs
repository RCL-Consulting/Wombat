using System.Globalization;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Common.Options;
using Wombat.Application.Features.Curricula;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Epas;
using Wombat.Domain.Identity;
using Wombat.Domain.Institutions;
using Wombat.Infrastructure.Identity;

namespace Wombat.Infrastructure.Reporting;

/// <summary>
/// A STAR's certificate (T405, flow 20, boards R3-C01–C07, X07c, G06–G11; Spec-3 § 9 "The certificate"), composed into
/// <see cref="CertificateFrame" />: the issuer, the title and "STAR #n"; the square status box with its state as it is on
/// the day the certificate is produced (cdS7); the statement in the tense of that state (csN9, csS15); the fields; the
/// evidence in a fixed order, running onto a second page under "Evidence (continued)" when it must (dsN8); and, only when
/// the STAR is no longer in force, the checking line (T18, A9).
/// </summary>
/// <remarks>
/// <para>
/// <b>The issuer is the issuing panel's institution</b> (Q1, T310): the committee that decided it, never the trainee's
/// current programme, which may since have moved.
/// </para>
/// <para>
/// <b>Nothing here reads a clock</b>: the day is <see cref="EntrustmentCertificateRequest.Today" />, passed in by the
/// download, so the same STAR on the same day gives the same bytes (T078).
/// </para>
/// </remarks>
internal sealed class EntrustmentCertificatePdfService : IEntrustmentCertificatePdfService
{
    /// <summary>The certificate's title, and its metadata's subject.</summary>
    public const string Title = "Statement of Awarded Responsibility";

    private readonly IApplicationDbContext _dbContext;
    private readonly string? _baseUrl;

    /// <param name="options"><c>Wombat:BaseUrl</c>, for the footer's and the checking line's Verify address.</param>
    public EntrustmentCertificatePdfService(IApplicationDbContext dbContext, IOptions<WombatOptions>? options = null)
    {
        _dbContext = dbContext;
        _baseUrl = options?.Value.BaseUrl;
    }

    public async Task<EntrustmentCertificateResult> GenerateAsync(EntrustmentCertificateRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var data = await LoadCertificateDataAsync(request.DecisionId, request.Today, cancellationToken)
            ?? throw new InvalidOperationException("The entrustment decision could not be found.");

        var pdfBytes = await RenderAsync(data, _baseUrl, cancellationToken);
        var hash = Convert.ToHexStringLower(SHA256.HashData(pdfBytes));
        var fileName = $"star-certificate-{data.EpaCode}-{data.DecisionId}-{hash[..8]}.pdf";

        return new EntrustmentCertificateResult(pdfBytes, fileName, hash);
    }

    /// <summary>The certificate's bytes for <paramref name="data" />: one render through the process's gate (T200).</summary>
    internal static Task<byte[]> RenderAsync(CertificateData data, string? baseUrl, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);

        // F-5-3 / T078: fixed metadata, so the certificate is byte-for-byte reproducible from its data. The title (T21)
        // names the STAR, never its status.
        PdfFonts.EnsureRegistered();
        var document = Document.Create(container => CertificateFrame.Compose(container, baseUrl, body => ComposeBody(body, data, baseUrl)))
            .WithMetadata(PdfMetadata.For(MetadataTitle(data), Title))
            .WithSettings(PdfMetadata.Settings);

        return QuestPdfRenderer.GeneratePdfAsync(document, cancellationToken);
    }

    /// <summary>The metadata title (T21, csS12): "‹name› · STAR #n · ‹EPA› at level ‹l›", without the status.</summary>
    internal static string MetadataTitle(CertificateData data)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"{data.TraineeName} · STAR #{data.DecisionId} · {data.EpaCode} at level {data.LevelLabel}");

    // ─── The body (R3-C01; f20r3.css's .pdf-c-*, .pdf-status*, .pdf-stmt, .pdf-cf, .pdf-ev, .pdf-check) ─────────────

    private static void ComposeBody(IContainer container, CertificateData data, string? baseUrl)
    {
        container.Column(column =>
        {
            column.Item().Text(data.InstitutionName).Style(PdfType.Issuer);
            column.Item().PaddingTop(PdfSpace.Sm).SemanticHeading1().Text(Title).Style(PdfType.CertTitle);
            column.Item().Text(string.Create(CultureInfo.InvariantCulture, $"STAR #{data.DecisionId}")).Style(PdfType.CertStar);

            column.Item().PaddingTop(PdfSpace.Md).Element(box => StatusBox(box, data));

            // An H2 to the tags (T406): the title is the H1, and no level is skipped, though it is set as an h3.
            column.Item().PaddingTop(PdfSpace.Md).SemanticHeading2().Text("What this statement says").Style(PdfType.H3);
            column.Item().PaddingTop(PdfSpace.Xs).Text(CertificateWords.Statement(data)).Style(PdfType.Statement);

            column.Item().PaddingTop(PdfSpace.Md).FieldTable(PdfSpace.ColumnLabel, Fields(data));
            column.Item().Element(evidence => Evidence(evidence, data));

            if (data.Status != EntrustmentDecisionStatus.Active)
            {
                // A9, T18: a certificate no longer in force says how to prove Wombat produced it; its box does not. It sits
                // at the foot of the page's body, at least 12 pt under the fields.
                column.Item()
                    .ExtendVertical()
                    .MinHeight(PdfSpace.Md)
                    .AlignBottom()
                    .Text(CertificateWords.CheckingLine(PdfFooterComponent.VerifyAddress(baseUrl)))
                    .Style(PdfType.SmallMuted);
            }
        });
    }

    /// <summary>
    /// The status box (dsS2; build-s0-notes § 1): square, a 1 pt input-border edge on the top, right and bottom and a 2 pt
    /// bar in the state's colour as its left edge (never <c>Border(1)</c> all round with the bar inside it, whose grey line
    /// would paint over half the bar); padding 9 × 12, 10 inside the bar. The word line 14 / 18 in two weights (dsS3 b),
    /// then each line 10 / 14, 3 pt apart. Kept whole.
    /// </summary>
    private static void StatusBox(IContainer container, CertificateData data)
    {
        var colour = CertificateWords.Colour(data.Status);
        var (word, rest) = CertificateWords.WordLine(data.Status);

        container
            .KeptWhole()
            .BorderTop(1).BorderRight(1).BorderBottom(1).BorderColor(PdfPalette.InputBorder)
            .Row(row =>
            {
                row.ConstantItem(2).Background(colour);
                row.RelativeItem()
                    .PaddingVertical(PdfSpace.BoxPadVertical)
                    .PaddingLeft(PdfSpace.BoxPadHorizontal - 2)
                    .PaddingRight(PdfSpace.BoxPadHorizontal)
                    .Column(box =>
                    {
                        box.Item().Text(text =>
                        {
                            text.Span(word).Style(PdfType.StatusWord(colour));
                            if (rest is not null)
                            {
                                text.Span(" " + rest).Style(PdfType.StatusWordRest(colour));
                            }
                        });
                        foreach (var line in CertificateWords.BoxLines(data))
                        {
                            box.Item().PaddingTop(PdfSpace.Xs).Text(line).Style(PdfType.Body);
                        }
                    });
            });
    }

    private static IEnumerable<(string Label, Action<IContainer> Value)> Fields(CertificateData data)
    {
        yield return ("Trainee", cell => cell.Text(data.TraineeName).Style(PdfType.Body.SemiBold()));
        yield return ("EPA", cell => cell.Text($"{data.EpaCode} · {data.EpaTitle}"));
        yield return ("Level", cell => cell.Column(level =>
        {
            level.Item().Text(data.LevelLabel);
            if (!string.IsNullOrWhiteSpace(data.LevelDescription))
            {
                level.Item().PaddingTop(PdfSpace.Quarter).Text(data.LevelDescription).Style(PdfType.SmallMuted);
            }
        }));

        if (CertificateWords.Catalogue(data) is { Length: > 0 } catalogue)
        {
            yield return ("EPAs and entrustment scale", cell => cell.Text(catalogue));
        }

        yield return ("Issued", cell => cell.Text(EmailWords.Day(data.IssuedOn)));
        yield return ("Expires", cell => cell.Text(CertificateWords.Expires(data)));
        yield return ("Issued by", cell => cell.Text(CertificateWords.IssuedBy(data)));
        yield return CertificateWords.Ratified(data) is { } ratified
            ? ("Ratified", cell => cell.Text(ratified))
            : ("Chair", cell => cell.Text(data.ChairName));
        yield return ("Rationale", cell => cell.Text(data.Rationale));
    }

    /// <summary>
    /// The evidence, the field table's last row (.pdf-ev): one line each, 9 / 12, 3 pt apart, in the fixed order the
    /// loader gives. Each line is kept whole; past a page (about 12 lines, dsN8) the rest run onto the next under
    /// "Evidence (continued)".
    /// </summary>
    private static void Evidence(IContainer container, CertificateData data)
    {
        var labelStyle = PdfType.Body.FontColor(PdfPalette.Muted);
        container.Decoration(decoration =>
        {
            decoration.Before().SkipOnce().PaddingBottom(PdfSpace.Xs).Text(CertificateWords.EvidenceContinued).Style(labelStyle);
            decoration.Content()
                .BorderBottom(0.5f)
                .BorderColor(PdfPalette.InputBorder)
                .PaddingVertical(PdfSpace.Half)
                .Row(row =>
                {
                    row.ConstantItem(PdfSpace.ColumnLabel).PaddingRight(9).Text("Evidence").Style(labelStyle);
                    row.RelativeItem().Column(lines =>
                    {
                        lines.Spacing(PdfSpace.Xs);
                        foreach (var line in data.Evidence)
                        {
                            lines.Item().KeptWhole().Text(line).Style(PdfType.Small);
                        }
                    });
                });
        });
    }

    // ─── The read ───────────────────────────────────────────────────────────────

    private async Task<CertificateData?> LoadCertificateDataAsync(int decisionId, DateOnly today, CancellationToken cancellationToken)
    {
        var decision = await _dbContext.Set<EntrustmentDecision>()
            .AsNoTracking()
            .Include(d => d.Epa)
            .Include(d => d.AuthorisedLevel)
            .Include(d => d.IssuedByCommitteeReview)
                .ThenInclude(review => review.Panel)
            .Include(d => d.EvidenceLinks)
            .SingleOrDefaultAsync(d => d.Id == decisionId, cancellationToken);

        if (decision is null)
        {
            return null;
        }

        var review = decision.IssuedByCommitteeReview;

        // Q1, T310: the issuer is the institution of the panel that issued the STAR, not the trainee's current programme.
        var institution = await _dbContext.Set<Institution>()
            .AsNoTracking()
            .Where(i => i.Id == review.Panel.InstitutionId)
            .Select(i => i.Name)
            .FirstOrDefaultAsync(cancellationToken);

        var successor = decision.SupersededByDecisionId is { } successorId
            ? await _dbContext.Set<EntrustmentDecision>()
                .AsNoTracking()
                .Where(d => d.Id == successorId)
                .Select(d => new CertificateSuccessor(
                    d.Id, d.IssuedOn, d.Epa.Code, d.AuthorisedLevel.Label, d.IssuedByCommitteeReviewId))
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        var ratifierId = review.RatifiedByUserId ?? decision.IssuedByChairUserId;
        var names = await LoadNamesAsync(
            [decision.TraineeUserId, decision.IssuedByChairUserId, ratifierId, decision.RevokedByUserId],
            cancellationToken);

        var scaleName = await _dbContext.Set<EntrustmentScale>()
            .AsNoTracking()
            .Where(scale => scale.Id == decision.AuthorisedLevel.ScaleId)
            .Select(scale => scale.Name)
            .FirstOrDefaultAsync(cancellationToken);

        // T436 (Proposed): a STAR of a trainee whose programme has ended names its EPA as the programme left it, as the
        // record and the portfolio's STAR table do. A successor is a STAR on the same EPA, so it reads the same name.
        var epaNames = await ProgrammeItems.EndedEpaNamesAsync(_dbContext, decision.TraineeUserId, cancellationToken);
        var (epaCode, epaTitle) = epaNames.NameOf(decision.EpaId, decision.Epa.Code, decision.Epa.Title);
        if (successor is not null)
        {
            successor = successor with { EpaCode = epaNames.NameOf(decision.EpaId, successor.EpaCode, string.Empty).Code };
        }

        return new CertificateData(
            DecisionId: decision.Id,
            TraineeName: names(decision.TraineeUserId),
            EpaCode: epaCode,
            EpaTitle: epaTitle,
            LevelLabel: decision.AuthorisedLevel.Label,
            LevelDescription: decision.AuthorisedLevel.Description,
            CollegeName: await CollegeNameAsync(decision.Epa.SubSpecialityId, cancellationToken),
            CurriculumName: await CurriculumNameAsync(decision.TraineeUserId, decision.EpaId, decision.IssuedOn, cancellationToken),
            ScaleName: scaleName,
            IssuedOn: decision.IssuedOn,
            ExpiresOn: decision.ExpiresOn,
            Status: decision.EffectiveStatusOn(today),
            Rationale: decision.Rationale,
            InstitutionName: institution ?? string.Empty,
            PanelName: review.Panel.Name,
            CommitteeReviewId: decision.IssuedByCommitteeReviewId,
            ChairName: names(decision.IssuedByChairUserId),
            RatifiedOnUtc: review.RatifiedOn,
            RatifiedByName: review.RatifiedOn is null ? null : names(ratifierId),
            Successor: successor,
            RevokedOnUtc: decision.RevokedOn,
            RevokedByName: decision.RevokedByUserId is { } revokerId ? names(revokerId) : null,
            RevocationReason: decision.RevocationReason,
            Evidence: decision.EvidenceLinks
                .OrderBy(link => link.SourceType)
                .ThenBy(link => link.Id)
                .Select(link => CertificateWords.EvidenceLine(link.SourceLabel, link.Summary))
                .ToList());
    }

    /// <summary>Each id's display name, "First Last"; the id itself where no name is held (an erased account).</summary>
    private async Task<Func<string, string>> LoadNamesAsync(IEnumerable<string?> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.OfType<string>().Distinct(StringComparer.Ordinal).ToArray();
        var users = await _dbContext.Set<WombatIdentityUser>()
            .AsNoTracking()
            .Where(user => wanted.Contains(user.Id))
            .Select(user => new { user.Id, user.FirstName, user.LastName })
            .ToListAsync(cancellationToken);
        var names = users
            .Select(user => (user.Id, Name: $"{user.FirstName} {user.LastName}".Trim()))
            .Where(user => user.Name.Length > 0)
            .ToDictionary(user => user.Id, user => user.Name, StringComparer.Ordinal);
        return id => names.TryGetValue(id, out var name) ? name : id;
    }

    /// <summary>"College of Paediatricians of South Africa (CPSA)": the College whose catalogue holds the EPA, read by id.</summary>
    private async Task<string?> CollegeNameAsync(int subSpecialityId, CancellationToken cancellationToken)
    {
        var specialityId = await _dbContext.Set<SubSpeciality>()
            .AsNoTracking()
            .Where(sub => sub.Id == subSpecialityId)
            .Select(sub => (int?)sub.SpecialityId)
            .FirstOrDefaultAsync(cancellationToken);
        var collegeId = specialityId is null
            ? null
            : await _dbContext.Set<Speciality>()
                .AsNoTracking()
                .Where(speciality => speciality.Id == specialityId)
                .Select(speciality => (int?)speciality.CollegeId)
                .FirstOrDefaultAsync(cancellationToken);
        if (collegeId is null)
        {
            return null;
        }

        var college = await _dbContext.Set<College>()
            .AsNoTracking()
            .Where(c => c.Id == collegeId)
            .Select(c => new { c.Name, c.ShortCode })
            .FirstOrDefaultAsync(cancellationToken);
        return college is null
            ? null
            : string.IsNullOrWhiteSpace(college.ShortCode) ? college.Name : $"{college.Name} ({college.ShortCode})";
    }

    /// <summary>
    /// "Paediatric EPA Curriculum (11.1)": the curriculum that lists the EPA and was in force on the day the STAR was issued,
    /// preferring one a programme of the trainee's follows (T405 sweep: a new version taking effect on the issue day is in
    /// force too, and the STAR was given under the trainee's own); then the latest to take effect, then the lowest id; else,
    /// with none in force that day, the trainee's own that lists it, then the lowest id that lists it (CR-1's twin, CR-2). Only the curriculum is read from the trainee's profiles, never the issuer (T310).
    /// </summary>
    private async Task<string?> CurriculumNameAsync(
        string traineeUserId, int epaId, DateOnly issuedOn, CancellationToken cancellationToken)
    {
        var traineeCurriculumIds = await _dbContext.Set<TraineeProfile>()
            .AsNoTracking()
            .Where(profile => profile.UserId == traineeUserId)
            .Select(profile => profile.CurriculumId)
            .ToListAsync(cancellationToken);
        var curriculumIds = await _dbContext.Set<CurriculumItem>()
            .AsNoTracking()
            .Where(item => item.EpaId == epaId)
            .Select(item => item.CurriculumId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var curricula = await _dbContext.Set<Curriculum>()
            .AsNoTracking()
            .Where(curriculum => curriculumIds.Contains(curriculum.Id))
            .Select(curriculum => new { curriculum.Id, curriculum.Name, curriculum.Version, curriculum.EffectiveFrom, curriculum.EffectiveTo })
            .ToListAsync(cancellationToken);

        var chosen = curricula
            .Where(c => c.EffectiveFrom <= issuedOn && (c.EffectiveTo is null || c.EffectiveTo >= issuedOn))
            .OrderByDescending(c => traineeCurriculumIds.Contains(c.Id))
            .ThenByDescending(c => c.EffectiveFrom)
            .ThenBy(c => c.Id)
            .FirstOrDefault()
            ?? curricula
                .OrderByDescending(c => traineeCurriculumIds.Contains(c.Id))
                .ThenBy(c => c.Id)
                .FirstOrDefault();

        return chosen is null
            ? null
            : string.IsNullOrWhiteSpace(chosen.Version) ? chosen.Name : $"{chosen.Name} ({chosen.Version})";
    }
}

/// <summary>What a certificate prints, read once (T405, flow 20). <see cref="Status" /> is the effective one on the day.</summary>
internal sealed record CertificateData(
    int DecisionId,
    string TraineeName,
    string EpaCode,
    string EpaTitle,
    string LevelLabel,
    string? LevelDescription,
    string? CollegeName,
    string? CurriculumName,
    string? ScaleName,
    DateOnly IssuedOn,
    DateOnly? ExpiresOn,
    EntrustmentDecisionStatus Status,
    string Rationale,
    string InstitutionName,
    string PanelName,
    int CommitteeReviewId,
    string ChairName,
    DateTime? RatifiedOnUtc,
    string? RatifiedByName,
    CertificateSuccessor? Successor,
    DateTime? RevokedOnUtc,
    string? RevokedByName,
    string? RevocationReason,
    IReadOnlyList<string> Evidence);

/// <summary>The STAR that superseded this one: its number, issue day, EPA, level and issuing review.</summary>
internal sealed record CertificateSuccessor(int Id, DateOnly IssuedOn, string EpaCode, string LevelLabel, int CommitteeReviewId);

/// <summary>
/// The certificate's words (Spec-3 § 9 "The certificate"; build-plan B5: from the sheets and the rule, never from a note).
/// Days are ISO and South African, times "HH:mm SAST" (<see cref="EmailWords" />).
/// </summary>
internal static class CertificateWords
{
    /// <summary>Q17: what an Active box tells its reader, since the file cannot change after it is downloaded.</summary>
    public const string LaterChanges = "Later changes are not shown here; check the file to see its status now.";

    public const string NoLongerAuthorises = "This statement no longer authorises anything.";

    /// <summary>The evidence's heading on a page it runs onto (dsN8).</summary>
    public const string EvidenceContinued = "Evidence (continued)";

    /// <summary>The state's colour: Active success, Revoked danger, Superseded and Expired warning (Spec-2 § 8).</summary>
    public static string Colour(EntrustmentDecisionStatus status) => status switch
    {
        EntrustmentDecisionStatus.Active => PdfPalette.Success,
        EntrustmentDecisionStatus.Revoked => PdfPalette.Danger,
        _ => PdfPalette.Warning
    };

    /// <summary>dsS3 (b): the differing word first, Bold; "· no longer in force" Regular after it; Active alone.</summary>
    public static (string Word, string? After) WordLine(EntrustmentDecisionStatus status) => status switch
    {
        EntrustmentDecisionStatus.Active => ("Active", null),
        _ => (status.ToString(), "· no longer in force")
    };

    /// <summary>The box's lines under its word line (T17, Q17).</summary>
    public static IEnumerable<string> BoxLines(CertificateData data)
    {
        switch (data.Status)
        {
            case EntrustmentDecisionStatus.Active:
                yield return data.ExpiresOn is { } lastDay
                    ? $"In force from {Day(data.IssuedOn)} until {Day(lastDay)}, its last day, as issued."
                    : $"In force from {Day(data.IssuedOn)}, with no expiry, as issued.";
                yield return LaterChanges;
                yield break;

            case EntrustmentDecisionStatus.Superseded:
                yield return data.Successor is { } successor
                    ? string.Create(
                        CultureInfo.InvariantCulture,
                        $"Superseded by STAR #{successor.Id}, issued {Day(successor.IssuedOn)}: {successor.EpaCode} at level {successor.LevelLabel}, at committee review #{successor.CommitteeReviewId}.")
                    : "Superseded by a later STAR.";
                break;

            case EntrustmentDecisionStatus.Revoked:
                var by = data.RevokedByName is null ? string.Empty : $" by {data.RevokedByName}";
                yield return data.RevokedOnUtc is { } revokedOn
                    ? $"Revoked on {EmailWords.DayAtTime(revokedOn)}{by}."
                    : $"Revoked{by}.";
                if (!string.IsNullOrWhiteSpace(data.RevocationReason))
                {
                    yield return $"Reason: {data.RevocationReason}";
                }

                break;

            case EntrustmentDecisionStatus.Expired:
                yield return StarWording.Why(EntrustmentDecisionStatus.Expired, null, null, data.ExpiresOn);
                break;
        }

        yield return NoLongerAuthorises;
    }

    /// <summary>"What this statement says": present tense as of its issue while Active (M2), past tense once not (csN9, csS15).</summary>
    public static string Statement(CertificateData data)
    {
        var epa = $"{data.EpaCode}, {data.EpaTitle}, at level {data.LevelLabel}";
        switch (data.Status)
        {
            case EntrustmentDecisionStatus.Active:
                var term = data.ExpiresOn is { } lastDay ? $", until {Day(lastDay)}, its last day" : ", with no expiry";
                return $"As issued on {Day(data.IssuedOn)}, {data.InstitutionName} certifies that {data.TraineeName} is entrusted with {epa}{term}.";

            case EntrustmentDecisionStatus.Revoked:
                var revoked = data.RevokedOnUtc is { } revokedOn ? $" on {Day(SouthAfricanDay(revokedOn))}" : string.Empty;
                return $"This statement recorded the committee’s decision to entrust {data.TraineeName} with {epa} {Span(data)}; it was revoked{revoked} and no longer authorises anything.";

            default:
                var what = data.Status == EntrustmentDecisionStatus.Expired ? "expired" : "was superseded";
                return $"This statement recorded that {data.TraineeName} was entrusted with {epa} {Span(data)}. It {what} and no longer authorises anything.";
        }
    }

    /// <summary>
    /// The Expires field: the date, or "No expiry"; "Would have expired ‹date›" when the STAR stopped first: superseded by
    /// one issued on or before its expiry, or revoked on or before it (cdN12).
    /// </summary>
    public static string Expires(CertificateData data)
    {
        if (data.ExpiresOn is not { } lastDay)
        {
            return "No expiry";
        }

        var stoppedFirst = data.Status switch
        {
            EntrustmentDecisionStatus.Superseded => data.Successor is { } successor && successor.IssuedOn <= lastDay,
            EntrustmentDecisionStatus.Revoked => data.RevokedOnUtc is { } revokedOn && SouthAfricanDay(revokedOn) <= lastDay,
            _ => false
        };
        return stoppedFirst ? $"Would have expired {Day(lastDay)}" : Day(lastDay);
    }

    /// <summary>"‹College› · ‹curriculum› · ‹scale›" (csN3), the parts held; empty when none is.</summary>
    public static string Catalogue(CertificateData data)
        => string.Join(" · ", new[] { data.CollegeName, data.CurriculumName, data.ScaleName }.Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>"Kgosi Kgari Teaching Hospital · Paed Annual Review Panel · committee review #1".</summary>
    public static string IssuedBy(CertificateData data)
        => string.Join(
            " · ",
            new[] { data.InstitutionName, data.PanelName, string.Create(CultureInfo.InvariantCulture, $"committee review #{data.CommitteeReviewId}") }
                .Where(part => !string.IsNullOrWhiteSpace(part)));

    /// <summary>"2026-11-29 at 07:33 SAST by Thandi Zulu (chair)"; null when the review records no ratification.</summary>
    public static string? Ratified(CertificateData data)
        => data.RatifiedOnUtc is { } ratifiedOn
            ? $"{EmailWords.DayAtTime(ratifiedOn)} by {data.RatifiedByName ?? data.ChairName} (chair)"
            : null;

    /// <summary>"‹source label› · ‹summary›" (T26: the summary as the review's start wrote it); the label alone with none.</summary>
    public static string EvidenceLine(string sourceLabel, string? summary)
        => string.IsNullOrWhiteSpace(summary) ? sourceLabel : $"{sourceLabel} · {summary}";

    /// <summary>A9: only a certificate no longer in force prints how to check that Wombat produced it.</summary>
    public static string CheckingLine(string verifyAddress)
        => $"To check that Wombat produced this certificate, enter its SHA-256 at {verifyAddress}, without an account.";

    private static string Span(CertificateData data)
        => data.ExpiresOn is { } lastDay
            ? $"from {Day(data.IssuedOn)} until {Day(lastDay)}, its last day"
            : $"from {Day(data.IssuedOn)}, with no expiry";

    private static string Day(DateOnly day) => EmailWords.Day(day);

    private static DateOnly SouthAfricanDay(DateTime utc) => ProgrammeCalendar.DateOf(DateTime.SpecifyKind(utc, DateTimeKind.Utc));
}
