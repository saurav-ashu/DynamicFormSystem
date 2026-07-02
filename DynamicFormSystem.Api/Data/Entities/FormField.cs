namespace DynamicFormSystem.Api.Data.Entities;

public class FormField
{
    public int Id { get; set; }
    public int FormDefinitionId { get; set; }
    public string FieldKey { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string InputType { get; set; } = default!;
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; }
    public string? DefaultValue { get; set; }
    public string? Placeholder { get; set; }
    public int ColumnSpan { get; set; } = 1;
    public string? OptionsSource { get; set; }
    public bool IsActive { get; set; } = true;

    public FormDefinition FormDefinition { get; set; } = default!;
    public ICollection<FieldOption> Options { get; set; } = new List<FieldOption>();
    public ICollection<FieldValidationRule> ValidationRules { get; set; } = new List<FieldValidationRule>();
}