using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Wombat.Application.Common.Email;
using Wombat.Application.Common.Interfaces;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.Curricula;
using Wombat.Domain.EntrustmentDecisions;
using Wombat.Domain.Reporting;

namespace Wombat.Application.Features.Reporting;

/// <summary>
/// Whether Wombat produced a PDF, from its SHA-256 as the holder computed it (T379, flow 13, S10; T313). The hash is read
/// as the tools print it: every whitespace character is dropped, so certutil's older byte-by-byte form and a pasted line
/// break verify, and it is lower-cased, so Get-FileHash's upper case verifies (the stored hash is lower case,
/// <c>Convert.ToHexStringLower</c>). What cannot be a SHA-256 hash is refused with its reason before anything is looked up.
/// Since T405 (flow 20, Q8) it answers for every PDF Wombat records: a portfolio, a STAR's certificate with the STAR's
/// status now (Q11, Q16), and a data-export summary with its request.
/// </summary>
public sealed record VerifyExportQuery(string ContentHash) : IRequest<VerifyExportAnswer>;

/// <summary>Why a typed hash is not one, so the page can say so in its own words (never from a message's text).</summary>
public enum VerifyExportRefusal
{
    /// <summary>Nothing but whitespace.</summary>
    Blank,

    /// <summary>A character that is no hexadecimal digit, named in <see cref="VerifyExportAnswer.Character" />.</summary>
    NotHexadecimal,

    /// <summary>
    /// Twelve hexadecimal digits: the start of the hash that a file's name carries (<c>portfolio-aba6ce7943c2.pdf</c>), not
    /// the hash (V06).
    /// </summary>
    FileNamePrefix,

    /// <summary>Hexadecimal, but not 64 digits; the count is <see cref="VerifyExportAnswer.Length" />.</summary>
    WrongLength
}

/// <summary>
/// The check's answer: a refusal, or the export the hash belongs to, or neither (a well-formed hash no export has).
/// </summary>
public sealed record VerifyExportAnswer
{
    public VerifyExportRefusal? Refusal { get; init; }

    /// <summary>The characters typed, whitespace dropped (<see cref="VerifyExportRefusal.WrongLength" />).</summary>
    public int Length { get; init; }

    /// <summary>The first character that is no hexadecimal digit, as typed (<see cref="VerifyExportRefusal.NotHexadecimal" />).</summary>
    public string? Character { get; init; }

    /// <summary>The export this hash is, when it is a hash and an export has it.</summary>
    public PortfolioExportRecordDto? Export { get; init; }
}

public sealed class VerifyExportQueryHandler : IRequestHandler<VerifyExportQuery, VerifyExportAnswer>
{
    /// <summary>A SHA-256 hash in hexadecimal.</summary>
    public const int HashLength = 64;

    /// <summary>How much of the hash a portfolio's file name carries (<c>PortfolioPdfService</c>).</summary>
    public const int FileNamePrefixLength = 12;

    private readonly IApplicationDbContext _dbContext;
    private readonly TimeProvider _timeProvider;

