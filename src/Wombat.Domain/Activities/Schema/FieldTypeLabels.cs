namespace Wombat.Domain.Activities.Schema;

/// <summary>
/// A field type as a person reads it: "Long text", "Multi-choice", "EPA", "Procedure reference", else its name ("Choice",
/// "Scale"). The builder's words and the Domain's refusals both read it here (flow 21, T420), so the two cannot differ.
/// </summary>
public static class FieldTypeLabels
{
    public static string For(FieldType type) => type switch
    {
        FieldType.LongText => "Long text",
        FieldType.MultiChoice => "Multi-choice",
        FieldType.Epa => "EPA",
        FieldType.ProcedureRef => "Procedure reference",
        _ => type.ToString()
    };
}
