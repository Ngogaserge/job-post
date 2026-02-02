namespace JobMatchingPlatform.API.DTOs;

/// <summary>
/// Data Transfer Object for creating a job application
/// </summary>
public class CreateApplicationDto
{
    public int JobId { get; set; }
    public string? CoverLetter { get; set; }
}

/// <summary>
/// Data Transfer Object for updating application status
/// </summary>
public class UpdateApplicationStatusDto
{
    public ApplicationStatus Status { get; set; }
}

/// <summary>
/// Data Transfer Object for application response
/// </summary>
public class ApplicationDto
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string ApplicantId { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public double? MatchingScore { get; set; }
    public string? CoverLetter { get; set; }
    public DateTime AppliedAt { get; set; }
    public DateTime? StatusUpdatedAt { get; set; }
}

/// <summary>
/// Enumeration of possible application statuses (matching the model)
/// </summary>
public enum ApplicationStatus
{
    Pending = 0,
    UnderReview = 1,
    Shortlisted = 2,
    Rejected = 3,
    Accepted = 4
}

/// <summary>
/// Data Transfer Object for application list with pagination
/// </summary>
public class ApplicationListDto
{
    public List<ApplicationDto> Applications { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}




