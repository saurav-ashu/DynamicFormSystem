using DynamicFormSystem.Api.Data;
using DynamicFormSystem.Api.Data.Entities;
using DynamicFormSystem.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DynamicFormSystem.Api.Services;

public interface IFormConfigService
{
    Task<FormConfigDto?> GetFormConfigAsync(string formKey, int? version);
}

public class FormConfigService : IFormConfigService
{
    private readonly AppDbContext _context;
    private readonly Dictionary<string, IOptionsSourceResolver> _resolvers;

    public FormConfigService(AppDbContext context, IEnumerable<IOptionsSourceResolver> resolvers)
    {
        _context = context;
        _resolvers = resolvers.ToDictionary(r => r.SourceKey);
    }

    public async Task<FormConfigDto?> GetFormConfigAsync(string formKey, int? version)
    {
        var query = _context.FormDefinitions
            .Include(fd => fd.Fields.OrderBy(f => f.DisplayOrder))
                .ThenInclude(f => f.Options.OrderBy(o => o.DisplayOrder))
            .Include(fd => fd.Fields)
                .ThenInclude(f => f.ValidationRules)
            .Where(fd => fd.FormKey == formKey && fd.IsActive);

        var definition = version.HasValue
            ? await query.FirstOrDefaultAsync(fd => fd.Version == version)
            : await query.OrderByDescending(fd => fd.Version).FirstOrDefaultAsync();

        if (definition is null) return null;

        var fieldDtos = new List<FormFieldDto>();
        foreach (var field in definition.Fields.Where(f => f.IsActive).OrderBy(f => f.DisplayOrder))
        {
            var options = field.OptionsSource is not null && _resolvers.TryGetValue(field.OptionsSource, out var resolver)
                ? await resolver.ResolveAsync()
                : field.Options.Select(o => o.OptionValue).ToList();

            fieldDtos.Add(new FormFieldDto
            {
                Id = field.FieldKey,
                Label = field.Label,
                Type = field.InputType,
                Required = field.IsRequired,
                Order = field.DisplayOrder,
                ColumnSpan = field.ColumnSpan,
                Placeholder = field.Placeholder,
                DefaultValue = field.DefaultValue,
                Options = options.Count > 0 ? options : null,
                Validation = MapValidation(field.ValidationRules)
            });
        }

        return new FormConfigDto
        {
            FormId = definition.FormKey,
            Version = definition.Version,
            SectionTitle = definition.SectionTitle,
            Fields = fieldDtos
        };
    }

    private static ValidationDto? MapValidation(ICollection<FieldValidationRule> rules)
    {
        if (rules.Count == 0) return null;
        var dto = new ValidationDto();
        foreach (var rule in rules)
        {
            switch (rule.RuleType)
            {
                case "maxLength": dto.MaxLength = int.Parse(rule.RuleValue!); break;
                case "minLength": dto.MinLength = int.Parse(rule.RuleValue!); break;
                case "regex": dto.Regex = rule.RuleValue; break;
                case "numeric": dto.Numeric = true; break;
                case "email": dto.Email = true; break;
                case "min": dto.Min = decimal.Parse(rule.RuleValue!); break;
                case "max": dto.Max = decimal.Parse(rule.RuleValue!); break;
            }
        }
        return dto;
    }
}