using DynamicFormSystem.Api.DTOs;
using DynamicFormSystem.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace DynamicFormSystem.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/form-submit")]
public class FormSubmitController : ControllerBase
{
    private readonly IFormSubmissionService _service;
    private readonly IConfiguration _configuration;

    public FormSubmitController(IFormSubmissionService service, IConfiguration configuration)
    {
        _service = service;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] FormSubmitRequestDto request)
    {
        var formKey = request.FormId ?? _configuration["DefaultForm:Key"] ?? "claim-details-v1";

        var userIdClaim = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        int? submittedByUserId = userIdClaim is not null ? int.Parse(userIdClaim) : null;

        var result = await _service.SubmitAsync(formKey, request.Version, request.Values, submittedByUserId);

        if (result.FormNotFound)
            return NotFound(new { status = "error", message = $"No active form found for '{formKey}'" });

        if (!result.Success)
            return BadRequest(new FormSubmitErrorDto { Errors = result.Errors });

        return Ok(new FormSubmitSuccessDto { RecordId = result.RecordId! });
    }
}