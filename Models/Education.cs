namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents an applicant's education record
/// </summary>
public class Education
{
    public int Id { get; set; }
    public int ApplicantProfileId { get; set; }
    public string Institution { get; set; } = string.Empty;
    public string Degree { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    
    // Navigation property
    public ApplicantProfile ApplicantProfile { get; set; } = null!;
}




