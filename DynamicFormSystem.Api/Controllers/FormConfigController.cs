using DynamicFormSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DynamicFormSystem.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/form-config")]
public class FormConfigController : ControllerBase
{
    private readonly IFormConfigService _service;
    private readonly IConfiguration _configuration;

    public FormConfigController(IFormConfigService service, IConfiguration configuration)
    {
        _service = service;
        _configuration = configuration;
    }

    [HttpGet]
    public Task<IActionResult> GetDefault([FromQuery] int? version)
    {
        var defaultKey = _configuration["DefaultForm:Key"] ?? "claim-details-v1";
        return GetByKey(defaultKey, version);
    }

    [HttpGet("{formKey}")]
    public async Task<IActionResult> GetByKey(string formKey, [FromQuery] int? version)
    {
        var config = await _service.GetFormConfigAsync(formKey, version);
        if (config is null)
        {
            return NotFound(new
            {
                status = "error",
                message = $"No active form found for '{formKey}'" + (version.HasValue ? $" v{version}" : "")
            });
        }
        return Ok(config);
    }
}