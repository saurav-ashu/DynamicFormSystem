namespace DynamicFormSystem.Api.Data.Entities;

public class FormSubmission
{
    public int Id { get; set; }
    public int FormDefinitionId { get; set; }
    public int? SubmittedByUserId { get; set; }
    public DateTime SubmittedAt { get; set; }

    public FormDefinition FormDefinition { get; set; } = default!;
    public User? SubmittedByUser { get; set; }
    public ICollection<FormSubmissionValue> Values { get; set; } = new List<FormSubmissionValue>();
}