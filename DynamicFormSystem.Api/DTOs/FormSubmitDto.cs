namespace DynamicFormSystem.Api.DTOs;

public class FormSubmitRequestDto
{
    public string? FormId { get; set; }
    public int? Version { get; set; }
    public Dictionary<string, string?> Values { get; set; } = new();
}

public class FormSubmitSuccessDto
{
    public string Status { get; set; } = "success";
    public string Message { get; set; } = "Form submitted successfully";
    public string RecordId { get; set; } = default!;
}

public class FormSubmitErrorDto
{
    public string Status { get; set; } = "error";
    public List<FieldErrorDto> Errors { get; set; } = new();
}

public class FieldErrorDto
{
    public string Field { get; set; } = default!;
    public string Message { get; set; } = default!;
}