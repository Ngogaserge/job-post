namespace JobMatchingPlatform.API.Models;

/// <summary>
/// Represents a job posting in the system
/// </summary>
public class Job
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequiredSkills { get; set; } = string.Empty; // Comma-separated skills
    public string Location { get; set; } = string.Empty;
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime ApplicationDeadline { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Foreign keys
    public string PostedByUserId { get; set; } = string.Empty;
    
    // Navigation properties
    public User PostedByUser { get; set; } = null!;
    public ICollection<Application> Applications { get; set; } = new List<Application>();
}