    /// <param name="timeProvider">The clock a certificate's status now is read on (South African calendar).</param>
    public VerifyExportQueryHandler(IApplicationDbContext dbContext, TimeProvider? timeProvider = null)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public async Task<VerifyExportAnswer> Handle(VerifyExportQuery request, CancellationToken cancellationToken)
    {
        var typed = WithoutWhitespace(request.ContentHash ?? string.Empty);
        if (typed.Length == 0)
        {
            return new VerifyExportAnswer { Refusal = VerifyExportRefusal.Blank };
        }

        // A character that is no digit is named before any length is counted: "O" for a zero leaves the length right and
        // the hash wrong, and a pasted "SHA256 hash of …" line is told by its first word (T379, S10).
        foreach (var rune in typed.EnumerateRunes())
        {
            if (!(rune.IsAscii && char.IsAsciiHexDigit((char)rune.Value)))
            {
                return new VerifyExportAnswer { Refusal = VerifyExportRefusal.NotHexadecimal, Character = rune.ToString() };
            }
        }

        if (typed.Length != HashLength)
        {
            return new VerifyExportAnswer
            {
                Refusal = typed.Length == FileNamePrefixLength ? VerifyExportRefusal.FileNamePrefix : VerifyExportRefusal.WrongLength,
                Length = typed.Length
            };
        }

        var hash = typed.ToLowerInvariant();

        // The same dates exported again give the same file, so one hash may have several rows (step 5.9's three): the
        // answer is the first generation and its exporter, the count, and the last (T379, S10). Rows are never deleted by
        // age (T313), so a file verifies as long as its trainee's record is kept.
        var exports = await _dbContext.Set<PortfolioExport>()
            .AsNoTracking()
            .Where(export => export.ContentHash == hash)
            .OrderBy(export => export.ExportedOn)
            .ThenBy(export => export.Id)
            .ToListAsync(cancellationToken);

        if (exports.Count == 0)
        {
            return new VerifyExportAnswer();
        }

        // One file is one kind of document: the first row's kind names it, and only rows of that kind are counted.
        var first = exports[0];
        exports = exports.Where(export => export.Kind == first.Kind).ToList();
        return new VerifyExportAnswer
        {
            Export = new PortfolioExportRecordDto(
                first.TraineeUserId,
                first.ExportedByUserId,
                first.ExportedOn,
                exports[^1].ExportedOn,
                exports.Count,
                first.FilterFromDate,
                first.FilterToDate,
                first.ContentHash,
                first.FileName,
                Kind: (VerifiedDocumentKind)first.Kind,
                Star: first.Kind == ProducedDocumentKind.StarCertificate && first.EntrustmentDecisionId is { } decisionId
                    ? await StarStatusNowAsync(decisionId, cancellationToken)
                    : null,
                DataRightsRequestId: first.DataRightsRequestId,
                ArchiveFileName: first.ArchiveFileName)
        };
    }

    /// <summary>
    /// A certificate's STAR as it stands today (Q11, Q16): in force, or what ended it, without the reason or a name. The
    /// status is the effective one (cdS7): an Active STAR past its expiry date reads Expired before the job marks it.
    /// </summary>
    private async Task<StarStatusNowDto?> StarStatusNowAsync(int decisionId, CancellationToken cancellationToken)
    {
        var decision = await _dbContext.Set<EntrustmentDecision>()
            .AsNoTracking()
            .Where(d => d.Id == decisionId)
            .Select(d => new { d.Id, d.Status, d.ExpiresOn, d.RevokedOn, d.SupersededByDecisionId })
            .FirstOrDefaultAsync(cancellationToken);
        if (decision is null)
        {
            return null;
        }

        var today = ProgrammeCalendar.DateOf(_timeProvider.GetUtcNow().UtcDateTime);
        var status = EntrustmentDecisionStatusRules.EffectiveOn(decision.Status, decision.ExpiresOn, today);
        switch (status)
        {
            case EntrustmentDecisionStatus.Active:
                return new StarStatusNowDto(decision.Id, InForce: true, Why: null);

            case EntrustmentDecisionStatus.Superseded when decision.SupersededByDecisionId is { } successorId:
                var successorIssuedOn = await _dbContext.Set<EntrustmentDecision>()
                    .AsNoTracking()
                    .Where(d => d.Id == successorId)
                    .Select(d => (DateOnly?)d.IssuedOn)
                    .FirstOrDefaultAsync(cancellationToken);
                return new StarStatusNowDto(decision.Id, InForce: false, StarWording.Superseded(successorId, successorIssuedOn));

            case EntrustmentDecisionStatus.Revoked:
                return new StarStatusNowDto(
                    decision.Id,
                    InForce: false,
                    decision.RevokedOn is { } revokedOn ? $"Revoked on {EmailWords.DayAtTime(revokedOn)}." : "Revoked.");

            case EntrustmentDecisionStatus.Expired:
                return new StarStatusNowDto(
                    decision.Id, InForce: false, StarWording.Why(EntrustmentDecisionStatus.Expired, null, null, decision.ExpiresOn));

            default:
                return new StarStatusNowDto(decision.Id, InForce: false, $"{status}.");
        }
    }

    private static string WithoutWhitespace(string text)
    {
        var kept = new StringBuilder(text.Length);
        foreach (var rune in text.EnumerateRunes())
        {
            // A zero-width space (U+200B) or a byte-order mark (U+FEFF) is no whitespace to .NET, but pasted it is as
            // invisible as one, and a refusal could only name an invisible character (T379, B6).
            if (!Rune.IsWhiteSpace(rune) && rune.Value is not (0x200B or 0xFEFF))
            {
                kept.Append(rune.ToString());
            }
        }

        return kept.ToString();
    }
}
