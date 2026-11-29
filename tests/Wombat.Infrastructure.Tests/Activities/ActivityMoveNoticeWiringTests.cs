using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wombat.Application;
using Wombat.Application.Features.Activities.Services;
using Wombat.Infrastructure.Activities;

namespace Wombat.Infrastructure.Tests.Activities;

/// <summary>
/// T320, D58: the container's <see cref="IActivityService" /> mails. Its <c>AccountNotices</c> is an optional constructor
/// argument (so the tests that build the service by hand need none), which a composition that forgot to register it
/// would leave null without a word: every move would then mail nobody.
/// </summary>
public sealed class ActivityMoveNoticeWiringTests
{
    [Fact]
    public void TheContainersActivityService_HoldsAccountNotices()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=t403_never_opened"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<IActivityService>();

        service.Should().BeOfType<ActivityService>().Which.SendsMoveNotices.Should().BeTrue();
    }
}
