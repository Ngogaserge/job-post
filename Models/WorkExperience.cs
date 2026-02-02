namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents an applicant's work experience record
/// </summary>
public class WorkExperience
{
    public int Id { get; set; }
    public int ApplicantProfileId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    
    // Navigation property
    public ApplicantProfile ApplicantProfile { get; set; } = null!;
}




