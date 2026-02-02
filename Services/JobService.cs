using Microsoft.EntityFrameworkCore;
using AutoMapper;
using JobMatchingPlatform.API.Data;
using JobMatchingPlatform.API.DTOs;
using JobMatchingPlatform.API.Models;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Service for managing job postings with CRUD operations
/// </summary>
public class JobService : IJobService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public JobService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates a new job posting
    /// </summary>
    public async Task<JobDto> CreateJobAsync(CreateJobDto createJobDto, string userId)
    {
        var job = new Job
        {
            Title = createJobDto.Title,
            Description = createJobDto.Description,
            RequiredSkills = createJobDto.RequiredSkills,
            Location = createJobDto.Location,
            MinSalary = createJobDto.MinSalary,
            MaxSalary = createJobDto.MaxSalary,
            ApplicationDeadline = createJobDto.ApplicationDeadline,
            PostedByUserId = userId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        return await GetJobByIdAsync(job.Id) ?? throw new InvalidOperationException("Failed to retrieve created job");
    }

    /// <summary>
    /// Retrieves a job by its ID
    /// </summary>
    public async Task<JobDto?> GetJobByIdAsync(int id)
    {
        var job = await _context.Jobs
            .Include(j => j.PostedByUser)
            .FirstOrDefaultAsync(j => j.Id == id);

        if (job == null) return null;

        return new JobDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            RequiredSkills = job.RequiredSkills,
            Location = job.Location,
            MinSalary = job.MinSalary,
            MaxSalary = job.MaxSalary,
            ApplicationDeadline = job.ApplicationDeadline,
            IsActive = job.IsActive,
            CreatedAt = job.CreatedAt,
            PostedBy = $"{job.PostedByUser.FirstName} {job.PostedByUser.LastName}",
            ApplicationCount = await _context.Applications.CountAsync(a => a.JobId == id)
        };
    }

    /// <summary>
    /// Retrieves jobs with filtering and pagination
    /// </summary>
    public async Task<JobListDto> GetJobsAsync(JobFilterDto filter)
    {
        var query = _context.Jobs
            .Include(j => j.PostedByUser)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = query.Where(j => j.Title.Contains(filter.SearchTerm) ||
                                   j.Description.Contains(filter.SearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(filter.Location))
        {
            query = query.Where(j => j.Location.Contains(filter.Location));
        }

        if (filter.MinSalary.HasValue)
        {
            query = query.Where(j => j.MaxSalary >= filter.MinSalary || j.MinSalary >= filter.MinSalary);
        }

        if (filter.MaxSalary.HasValue)
        {
            query = query.Where(j => j.MinSalary <= filter.MaxSalary || j.MaxSalary <= filter.MaxSalary);
        }

        if (!string.IsNullOrWhiteSpace(filter.Skills))
        {
            var requiredSkills = filter.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().ToLower())
                .ToList();
            query = query.Where(j => requiredSkills.Any(rs => j.RequiredSkills.ToLower().Contains(rs)));
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(j => j.IsActive == filter.IsActive.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination
        var jobs = await query
            .OrderByDescending(j => j.CreatedAt)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        var jobDtos = new List<JobDto>();
        foreach (var job in jobs)
        {
            jobDtos.Add(new JobDto
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                RequiredSkills = job.RequiredSkills,
                Location = job.Location,
                MinSalary = job.MinSalary,
                MaxSalary = job.MaxSalary,
                ApplicationDeadline = job.ApplicationDeadline,
                IsActive = job.IsActive,
                CreatedAt = job.CreatedAt,
                PostedBy = $"{job.PostedByUser.FirstName} {job.PostedByUser.LastName}",
                ApplicationCount = await _context.Applications.CountAsync(a => a.JobId == job.Id)
            });
        }

        return new JobListDto
        {
            Jobs = jobDtos,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    /// <summary>
    /// Updates an existing job posting
    /// </summary>
    public async Task<JobDto> UpdateJobAsync(int id, UpdateJobDto updateJobDto, string userId)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException("Job not found.");
        }

        // Check if user has permission (owner or admin)
        if (job.PostedByUserId != userId)
        {
            throw new UnauthorizedAccessException("You don't have permission to update this job.");
        }

        // Update properties
        if (!string.IsNullOrWhiteSpace(updateJobDto.Title))
            job.Title = updateJobDto.Title;
        if (!string.IsNullOrWhiteSpace(updateJobDto.Description))
            job.Description = updateJobDto.Description;
        if (!string.IsNullOrWhiteSpace(updateJobDto.RequiredSkills))
            job.RequiredSkills = updateJobDto.RequiredSkills;
        if (!string.IsNullOrWhiteSpace(updateJobDto.Location))
            job.Location = updateJobDto.Location;
        if (updateJobDto.MinSalary.HasValue)
            job.MinSalary = updateJobDto.MinSalary;
        if (updateJobDto.MaxSalary.HasValue)
            job.MaxSalary = updateJobDto.MaxSalary;
        if (updateJobDto.ApplicationDeadline.HasValue)
            job.ApplicationDeadline = updateJobDto.ApplicationDeadline.Value;
        if (updateJobDto.IsActive.HasValue)
            job.IsActive = updateJobDto.IsActive.Value;

        job.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetJobByIdAsync(id) ?? throw new InvalidOperationException("Failed to retrieve updated job");
    }

    /// <summary>
    /// Deletes a job posting
    /// </summary>
    public async Task<bool> DeleteJobAsync(int id, string userId)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
        {
            throw new KeyNotFoundException("Job not found.");
        }

        // Check if user has permission (owner or admin)
        if (job.PostedByUserId != userId)
        {
            throw new UnauthorizedAccessException("You don't have permission to delete this job.");
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Gets all jobs posted by a specific recruiter
    /// </summary>
    public async Task<List<JobDto>> GetJobsByRecruiterAsync(string userId)
    {
        var jobs = await _context.Jobs
            .Include(j => j.PostedByUser)
            .Where(j => j.PostedByUserId == userId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        var jobDtos = new List<JobDto>();
        foreach (var job in jobs)
        {
            jobDtos.Add(new JobDto
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                RequiredSkills = job.RequiredSkills,
                Location = job.Location,
                MinSalary = job.MinSalary,
                MaxSalary = job.MaxSalary,
                ApplicationDeadline = job.ApplicationDeadline,
                IsActive = job.IsActive,
                CreatedAt = job.CreatedAt,
                PostedBy = $"{job.PostedByUser.FirstName} {job.PostedByUser.LastName}",
                ApplicationCount = await _context.Applications.CountAsync(a => a.JobId == job.Id)
            });
        }

        return jobDtos;
    }
}




