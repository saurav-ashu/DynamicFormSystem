using Microsoft.AspNetCore.Http;

namespace DynamicFormSystem.Api.Data.Entities;

public class FormDefinition
{
    public int Id { get; set; }
    public string FormKey { get; set; } = default!;
    public int Version { get; set; } = 1;
    public string SectionTitle { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<FormField> Fields { get; set; } = new List<FormField>();
}