using System.Collections.Concurrent;
using Wombat.Infrastructure.Http;

namespace Wombat.Web.Security;

/// <summary>
/// The forgotten-password page's limits (T340, T414): <see cref="ClientLimit" /> requests in <see cref="ClientWindow" /> from
/// one client address; <see cref="AddressLimit" /> links in <see cref="AddressWindow" /> for one email address asked from one
/// network; and <see cref="AddressTotalLimit" /> links in the same window for one email address, whoever asks.
/// </summary>
/// <remarks>
/// <para>
/// <b>Per client</b>, as the sign-in throttle counts (<see cref="SignInThrottle" />, T156: one address, an IPv6 client by its
/// /64): every request counts, since none checks a password and none can be told a success. A client past its limit is
/// told so (<see cref="PasswordResetOutcome.TooManyRequests" />): that says nothing about any account. It stops one client
/// walking a list of addresses, and one client filling a mailbox.
/// </para>
/// <para>
/// <b>Per address and network</b>: the links one email address may be sent at the asking of one network (the client
/// address the per-client limit counts by). Past it a request is answered as every other is, "Check your email", and no
/// mail is sent. Saying so would say nothing about whether an account holds the address either, but a quiet answer gives a
/// client spread over many addresses nothing to watch. Until T414 this limit counted the address alone, whoever asked, so
/// three requests from a stranger held back the owner's own links for an hour: the owner, asking from another network, now
/// has a count of their own.
/// </para>
/// <para>
/// <b>Per address, whoever asks</b>: a larger total over every network, so many clients together still cannot fill one
/// person's mailbox. A stranger who reaches it from enough networks holds the owner's links back as before, and the
/// answer's bold line, the administrator's reset, remains the way round that (DESIGN.md). Both address counts are taken
/// only while the other allows: a request one refuses spends nothing of the other.
/// </para>
/// <para>
/// Addresses are compared trimmed and whatever their case, and held only as a hash, in memory. A fixed window per key from
/// its first request, swept out once it has ended, as the sign-in throttle's. It lives in the process: a restart forgets
/// it.
/// </para>
/// </remarks>
public sealed class PasswordResetThrottle
{
    /// <summary>Requests one client may make in a <see cref="ClientWindow" />.</summary>
    public const int ClientLimit = 5;

    /// <summary>How long a client's count lasts, from its first request.</summary>
    public static readonly TimeSpan ClientWindow = TimeSpan.FromMinutes(15);

    /// <summary>Links one email address may be sent in an <see cref="AddressWindow" /> at the asking of one network.</summary>
    public const int AddressLimit = 3;

    /// <summary>Links one email address may be sent in an <see cref="AddressWindow" />, whoever asks (T414).</summary>
    public const int AddressTotalLimit = 10;

    /// <summary>How long an address's counts last, from its first request.</summary>
    public static readonly TimeSpan AddressWindow = TimeSpan.FromHours(1);

    private readonly FixedWindows _clients;
    private readonly FixedWindows _addressesByNetwork;
    private readonly FixedWindows _addresses;

    public PasswordResetThrottle(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        _clients = new FixedWindows(clock, ClientLimit, ClientWindow);
        _addressesByNetwork = new FixedWindows(clock, AddressLimit, AddressWindow);
        _addresses = new FixedWindows(clock, AddressTotalLimit, AddressWindow);
    }

    /// <summary>
    /// Counts a request from the request's client. Null when it may go on; else how long until the client's window ends.
    /// </summary>
    public TimeSpan? RefuseClient(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return _clients.Take("client:" + ClientAddress.Of(context));
    }

    /// <summary>
    /// Counts a link for <paramref name="email" /> asked from the request's network: whether one may be sent. The network's
    /// count is taken first, and the address's total only when it allows, so a network past its own limit spends nothing of
    /// the total the owner's network shares.
    /// </summary>
    public bool AllowsAddress(HttpContext context, string email)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(email);
        var key = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(email.Trim().ToUpperInvariant())));
        return _addressesByNetwork.Take("address:" + key + "|client:" + ClientAddress.Of(context)) is null
               && _addresses.Take("address:" + key) is null;
    }

    /// <summary>A count per key in a fixed window from the key's first request.</summary>
    private sealed class FixedWindows(TimeProvider clock, int limit, TimeSpan window)
    {
        private readonly ConcurrentDictionary<string, Window> _windows = new(StringComparer.Ordinal);
        private long _nextSweepTicks;

        /// <summary>Counts one for <paramref name="key" />: null when within the limit, else the time left in its window.</summary>
        public TimeSpan? Take(string key)
        {
            var now = clock.GetUtcNow();
            Sweep(now);

            while (true)
            {
                var current = _windows.GetOrAdd(key, static (_, ends) => new Window(ends), now + window);
                lock (current)
                {
                    if (current.Retired)
                    {
                        continue;
                    }

                    if (now >= current.Ends)
                    {
                        current.Ends = now + window;
                        current.Count = 0;
                    }

                    if (current.Count >= limit)
                    {
                        return current.Ends - now;
                    }

                    current.Count++;
                    return null;
                }
            }
        }

        private void Sweep(DateTimeOffset now)
        {
            var due = Interlocked.Read(ref _nextSweepTicks);
            if (now.UtcTicks < due || Interlocked.CompareExchange(ref _nextSweepTicks, (now + window).UtcTicks, due) != due)
            {
                return;
            }

            foreach (var (key, current) in _windows)
            {
                lock (current)
                {
                    if (now < current.Ends)
                    {
                        continue;
                    }

                    current.Retired = true;
                    _windows.TryRemove(new KeyValuePair<string, Window>(key, current));
                }
            }
        }

        private sealed class Window(DateTimeOffset ends)
        {
            public DateTimeOffset Ends { get; set; } = ends;

            public int Count { get; set; }

            public bool Retired { get; set; }
        }
    }
}
