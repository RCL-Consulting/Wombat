using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Wombat.Infrastructure.Scheduling;
using Wombat.Integration.Tests.TestSupport;

namespace Wombat.Integration.Tests.Hosting;

/// <summary>
/// T287: the API host believes <c>X-Forwarded-For</c> and <c>X-Forwarded-Proto</c> from the loopback proxy only, as the
/// Web host has since T156 (<c>SignInThrottleFlowTests.XForwardedFor_IsBelievedFromTheLoopbackProxyOnly</c>). Until T287
/// it ran no forwarded-headers middleware, so behind Caddy every respondent was Caddy to the MSF limits, and every request
/// HTTP.
/// </summary>
/// <remarks>
/// The whole of <c>Wombat.Api</c>'s <c>Program.cs</c> on a schema of its own. What the app believed is read where the
/// pipeline leaves it: a startup filter wraps the host's own pipeline, and reads the connection after the request has run
/// through it, the forwarded-headers middleware having rewritten it in place.
/// </remarks>
public sealed class ApiForwardedHeadersFlowTests : IAsyncLifetime
{
    private readonly string _schemaName = TestDatabase.NewSchemaName();
    private readonly Seen _seen = new();
    private ApiFactory? _factory;

    public async Task InitializeAsync()
    {
        await TestDatabase.CreateSchemaAsync(_schemaName);
        _factory = new ApiFactory(TestDatabase.SchemaConnectionString(_schemaName), _seen);
        _factory.CreateClient().Dispose();
    }

    public async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await TestDatabase.DropSchemaAsync(_schemaName);
    }

    [Theory]
    [InlineData("127.0.0.1", "198.51.100.7", "https")]
    [InlineData("::1", "198.51.100.7", "https")]
    [InlineData("::ffff:127.0.0.1", "198.51.100.7", "https")]
    [InlineData("203.0.113.9", "203.0.113.9", "http")]
    [InlineData("10.0.0.5", "10.0.0.5", "http")]
    public async Task TheForwardedClientAndScheme_AreBelievedFromTheLoopbackProxyOnly(string peer, string client, string scheme)
    {
        var answered = await _factory!.Server.SendAsync(context =>
        {
            context.Request.Method = HttpMethods.Get;
            context.Request.Path = "/health";
            context.Request.Scheme = "http";
            context.Connection.RemoteIpAddress = IPAddress.Parse(peer);
            context.Request.Headers["X-Forwarded-For"] = "198.51.100.7";
            context.Request.Headers["X-Forwarded-Proto"] = "https";
        });

        // Whatever the answer (the API's /health sits behind the fallback policy, and is answered with a challenge): the
        // forwarded headers are read first, before authentication.
        answered.Response.StatusCode.Should().BeOneOf(StatusCodes.Status200OK, StatusCodes.Status302Found);
        var seen = _seen.Last!;
        (seen.Address!.IsIPv4MappedToIPv6 ? seen.Address.MapToIPv4() : seen.Address).ToString().Should().Be(client);
        seen.Scheme.Should().Be(scheme);
    }

    private sealed class Seen
    {
        public Request? Last { get; set; }
    }

    private sealed record Request(IPAddress? Address, string Scheme);

    /// <summary>Reads the connection once the host's own pipeline has run.</summary>
    private sealed class ReadAfterThePipeline(Seen seen) : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
            => app =>
            {
                app.Use(async (context, inner) =>
                {
                    await inner(context);
                    seen.Last = new Request(context.Connection.RemoteIpAddress, context.Request.Scheme);
                });
                next(app);
            };
    }

    private sealed class ApiFactory(string connectionString, Seen seen) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IStartupFilter>(new ReadAfterThePipeline(seen));

                // Nothing here wants the scheduler's jobs, which would write beside the test (MsfRespondEndpointFlowTests).
                services.Remove(services.Single(descriptor =>
                    descriptor.ServiceType == typeof(IHostedService)
                    && descriptor.ImplementationType == typeof(ScheduledJobHost)));
            });
        }
    }
}
