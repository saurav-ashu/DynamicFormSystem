using DynamicFormSystem.Api.Data;
using DynamicFormSystem.Api.Data.Entities;
using DynamicFormSystem.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DynamicFormSystem.Api.Services;

public class FormSubmitResult
{
    public bool Success { get; set; }
    public bool FormNotFound { get; set; }
    public string? RecordId { get; set; }
    public List<FieldErrorDto> Errors { get; set; } = new();
}

public interface IFormSubmissionService
{
    Task<FormSubmitResult> SubmitAsync(string formKey, int? version, Dictionary<string, string?> values, int? submittedByUserId);
}

public class FormSubmissionService : IFormSubmissionService
{
    private readonly AppDbContext _context;
    private readonly IFormValidationService _validationService;

    public FormSubmissionService(AppDbContext context, IFormValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    public async Task<FormSubmitResult> SubmitAsync(string formKey, int? version, Dictionary<string, string?> values, int? submittedByUserId)
    {
        var query = _context.FormDefinitions
            .Include(fd => fd.Fields).ThenInclude(f => f.Options)
            .Include(fd => fd.Fields).ThenInclude(f => f.ValidationRules)
            .Where(fd => fd.FormKey == formKey && fd.IsActive);

        var definition = version.HasValue
            ? await query.FirstOrDefaultAsync(fd => fd.Version == version)
            : await query.OrderByDescending(fd => fd.Version).FirstOrDefaultAsync();

        if (definition is null)
            return new FormSubmitResult { Success = false, FormNotFound = true };

        var errors = await _validationService.ValidateAsync(definition, values);
        if (errors.Count > 0)
            return new FormSubmitResult { Success = false, Errors = errors };

        var submission = new FormSubmission
        {
            FormDefinitionId = definition.Id,
            SubmittedByUserId = submittedByUserId,
            SubmittedAt = DateTime.UtcNow
        };

        var fieldIdsByKey = definition.Fields.Where(f => f.IsActive).ToDictionary(f => f.FieldKey, f => f.Id);
        foreach (var kvp in values)
        {
            if (fieldIdsByKey.TryGetValue(kvp.Key, out var fieldId))
                submission.Values.Add(new FormSubmissionValue { FormFieldId = fieldId, Value = kvp.Value });
        }

        _context.FormSubmissions.Add(submission);
        await _context.SaveChangesAsync();

        return new FormSubmitResult { Success = true, RecordId = submission.Id.ToString() };
    }
}