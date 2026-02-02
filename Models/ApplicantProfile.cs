namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents an applicant's profile with personal information, skills, education, and experience
/// </summary>
public class ApplicantProfile
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Bio { get; set; }
    public string Skills { get; set; } = string.Empty; // Comma-separated skills
    public string? ResumeFilePath { get; set; } // Path to uploaded resume PDF
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Education> Education { get; set; } = new List<Education>();
    public ICollection<WorkExperience> WorkExperience { get; set; } = new List<WorkExperience>();
}




