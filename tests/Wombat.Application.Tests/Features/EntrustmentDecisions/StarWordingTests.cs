using FluentAssertions;
using Wombat.Application.Features.EntrustmentDecisions;
using Wombat.Domain.EntrustmentDecisions;

namespace Wombat.Application.Tests.Features.EntrustmentDecisions;

/// <summary>
/// T405 (flow 20, cdS10): the STAR words moved from the web app's <c>StarWords</c> to Application, taking primitives, so
/// the pages and the PDFs say a STAR's end the same way. The PDF's supersession line adds ", at level ‹l›".
/// </summary>
public sealed class StarWordingTests
{
    [Fact]
    public void Since_IsTheRevocationsSouthAfricanDay_OrTheDayAfterTheExpiry()
    {
        StarWording.Since(EntrustmentDecisionStatus.Revoked, new DateTime(2026, 11, 28, 22, 30, 0, DateTimeKind.Utc), null)
            .Should().Be(new DateOnly(2026, 11, 29), "22:30 UTC is already the next day in South Africa");
        StarWording.Since(EntrustmentDecisionStatus.Expired, null, new DateOnly(2026, 12, 19)).Should().Be(new DateOnly(2026, 12, 20));
        StarWording.Since(EntrustmentDecisionStatus.Superseded, null, new DateOnly(2026, 12, 19)).Should().BeNull();
        StarWording.Since(EntrustmentDecisionStatus.Active, null, null).Should().BeNull();
    }

    [Fact]
    public void Why_NamesTheReviser_OrTheExpiry()
    {
        StarWording.Why(EntrustmentDecisionStatus.Revoked, "Refilwe Mokoena", "Staged on evidence about PAED-001.", null)
            .Should().Be("Revoked by Refilwe Mokoena: Staged on evidence about PAED-001.");
        StarWording.Why(EntrustmentDecisionStatus.Revoked, null, null, null).Should().Be("Revoked.");
        StarWording.Why(EntrustmentDecisionStatus.Expired, null, null, new DateOnly(2026, 12, 19))
            .Should().Be("Its expiry date, 2026-12-19, passed.");
        StarWording.Why(EntrustmentDecisionStatus.Expired, null, null, null)
            .Should().Be("Expired.", "a why is never empty, even for an expired STAR with no expiry date held (CR-1)");
        StarWording.Why(EntrustmentDecisionStatus.Active, null, null, null).Should().BeEmpty();
    }

    [Fact]
    public void Superseded_AddsTheLevel_OnlyWhenGiven()
    {
        StarWording.Superseded(18, new DateOnly(2026, 11, 29)).Should().Be("Superseded by STAR #18, issued 2026-11-29.");
        StarWording.Superseded(18, new DateOnly(2026, 11, 29), "5").Should().Be("Superseded by STAR #18, issued 2026-11-29, at level 5.");
        StarWording.Superseded(18, null).Should().Be("Superseded by STAR #18.");
    }

    [Fact]
    public void RowLine_IsTheRegistersLine()
    {
        StarWording.RowLine(EntrustmentDecisionStatus.Revoked, new DateTime(2026, 11, 29, 5, 39, 0, DateTimeKind.Utc),
                "Refilwe Mokoena", "Staged on another EPA.", null, null)
            .Should().Be("Revoked 2026-11-29 at 07:39 SAST by Refilwe Mokoena: Staged on another EPA.");
        StarWording.RowLine(EntrustmentDecisionStatus.Superseded, null, null, null, 18, new DateOnly(2026, 11, 29))
            .Should().Be("Superseded by STAR #18, issued 2026-11-29.");
        StarWording.RowLine(EntrustmentDecisionStatus.Active, null, null, null, null, null).Should().BeNull();
    }
}
