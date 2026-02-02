using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using JobMatchingPlatform.API.Data;
using JobMatchingPlatform.API.DTOs;
using JobMatchingPlatform.API.Models;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Service for managing job applications
/// </summary>
public class ApplicationService : IApplicationService
{
    private readonly ApplicationDbContext _context;
    private readonly IMatchingService _matchingService;
    private readonly INotificationService _notificationService;

    public ApplicationService(
        ApplicationDbContext context,
        IMatchingService matchingService,
        INotificationService notificationService)
    {
        _context = context;
        _matchingService = matchingService;
        _notificationService = notificationService;
    }

    /// <summary>
    /// Creates a new job application and calculates matching score
    /// </summary>
    public async Task<ApplicationDto> CreateApplicationAsync(CreateApplicationDto createApplicationDto, string applicantId)
    {
        // Check if job exists
        var job = await _context.Jobs.FindAsync(createApplicationDto.JobId);
        if (job == null)
        {
            throw new KeyNotFoundException("Job not found.");
        }

        // Check if job is still active and deadline hasn't passed
        if (!job.IsActive || job.ApplicationDeadline < DateTime.UtcNow)
        {
            throw new InvalidOperationException("This job is no longer accepting applications.");
        }

        // Check if applicant already applied
        var existingApplication = await _context.Applications
            .FirstOrDefaultAsync(a => a.JobId == createApplicationDto.JobId && a.ApplicantId == applicantId);
        if (existingApplication != null)
        {
            throw new InvalidOperationException("You have already applied to this job.");
        }

        // Check if applicant has a profile
        var hasProfile = await _context.ApplicantProfiles.AnyAsync(ap => ap.UserId == applicantId);
        if (!hasProfile)
        {
            throw new InvalidOperationException("Please create your profile before applying to jobs.");
        }

        // Calculate matching score
        var matchingScore = await _matchingService.CalculateMatchingScoreAsync(createApplicationDto.JobId, applicantId);

        // Create application
        var application = new Application
        {
            JobId = createApplicationDto.JobId,
            ApplicantId = applicantId,
            CoverLetter = createApplicationDto.CoverLetter,
            Status = ApplicationStatus.Pending,
            MatchingScore = matchingScore,
            AppliedAt = DateTime.UtcNow
        };

        _context.Applications.Add(application);
        await _context.SaveChangesAsync();

        // Send notification (fire and forget)
        _ = Task.Run(async () =>
        {
            try
            {
                var applicant = await _context.Users.FindAsync(applicantId);
                if (applicant != null)
                {
                    await _notificationService.SendApplicationReceivedEmailAsync(
                        applicant.Email!,
                        applicant.FirstName,
                        job.Title);
                }
            }
            catch
            {
                // Log error but don't fail the application creation
            }
        });

        return await GetApplicationByIdAsync(application.Id) ?? throw new InvalidOperationException("Failed to retrieve created application");
    }

    /// <summary>
    /// Retrieves an application by its ID
    /// </summary>
    public async Task<ApplicationDto?> GetApplicationByIdAsync(int id)
    {
        var application = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Applicant)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (application == null) return null;

        return new ApplicationDto
        {
            Id = application.Id,
            JobId = application.JobId,
            JobTitle = application.Job.Title,
            ApplicantId = application.ApplicantId,
            ApplicantName = $"{application.Applicant.FirstName} {application.Applicant.LastName}",
            ApplicantEmail = application.Applicant.Email!,
            Status = (DTOs.ApplicationStatus)application.Status,
            MatchingScore = application.MatchingScore,
            CoverLetter = application.CoverLetter,
            AppliedAt = application.AppliedAt,
            StatusUpdatedAt = application.StatusUpdatedAt
        };
    }

    /// <summary>
    /// Retrieves all applications for a specific job (for recruiters/admins)
    /// </summary>
    public async Task<ApplicationListDto> GetApplicationsByJobAsync(int jobId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Applicant)
            .Where(a => a.JobId == jobId);

        var totalCount = await query.CountAsync();

        var applications = await query
            .OrderByDescending(a => a.MatchingScore)
            .ThenByDescending(a => a.AppliedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            JobId = a.JobId,
            JobTitle = a.Job.Title,
            ApplicantId = a.ApplicantId,
            ApplicantName = $"{a.Applicant.FirstName} {a.Applicant.LastName}",
            ApplicantEmail = a.Applicant.Email!,
            Status = (DTOs.ApplicationStatus)a.Status,
            MatchingScore = a.MatchingScore,
            CoverLetter = a.CoverLetter,
            AppliedAt = a.AppliedAt,
            StatusUpdatedAt = a.StatusUpdatedAt
        }).ToList();

        return new ApplicationListDto
        {
            Applications = applicationDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    /// <summary>
    /// Retrieves all applications submitted by a specific applicant
    /// </summary>
    public async Task<ApplicationListDto> GetApplicationsByApplicantAsync(string applicantId, int pageNumber = 1, int pageSize = 10)
    {
        var query = _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Applicant)
            .Where(a => a.ApplicantId == applicantId);

        var totalCount = await query.CountAsync();

        var applications = await query
            .OrderByDescending(a => a.AppliedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var applicationDtos = applications.Select(a => new ApplicationDto
        {
            Id = a.Id,
            JobId = a.JobId,
            JobTitle = a.Job.Title,
            ApplicantId = a.ApplicantId,
            ApplicantName = $"{a.Applicant.FirstName} {a.Applicant.LastName}",
            ApplicantEmail = a.Applicant.Email!,
            Status = (DTOs.ApplicationStatus)a.Status,
            MatchingScore = a.MatchingScore,
            CoverLetter = a.CoverLetter,
            AppliedAt = a.AppliedAt,
            StatusUpdatedAt = a.StatusUpdatedAt
        }).ToList();

        return new ApplicationListDto
        {
            Applications = applicationDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    /// <summary>
    /// Updates the status of an application (for recruiters/admins)
    /// </summary>
    public async Task<ApplicationDto> UpdateApplicationStatusAsync(int id, UpdateApplicationStatusDto updateDto, string userId)
    {
        var application = await _context.Applications
            .Include(a => a.Job)
            .Include(a => a.Applicant)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (application == null)
        {
            throw new KeyNotFoundException("Application not found.");
        }

        // Check if user has permission (job poster, admin, or recruiter)
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        var userRoles = await _context.Set<IdentityUserRole<string>>()
            .Where(ur => ur.UserId == userId)
            .Join(_context.Set<IdentityRole>(), ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
            .ToListAsync();

        var hasPermission = userRoles.Contains("Admin") ||
                           userRoles.Contains("Recruiter") ||
                           application.Job.PostedByUserId == userId;

        if (!hasPermission)
        {
            throw new UnauthorizedAccessException("You don't have permission to update this application.");
        }

        var oldStatus = application.Status;
        application.Status = (ApplicationStatus)updateDto.Status;
        application.StatusUpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Send notification if status changed (fire and forget)
        if (oldStatus != application.Status)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    await _notificationService.SendApplicationStatusUpdateEmailAsync(
                        application.Applicant.Email!,
                        application.Applicant.FirstName,
                        application.Job.Title,
                        updateDto.Status.ToString());
                }
                catch
                {
                    // Log error but don't fail the status update
                }
            });
        }

        return await GetApplicationByIdAsync(id) ?? throw new InvalidOperationException("Failed to retrieve updated application");
    }
}

