using System.ComponentModel.DataAnnotations;
using System.Reflection;
using FluentAssertions;
using Wombat.Web.Components;

namespace Wombat.Web.Tests.Accessibility;

/// <summary>
/// T324: a refused field is named by its own label, never by its model property. DataAnnotations writes "The ShortCode
/// field is required." for an attribute that carries no <c>ErrorMessage</c> on a property with no <c>[Display(Name)]</c>,
/// and "The field CurriculumId must be between 1 and 2147483647." for a bare <c>[Range]</c>. So every validation attribute
/// on a Wombat.Web form model either says its message in the product's voice or names the field as its label does.
/// </summary>
public sealed class ValidationMessageTests
{
    private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    public void EveryValidationAttribute_InWombatWeb_SaysItsMessage_OrNamesItsField()
    {
        var checkedAttributes = AttributedMembers(typeof(App).Assembly).ToList();

        checkedAttributes.Should().HaveCountGreaterThanOrEqualTo(15,
            "guard: the scan finds the form models' attributes (InviteAPerson, NewCampaign, ReviewDetail), or it proves nothing");
        checkedAttributes.Where(item => !SaysItsMessage(item.Member, item.Attribute))
            .Select(item => $"{item.Member.DeclaringType!.FullName}.{item.Member.Name}: [{item.Attribute.GetType().Name}]")
            .Should().BeEmpty("a refused field is named by its label, not its property (T324)");
    }

    [Fact]
    public void TheRule_FailsABareAttribute()
    {
        // The mutation check, kept: a model like CurriculumItemFormModel's old [Range(1, int.MaxValue)] fails the rule, and
        // the same attribute with a message, or on a property named for its label, passes.
        var found = AttributedMembers(typeof(ValidationMessageTests).Assembly)
            .Where(item => item.Member.DeclaringType == typeof(Mutants))
            .ToDictionary(item => item.Member.Name, item => SaysItsMessage(item.Member, item.Attribute));

        found.Should().Equal(new Dictionary<string, bool>
        {
            [nameof(Mutants.Bare)] = false,
            [nameof(Mutants.WithMessage)] = true,
            [nameof(Mutants.WithDisplayName)] = true,
        });
    }

    private static IEnumerable<(MemberInfo Member, ValidationAttribute Attribute)> AttributedMembers(Assembly assembly)
        => Loadable(assembly)
            .SelectMany(type => type.GetProperties(Members).Cast<MemberInfo>().Concat(type.GetFields(Members)))
            .SelectMany(member => member.GetCustomAttributes<ValidationAttribute>(inherit: false)
                .Select(attribute => (member, attribute)));

    private static bool SaysItsMessage(MemberInfo member, ValidationAttribute attribute)
        => !string.IsNullOrWhiteSpace(attribute.ErrorMessage)
            || attribute.ErrorMessageResourceType is not null
            || !string.IsNullOrWhiteSpace(member.GetCustomAttribute<DisplayAttribute>()?.Name);

    private static IEnumerable<Type> Loadable(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.OfType<Type>();
        }
    }

    private sealed class Mutants
    {
        [Range(1, int.MaxValue)]
        public int Bare { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Choose a curriculum.")]
        public int WithMessage { get; set; }

        [Display(Name = "Short code")]
        [Required]
        public string? WithDisplayName { get; set; }
    }
}
