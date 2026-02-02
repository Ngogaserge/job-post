using Microsoft.AspNetCore.Identity;

namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents a user in the system with role-based access control
/// </summary>
public class User : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ApplicantProfile? ApplicantProfile { get; set; }
    public ICollection<Job> PostedJobs { get; set; } = new List<Job>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}




