namespace DynamicFormSystem.Api.Data.Entities;

public class FieldOption
{
    public int Id { get; set; }
    public int FormFieldId { get; set; }
    public string OptionValue { get; set; } = default!;
    public string? OptionLabel { get; set; }
    public int DisplayOrder { get; set; }

    public FormField FormField { get; set; } = default!;
}