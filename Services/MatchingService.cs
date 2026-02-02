using Microsoft.EntityFrameworkCore;
using JobMatchingPlatform.API.Data;
using JobMatchingPlatform.API.Models;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Service for calculating matching scores between applicants and jobs
/// Uses a simple algorithm based on skills, experience, and education
/// </summary>
public class MatchingService : IMatchingService
{
    private readonly ApplicationDbContext _context;

    public MatchingService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Calculates a matching score (0-100) between a job and an applicant
    /// Algorithm considers: skills match (50%), experience relevance (30%), education match (20%)
    /// </summary>
    public async Task<double> CalculateMatchingScoreAsync(int jobId, string applicantId)
    {
        var job = await _context.Jobs.FindAsync(jobId);
        if (job == null)
        {
            throw new KeyNotFoundException("Job not found.");
        }

        var profile = await _context.ApplicantProfiles
            .Include(ap => ap.Education)
            .Include(ap => ap.WorkExperience)
            .FirstOrDefaultAsync(ap => ap.UserId == applicantId);

        if (profile == null)
        {
            return 0; // No profile means no match
        }

        double score = 0;

        // 1. Skills Match (50% weight)
        var jobSkills = job.RequiredSkills.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToLower())
            .ToList();
        var applicantSkills = profile.Skills.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim().ToLower())
            .ToList();

        if (jobSkills.Count > 0)
        {
            var matchedSkills = jobSkills.Count(js => applicantSkills.Contains(js));
            var skillsScore = (double)matchedSkills / jobSkills.Count * 100;
            score += skillsScore * 0.5; // 50% weight
        }

        // 2. Experience Relevance (30% weight)
        // Check if applicant has relevant work experience
        var hasExperience = profile.WorkExperience.Any();
        if (hasExperience)
        {
            // Simple check: if applicant has any experience, give points
            // More sophisticated: check if experience matches job requirements
            var totalExperienceYears = profile.WorkExperience
                .Sum(we => CalculateYears(we.StartDate, we.EndDate ?? DateTime.UtcNow));

            // Normalize experience (assume 10+ years is max)
            var experienceScore = Math.Min(totalExperienceYears / 10.0 * 100, 100);
            score += experienceScore * 0.3; // 30% weight
        }

        // 3. Education Match (20% weight)
        // Check if applicant has relevant education
        var hasEducation = profile.Education.Any();
        if (hasEducation)
        {
            // Simple check: if applicant has education, give points
            // More sophisticated: check if degree/field matches job requirements
            var educationScore = 70; // Base score for having education
            if (profile.Education.Any(e => e.Degree.Contains("Bachelor", StringComparison.OrdinalIgnoreCase) ||
                                          e.Degree.Contains("Master", StringComparison.OrdinalIgnoreCase) ||
                                          e.Degree.Contains("PhD", StringComparison.OrdinalIgnoreCase)))
            {
                educationScore = 100; // Higher score for advanced degrees
            }
            score += educationScore * 0.2; // 20% weight
        }

        return Math.Round(Math.Min(score, 100), 2); // Cap at 100 and round to 2 decimal places
    }

    /// <summary>
    /// Gets matching scores for all applicants who applied to a specific job
    /// </summary>
    public async Task<Dictionary<string, double>> GetMatchingScoresForJobAsync(int jobId)
    {
        var applications = await _context.Applications
            .Where(a => a.JobId == jobId)
            .Select(a => a.ApplicantId)
            .Distinct()
            .ToListAsync();

        var scores = new Dictionary<string, double>();
        foreach (var applicantId in applications)
        {
            var score = await CalculateMatchingScoreAsync(jobId, applicantId);
            scores[applicantId] = score;
        }

        return scores;
    }

    /// <summary>
    /// Gets matching scores for all jobs that an applicant has applied to
    /// </summary>
    public async Task<Dictionary<int, double>> GetMatchingScoresForApplicantAsync(string applicantId)
    {
        var applications = await _context.Applications
            .Where(a => a.ApplicantId == applicantId)
            .Select(a => a.JobId)
            .Distinct()
            .ToListAsync();

        var scores = new Dictionary<int, double>();
        foreach (var jobId in applications)
        {
            var score = await CalculateMatchingScoreAsync(jobId, applicantId);
            scores[jobId] = score;
        }

        return scores;
    }

    /// <summary>
    /// Calculates the number of years between two dates
    /// </summary>
    private double CalculateYears(DateTime startDate, DateTime endDate)
    {
        var years = (endDate - startDate).TotalDays / 365.25;
        return Math.Max(0, years);
    }
}




