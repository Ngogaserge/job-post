using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JobMatchingPlatform.API.DTOs;
using JobMatchingPlatform.API.Services;

namespace JobMatchingPlatform.API.Controllers;

/// <summary>
/// Controller for managing job applications
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    private readonly ILogger<ApplicationsController> _logger;

    public ApplicationsController(IApplicationService applicationService, ILogger<ApplicationsController> logger)
    {
        _applicationService = applicationService;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new job application (Applicant only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Applicant")]
    [ProducesResponseType(typeof(ApplicationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateApplication([FromBody] CreateApplicationDto createApplicationDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var applicantId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var application = await _applicationService.CreateApplicationAsync(createApplicationDto, applicantId);
            return CreatedAtAction(nameof(GetApplication), new { id = application.Id }, application);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating application");
            return StatusCode(500, new { message = "An error occurred while creating the application." });
        }
    }

    /// <summary>
    /// Gets a specific application by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApplicationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetApplication(int id)
    {
        try
        {
            var application = await _applicationService.GetApplicationByIdAsync(id);
            if (application == null)
            {
                return NotFound(new { message = "Application not found." });
            }

            // Check if user has permission to view this application
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            if (application.ApplicantId != userId && !userRoles.Contains("Admin") && !userRoles.Contains("Recruiter"))
            {
                return Forbid();
            }

            return Ok(application);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving application {ApplicationId}", id);
            return StatusCode(500, new { message = "An error occurred while retrieving the application." });
        }
    }

    /// <summary>
    /// Gets all applications for a specific job (Recruiter/Admin only)
    /// </summary>
    [HttpGet("job/{jobId}")]
    [Authorize(Roles = "Recruiter,Admin")]
    [ProducesResponseType(typeof(ApplicationListDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApplicationsByJob(int jobId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var result = await _applicationService.GetApplicationsByJobAsync(jobId, pageNumber, pageSize);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving applications for job {JobId}", jobId);
            return StatusCode(500, new { message = "An error occurred while retrieving applications." });
        }
    }

    /// <summary>
    /// Gets all applications submitted by the current applicant
    /// </summary>
    [HttpGet("my-applications")]
    [Authorize(Roles = "Applicant")]
    [ProducesResponseType(typeof(ApplicationListDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyApplications([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var applicantId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var result = await _applicationService.GetApplicationsByApplicantAsync(applicantId, pageNumber, pageSize);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving applicant applications");
            return StatusCode(500, new { message = "An error occurred while retrieving applications." });
        }
    }

    /// <summary>
    /// Updates the status of an application (Recruiter/Admin only)
    /// </summary>
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Recruiter,Admin")]
    [ProducesResponseType(typeof(ApplicationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateApplicationStatus(int id, [FromBody] UpdateApplicationStatusDto updateDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var application = await _applicationService.UpdateApplicationStatusAsync(id, updateDto, userId);
            return Ok(application);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating application status {ApplicationId}", id);
            return StatusCode(500, new { message = "An error occurred while updating the application status." });
        }
    }
}




