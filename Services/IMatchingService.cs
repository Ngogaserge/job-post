namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Interface for job-applicant matching service
/// </summary>
public interface IMatchingService
{
    Task<double> CalculateMatchingScoreAsync(int jobId, string applicantId);
    Task<Dictionary<string, double>> GetMatchingScoresForJobAsync(int jobId);
    Task<Dictionary<int, double>> GetMatchingScoresForApplicantAsync(string applicantId);
}




