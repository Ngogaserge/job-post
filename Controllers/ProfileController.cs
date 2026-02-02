using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using JobMatchingPlatform.API.DTOs;
using JobMatchingPlatform.API.Services;

namespace JobMatchingPlatform.API.Controllers;

/// <summary>
/// Controller for managing applicant profiles
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Applicant")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IProfileService profileService, ILogger<ProfileController> logger)
    {
        _profileService = profileService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current user's profile
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApplicantProfileResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var profile = await _profileService.GetProfileAsync(userId);
            return Ok(profile);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving profile");
            return StatusCode(500, new { message = "An error occurred while retrieving the profile." });
        }
    }

    /// <summary>
    /// Creates or updates the current user's profile
    /// </summary>
    [HttpPost]
    [HttpPut]
    [ProducesResponseType(typeof(ApplicantProfileResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrUpdateProfile([FromBody] ApplicantProfileDto profileDto)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var profile = await _profileService.CreateOrUpdateProfileAsync(userId, profileDto);
            return Ok(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating/updating profile");
            return StatusCode(500, new { message = "An error occurred while saving the profile." });
        }
    }

    /// <summary>
    /// Uploads a resume file (PDF) for the current user
    /// </summary>
    [HttpPost("resume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadResume(IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            await _profileService.UploadResumeAsync(userId, file);
            return Ok(new { message = "Resume uploaded successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading resume");
            return StatusCode(500, new { message = "An error occurred while uploading the resume." });
        }
    }

    /// <summary>
    /// Downloads the current user's resume
    /// </summary>
    [HttpGet("resume")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadResume()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException("User not authenticated");
            var resumeData = await _profileService.DownloadResumeAsync(userId);
            
            if (resumeData == null)
            {
                return NotFound(new { message = "Resume not found." });
            }

            return File(resumeData, "application/pdf", "resume.pdf");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error downloading resume");
            return StatusCode(500, new { message = "An error occurred while downloading the resume." });
        }
    }
}




