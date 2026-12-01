using FluentAssertions;
using Wombat.Application.Features.Activities.Dtos;
using Wombat.Web.Components.Shared.Activities;
using Wombat.Web.Tests.TestSupport;

namespace Wombat.Web.Tests.Activities;

/// <summary>T342, flow 03 (R3-Spec § 1): the words My activities and Needs you print, in one place (C11).</summary>
public sealed class ActivityListWordsTests
{
    [Fact]
    public void AReturn_IsDatedOnTheSouthAfricanCalendar()
    {
        // 22:30 UTC on the 28th is already the 29th in South Africa.
        var row = ActivityRows.Returned(1) with
        {
            Returned = new ActivityReturnDto("sarah", "Sarah Botha", new DateTime(2026, 9, 28, 22, 30, 0, DateTimeKind.Utc), null)
        };

        ActivityListWords.NeedsYouWhy(row).Should().Be("Returned to you by Sarah Botha on 2026-09-29. Change it and submit again.");
    }

    [Fact]
    public void ADraft_IsNotSaidToBePrivate()
        => ActivityListWords.NeedsYouWhy(ActivityRows.Row(1)).Should().Be("Not submitted yet. It is in nobody's inbox until you submit it.");

    [Theory]
    [InlineData("submit", false, "Not submitted yet. It is in nobody's inbox until you submit it.")]
    [InlineData("log", true, "Not logged yet. Nothing happens to it until you log it.")]
    [InlineData("record", true, "Not recorded yet. Nothing happens to it until you record it.")]
    [InlineData("sign_off", false, "Not signed off yet. It is in nobody's inbox until you sign it off.")]
    [InlineData("send", false, "Not sent yet. It is in nobody's inbox until you send it.")]
    [InlineData("write", true, "Not written yet. Nothing happens to it until you write it.")]
    [InlineData("set", true, "Not set yet. Nothing happens to it until you set it.")]
    public void ADraftsLine_NamesItsAuthorsMove(string move, bool finishes, string expected)
        => ActivityListWords.NeedsYouWhy(ActivityRows.Row(1) with { AuthorMoveKey = move, AuthorMoveFinishes = finishes })
            .Should().Be(expected);

    [Fact]
    public void ADraftHeldBySomeoneElse_SaysTheyAct_InTheThirdPerson()
    {
        DraftWords.For("submit", false).Until("Sipho Ndlovu").Should().Be("It is in nobody's inbox until Sipho Ndlovu submits it.");
        DraftWords.For("log", true).Until("Sipho Ndlovu").Should().Be("Nothing happens to it until Sipho Ndlovu logs it.");
        DraftWords.For("record_discussion", false).Until("Sipho Ndlovu")
            .Should().Be("It is in nobody's inbox until Sipho Ndlovu records the discussion.");
        DraftWords.For(null, true).Should().Be(DraftWords.Submit, "no move known reads as Submit");
    }

    [Theory]
    [InlineData(ActivityTypeShape.Rated, "to David Naidoo")]
    [InlineData(ActivityTypeShape.DiscussedOrReviewed, "with David Naidoo")]
    [InlineData(ActivityTypeShape.LoggedByYou, "to David Naidoo")]
    public void TheSecondLine_IsToOrWith_ByTheTypesShape(ActivityTypeShape shape, string expected)
        => ActivityListWords.NomineeLine(ActivityRows.Row(1, shape: shape)).Should().Be(expected);

    [Fact]
    public void TheSecondLine_IsLeftOut_WithoutANominee_OrWhenTheNameCarriesThem()
    {
        ActivityListWords.NomineeLine(ActivityRows.Row(1, nominee: null)).Should().BeNull();
        ActivityListWords.NomineeLine(ActivityRows.Row(1) with { DisplayNameHasNominee = true }).Should().BeNull();
    }

    [Fact]
    public void WhoHasIt_NamesAnotherAuthor_AndSaysDashWhenUnknown()
    {
        ActivityListWords.WhoHasIt(ActivityRows.Row(1, holder: new ActivityHolderDto(ActivityHolderKind.Author, "t", "Sipho Ndlovu", false, null)))
            .Should().Be("Sipho Ndlovu");
        ActivityListWords.WhoHasIt(ActivityRows.Row(1) with { Holder = null }).Should().Be("—");
    }

    [Fact]
    public void AnUnnamedRow_IsNamedByItsType()
        => ActivityListWords.NameOf(ActivityRows.Row(1) with { DisplayName = null }).Should().Be("Mini-CEX (Paediatrics)");

    [Theory]
    [InlineData(1, "1 item")]
    [InlineData(2, "2 items")]
    public void ACount_IsReadAsWords(int count, string expected)
        => ActivityListWords.ItemCount(count).Should().Be(expected);
}
