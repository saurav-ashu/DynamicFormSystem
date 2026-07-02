namespace DynamicFormSystem.Api.DTOs;

public class FormConfigDto
{
    public string FormId { get; set; } = default!;
    public int Version { get; set; }
    public string SectionTitle { get; set; } = default!;
    public List<FormFieldDto> Fields { get; set; } = new();
}

public class FormFieldDto
{
    public string Id { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string Type { get; set; } = default!;
    public bool Required { get; set; }
    public int Order { get; set; }
    public int ColumnSpan { get; set; } = 1;
    public string? Placeholder { get; set; }
    public string? DefaultValue { get; set; }
    public List<string>? Options { get; set; }
    public ValidationDto? Validation { get; set; }
}

public class ValidationDto
{
    public int? MaxLength { get; set; }
    public int? MinLength { get; set; }
    public string? Regex { get; set; }
    public bool? Numeric { get; set; }
    public decimal? Min { get; set; }
    public decimal? Max { get; set; }
    public bool? Email { get; set; }
}