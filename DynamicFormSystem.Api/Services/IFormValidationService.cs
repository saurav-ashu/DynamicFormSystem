using DynamicFormSystem.Api.Data.Entities;
using DynamicFormSystem.Api.DTOs;
using System.Text.RegularExpressions;

namespace DynamicFormSystem.Api.Services;

public interface IFormValidationService
{
    Task<List<FieldErrorDto>> ValidateAsync(FormDefinition formDefinition, Dictionary<string, string?> values);
}

public class FormValidationService : IFormValidationService
{
    private readonly Dictionary<string, IOptionsSourceResolver> _resolvers;

    public FormValidationService(IEnumerable<IOptionsSourceResolver> resolvers)
    {
        _resolvers = resolvers.ToDictionary(r => r.SourceKey);
    }

    public async Task<List<FieldErrorDto>> ValidateAsync(FormDefinition formDefinition, Dictionary<string, string?> values)
    {
        var errors = new List<FieldErrorDto>();

        foreach (var field in formDefinition.Fields.Where(f => f.IsActive))
        {
            values.TryGetValue(field.FieldKey, out var rawValue);
            var value = rawValue?.Trim();
            var isEmpty = string.IsNullOrWhiteSpace(value);

            if (field.IsRequired && isEmpty)
            {
                errors.Add(new FieldErrorDto { Field = field.FieldKey, Message = $"{field.Label} is required" });
                continue;
            }

            if (isEmpty) continue; // optional + not provided -> nothing further to check

            foreach (var rule in field.ValidationRules)
            {
                var message = ValidateRule(field, rule, value!);
                if (message is not null)
                    errors.Add(new FieldErrorDto { Field = field.FieldKey, Message = message });
            }

            if (field.InputType == "dropdown")
            {
                var allowed = field.OptionsSource is not null && _resolvers.TryGetValue(field.OptionsSource, out var resolver)
                    ? await resolver.ResolveAsync()
                    : field.Options.Select(o => o.OptionValue).ToList();

                if (allowed.Count > 0 && !allowed.Contains(value))
                    errors.Add(new FieldErrorDto { Field = field.FieldKey, Message = $"{field.Label} must be one of the allowed options" });
            }
        }

        return errors;
    }

    private static string? ValidateRule(FormField field, FieldValidationRule rule, string value)
    {
        switch (rule.RuleType)
        {
            case "maxLength":
                var maxLen = int.Parse(rule.RuleValue!);
                return value.Length > maxLen ? rule.ErrorMessage ?? $"{field.Label} must be {maxLen} characters or fewer" : null;

            case "minLength":
                var minLen = int.Parse(rule.RuleValue!);
                return value.Length < minLen ? rule.ErrorMessage ?? $"{field.Label} must be at least {minLen} characters" : null;

            case "regex":
                return !Regex.IsMatch(value, rule.RuleValue!) ? rule.ErrorMessage ?? $"{field.Label} is not in a valid format" : null;

            case "numeric":
                return !decimal.TryParse(value, out _) ? rule.ErrorMessage ?? $"{field.Label} must be numeric" : null;

            case "min":
                var minVal = decimal.Parse(rule.RuleValue!);
                return decimal.TryParse(value, out var v1) && v1 < minVal ? rule.ErrorMessage ?? $"{field.Label} must be at least {minVal}" : null;

            case "max":
                var maxVal = decimal.Parse(rule.RuleValue!);
                return decimal.TryParse(value, out var v2) && v2 > maxVal ? rule.ErrorMessage ?? $"{field.Label} must be at most {maxVal}" : null;

            case "email":
                return !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? rule.ErrorMessage ?? $"{field.Label} must be a valid email" : null;

            default:
                return null;
        }
    }
}