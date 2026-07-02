namespace DynamicFormSystem.Api.Data.Entities;

public class FieldValidationRule
{
    public int Id { get; set; }
    public int FormFieldId { get; set; }
    public string RuleType { get; set; } = default!;
    public string? RuleValue { get; set; }
    public string? ErrorMessage { get; set; }

    public FormField FormField { get; set; } = default!;
}