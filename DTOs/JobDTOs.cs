namespace JobMatchingPlatform.API.DTOs;

/// <summary>
/// Data Transfer Object for creating a job posting
/// </summary>
public class CreateJobDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequiredSkills { get; set; } = string.Empty; // Comma-separated
    public string Location { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime ApplicationDeadline { get; set; }
}

/// <summary>
/// Data Transfer Object for updating a job posting
/// </summary>
public class UpdateJobDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? RequiredSkills { get; set; }
    public string? Location { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime? ApplicationDeadline { get; set; }
    public bool? IsActive { get; set; }
}

/// <summary>
/// Data Transfer Object for job response
/// </summary>
public class JobDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequiredSkills { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime ApplicationDeadline { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string PostedBy { get; set; } = string.Empty;
    public int ApplicationCount { get; set; }
}

/// <summary>
/// Data Transfer Object for job listing with pagination
/// </summary>
public class JobListDto
{
    public List<JobDto> Jobs { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

/// <summary>
/// Data Transfer Object for job filtering
/// </summary>
public class JobFilterDto
{
    public string? SearchTerm { get; set; }
    public string? Location { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string? Skills { get; set; } // Comma-separated
    public bool? IsActive { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}




