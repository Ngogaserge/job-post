namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents a job application submitted by an applicant
/// </summary>
public class Application
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string ApplicantId { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public double? MatchingScore { get; set; } // Score from matching algorithm
    public string? CoverLetter { get; set; }
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StatusUpdatedAt { get; set; }
    
    // Navigation properties
    public Job Job { get; set; } = null!;
    public User Applicant { get; set; } = null!;
}

/// <summary>
/// Enumeration of possible application statuses
/// </summary>
public enum ApplicationStatus
{
    Pending = 0,
    UnderReview = 1,
    Shortlisted = 2,
    Rejected = 3,
    Accepted = 4
}




