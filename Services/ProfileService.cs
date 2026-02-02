using Microsoft.EntityFrameworkCore;
using JobMatchingPlatform.API.Data;
using JobMatchingPlatform.API.DTOs;
using JobMatchingPlatform.API.Models;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Service for managing applicant profiles including personal info, education, and work experience
/// </summary>
public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private const string ResumeFolder = "resumes";

    public ProfileService(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    /// <summary>
    /// Retrieves an applicant's profile
    /// </summary>
    public async Task<ApplicantProfileResponseDto> GetProfileAsync(string userId)
    {
        var profile = await _context.ApplicantProfiles
            .Include(ap => ap.User)
            .Include(ap => ap.Education)
            .Include(ap => ap.WorkExperience)
            .FirstOrDefaultAsync(ap => ap.UserId == userId);

        if (profile == null)
        {
            throw new KeyNotFoundException("Profile not found. Please create your profile first.");
        }

        return MapToResponseDto(profile);
    }

    /// <summary>
    /// Creates or updates an applicant's profile
    /// </summary>
    public async Task<ApplicantProfileResponseDto> CreateOrUpdateProfileAsync(string userId, ApplicantProfileDto profileDto)
    {
        var existingProfile = await _context.ApplicantProfiles
            .Include(ap => ap.Education)
            .Include(ap => ap.WorkExperience)
            .FirstOrDefaultAsync(ap => ap.UserId == userId);

        if (existingProfile == null)
        {
            // Create new profile
            existingProfile = new ApplicantProfile
            {
                UserId = userId,
                PhoneNumber = profileDto.PhoneNumber,
                Address = profileDto.Address,
                Bio = profileDto.Bio,
                Skills = profileDto.Skills,
                CreatedAt = DateTime.UtcNow
            };

            _context.ApplicantProfiles.Add(existingProfile);
        }
        else
        {
            // Update existing profile
            existingProfile.PhoneNumber = profileDto.PhoneNumber ?? existingProfile.PhoneNumber;
            existingProfile.Address = profileDto.Address ?? existingProfile.Address;
            existingProfile.Bio = profileDto.Bio ?? existingProfile.Bio;
            existingProfile.Skills = profileDto.Skills;
            existingProfile.UpdatedAt = DateTime.UtcNow;

            // Remove existing education and work experience
            _context.Education.RemoveRange(existingProfile.Education);
            _context.WorkExperience.RemoveRange(existingProfile.WorkExperience);
        }

        // Add education records
        foreach (var eduDto in profileDto.Education)
        {
            existingProfile.Education.Add(new Education
            {
                Institution = eduDto.Institution,
                Degree = eduDto.Degree,
                FieldOfStudy = eduDto.FieldOfStudy,
                StartDate = eduDto.StartDate,
                EndDate = eduDto.EndDate,
                IsCurrent = eduDto.IsCurrent
            });
        }

        // Add work experience records
        foreach (var expDto in profileDto.WorkExperience)
        {
            existingProfile.WorkExperience.Add(new WorkExperience
            {
                Company = expDto.Company,
                Position = expDto.Position,
                Description = expDto.Description,
                StartDate = expDto.StartDate,
                EndDate = expDto.EndDate,
                IsCurrent = expDto.IsCurrent
            });
        }

        await _context.SaveChangesAsync();

        // Reload with includes
        var updatedProfile = await _context.ApplicantProfiles
            .Include(ap => ap.User)
            .Include(ap => ap.Education)
            .Include(ap => ap.WorkExperience)
            .FirstAsync(ap => ap.Id == existingProfile.Id);

        return MapToResponseDto(updatedProfile);
    }

    /// <summary>
    /// Uploads a resume file (PDF) for an applicant
    /// </summary>
    public async Task<bool> UploadResumeAsync(string userId, IFormFile file)
    {
        // Validate file type
        if (file.ContentType != "application/pdf")
        {
            throw new InvalidOperationException("Only PDF files are allowed.");
        }

        // Validate file size (max 5MB)
        if (file.Length > 5 * 1024 * 1024)
        {
            throw new InvalidOperationException("File size cannot exceed 5MB.");
        }

        var profile = await _context.ApplicantProfiles.FirstOrDefaultAsync(ap => ap.UserId == userId);
        if (profile == null)
        {
            throw new KeyNotFoundException("Profile not found. Please create your profile first.");
        }

        // Create resumes directory if it doesn't exist
        var resumesPath = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, ResumeFolder);
        if (!Directory.Exists(resumesPath))
        {
            Directory.CreateDirectory(resumesPath);
        }

        // Generate unique filename
        var fileName = $"{userId}_{Guid.NewGuid()}.pdf";
        var filePath = Path.Combine(resumesPath, fileName);

        // Delete old resume if exists
        if (!string.IsNullOrEmpty(profile.ResumeFilePath))
        {
            var oldFilePath = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, profile.ResumeFilePath);
            if (File.Exists(oldFilePath))
            {
                File.Delete(oldFilePath);
            }
        }

        // Save new file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update profile with new resume path
        profile.ResumeFilePath = Path.Combine(ResumeFolder, fileName).Replace('\\', '/');
        profile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Downloads an applicant's resume file
    /// </summary>
    public async Task<byte[]?> DownloadResumeAsync(string userId)
    {
        var profile = await _context.ApplicantProfiles.FirstOrDefaultAsync(ap => ap.UserId == userId);
        if (profile == null || string.IsNullOrEmpty(profile.ResumeFilePath))
        {
            return null;
        }

        var filePath = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, profile.ResumeFilePath);
        if (!File.Exists(filePath))
        {
            return null;
        }

        return await File.ReadAllBytesAsync(filePath);
    }

    /// <summary>
    /// Maps ApplicantProfile entity to response DTO
    /// </summary>
    private ApplicantProfileResponseDto MapToResponseDto(ApplicantProfile profile)
    {
        return new ApplicantProfileResponseDto
        {
            Id = profile.Id,
            UserId = profile.UserId,
            Email = profile.User.Email!,
            FirstName = profile.User.FirstName,
            LastName = profile.User.LastName,
            PhoneNumber = profile.PhoneNumber,
            Address = profile.Address,
            Bio = profile.Bio,
            Skills = profile.Skills,
            ResumeFilePath = profile.ResumeFilePath,
            Education = profile.Education.Select(e => new EducationDto
            {
                Institution = e.Institution,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent
            }).ToList(),
            WorkExperience = profile.WorkExperience.Select(we => new WorkExperienceDto
            {
                Company = we.Company,
                Position = we.Position,
                Description = we.Description,
                StartDate = we.StartDate,
                EndDate = we.EndDate,
                IsCurrent = we.IsCurrent
            }).ToList(),
            CreatedAt = profile.CreatedAt
        };
    }
}




