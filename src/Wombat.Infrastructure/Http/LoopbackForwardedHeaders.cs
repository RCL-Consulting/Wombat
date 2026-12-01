using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;

namespace Wombat.Infrastructure.Http;

/// <summary>
/// The forwarded-headers setup both hosts run behind Caddy (T156; the API host since T287): <c>X-Forwarded-For</c> and
/// <c>X-Forwarded-Proto</c> believed from the loopback proxy only.
/// </summary>
/// <remarks>
/// <para>
/// Caddy terminates TLS and reaches Kestrel over loopback as plain HTTP, so without this a host sees Caddy as every
/// client and every request as HTTP: the per-address limits (<see cref="ClientAddress" />: the sign-in throttle, the MSF
/// respondent limits) count one client, and a Secure cookie is issued for a request the app thinks insecure. Until T287
/// the API host had none, so its MSF limits counted Caddy.
/// </para>
/// <para>
/// From any other peer the headers are ignored, and the peer's own address and scheme stand: bound anywhere but loopback,
/// a client could otherwise name the address the limits count. The middleware reads an IPv4 address mapped into IPv6 as
/// the IPv4 one, so a dual-stack socket's <c>::ffff:127.0.0.1</c> is loopback too. Run it first, before anything reads the
/// client's address or scheme.
/// </para>
/// </remarks>
public static class LoopbackForwardedHeaders
{
    /// <summary>The options: the two headers, from IPv4 and IPv6 loopback only.</summary>
    public static ForwardedHeadersOptions Options()
    {
        var options = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        };
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
        options.KnownProxies.Add(IPAddress.Loopback);
        options.KnownProxies.Add(IPAddress.IPv6Loopback);
        return options;
    }

    /// <summary>Runs the forwarded-headers middleware with <see cref="Options" />.</summary>
    public static IApplicationBuilder UseLoopbackForwardedHeaders(this IApplicationBuilder app)
        => app.UseForwardedHeaders(Options());
}
