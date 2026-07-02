namespace DynamicFormSystem.Api.Data.Entities;

public class FormSubmissionValue
{
    public int Id { get; set; }
    public int FormSubmissionId { get; set; }
    public int FormFieldId { get; set; }
    public string? Value { get; set; }

    public FormSubmission FormSubmission { get; set; } = default!;
    public FormField FormField { get; set; } = default!;
}