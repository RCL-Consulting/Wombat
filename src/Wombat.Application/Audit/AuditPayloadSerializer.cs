using System.Reflection;
using System.Security.Claims;
using System.Text.Json;

namespace Wombat.Application.Audit;

/// <summary>
/// Serializes a command request to a compact JSON summary, redacting any properties
/// marked with <see cref="RedactAttribute"/>.
/// </summary>
/// <remarks>
/// Nothing bounds the output's size, and nothing should (T114): a command's payload is kept whole, because a cut one
/// is not a record of what was done. Some are several KB by design: an activity type's draft save carries its whole
/// schema, workflow and credit documents, which are exactly what an administrator audits, so they are neither redacted
/// nor cut (the entry's page scrolls them inside their region, flow 18). Content that is large and not worth keeping
/// (file bytes, blob content) is annotated with [Redact] instead.
/// </remarks>
public static class AuditPayloadSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DictionaryKeyPolicy = JsonNamingPolicy.CamelCase
    };

    public static string Serialize(object request)
    {
        var type = request.GetType();
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        var dict = new Dictionary<string, object?>(properties.Length);

        foreach (var prop in properties)
        {
            if (prop.GetCustomAttribute<RedactAttribute>() is not null)
            {
                dict[prop.Name] = "[REDACTED]";
            }
            else if (typeof(ClaimsPrincipal).IsAssignableFrom(prop.PropertyType) ||
                     typeof(ClaimsIdentity).IsAssignableFrom(prop.PropertyType))
            {
                // ClaimsPrincipal / ClaimsIdentity have self-referencing Claim.Subject graphs
                // that blow up System.Text.Json's cycle detection. The actor's identity is
                // captured separately on AuditEntry (ActorUserId / ActorDisplay), so nothing
                // useful is lost by summarising it here.
                dict[prop.Name] = "[PRINCIPAL]";
            }
            else
            {
                try
                {
                    dict[prop.Name] = prop.GetValue(request);
                }
                catch
                {
                    dict[prop.Name] = "[ERROR_READING]";
                }
            }
        }

        return JsonSerializer.Serialize(dict, Options);
    }
}
