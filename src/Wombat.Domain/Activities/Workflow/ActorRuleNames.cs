using Wombat.Domain.Identity;

namespace Wombat.Domain.Activities.Workflow;

/// <summary>
/// The names an actor rule may use after <c>role:</c> and <c>scope:</c> (T418): the roles Wombat holds
/// (<see cref="WombatRoles.All" />) and the scopes <c>ActorRuleMatcher</c> resolves. The one list, read by the matcher, by
/// the builder's "Who fills in" check and by the save's (<c>ActorFieldRules.PublishProblems</c>), so the three cannot drift.
/// </summary>
public static class ActorRuleNames
{
    /// <summary>The type itself is unrestricted.</summary>
    public const string GlobalScope = "global";

    /// <summary>The caller's institution is the activity's.</summary>
    public const string InstitutionScope = "institution";

    /// <summary>The caller oversees the activity's speciality, at its institution.</summary>
    public const string SpecialityScope = "speciality";

    /// <summary>The caller oversees the activity's sub-speciality, at its institution.</summary>
    public const string SubSpecialityScope = "subspeciality";

    /// <summary>The older spelling of <see cref="SubSpecialityScope" />, still read.</summary>
    public const string SubSpecialityScopeAlias = "sub_speciality";

    /// <summary>Every scope the matcher resolves.</summary>
    public static readonly IReadOnlyList<string> Scopes =
        [GlobalScope, InstitutionScope, SpecialityScope, SubSpecialityScope, SubSpecialityScopeAlias];

    /// <summary>The first <c>role:</c> in <paramref name="rule" /> naming a role Wombat does not hold, else null.</summary>
    public static string? UnknownRole(ActorRule? rule)
        => Parts(rule).OfType<NamedRoleActorRule>()
            .Select(part => part.Role)
            .FirstOrDefault(role => !WombatRoles.All.Contains(role, StringComparer.Ordinal));

    /// <summary>The first <c>scope:</c> in <paramref name="rule" /> naming a scope the matcher does not resolve, else null.</summary>
    public static string? UnknownScope(ActorRule? rule)
        => Parts(rule).OfType<ScopeMatchActorRule>()
            .Select(part => part.Scope)
            .FirstOrDefault(scope => !Scopes.Contains(scope, StringComparer.Ordinal));

    private static IEnumerable<ActorRule> Parts(ActorRule? rule) => rule switch
    {
        null => [],
        CombinedActorRule combined => combined.Rules.SelectMany(Parts),
        _ => [rule]
    };
}
