namespace JobMatchingPlatform.API.DTOs;

/// <summary>
/// Data Transfer Object for creating/updating applicant profile
/// </summary>
public class ApplicantProfileDto
{
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Bio { get; set; }
    public string Skills { get; set; } = string.Empty; // Comma-separated
    public List<EducationDto> Education { get; set; } = new();
    public List<WorkExperienceDto> WorkExperience { get; set; } = new();
}

/// <summary>
/// Data Transfer Object for education record
/// </summary>
public class EducationDto
{
    public string Institution { get; set; } = string.Empty;
    public string Degree { get; set; } = string.Empty;
    public string FieldOfStudy { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

/// <summary>
/// Data Transfer Object for work experience record
/// </summary>
public class WorkExperienceDto
{
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsCurrent { get; set; }
}

/// <summary>
/// Data Transfer Object for applicant profile response
/// </summary>
public class ApplicantProfileResponseDto
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public string? Bio { get; set; }
    public string Skills { get; set; } = string.Empty;
    public string? ResumeFilePath { get; set; }
    public List<EducationDto> Education { get; set; } = new();
    public List<WorkExperienceDto> WorkExperience { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}




