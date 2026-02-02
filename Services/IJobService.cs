using JobMatchingPlatform.API.DTOs;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Interface for job management service
/// </summary>
public interface IJobService
{
    Task<JobDto> CreateJobAsync(CreateJobDto createJobDto, string userId);
    Task<JobDto?> GetJobByIdAsync(int id);
    Task<JobListDto> GetJobsAsync(JobFilterDto filter);
    Task<JobDto> UpdateJobAsync(int id, UpdateJobDto updateJobDto, string userId);
    Task<bool> DeleteJobAsync(int id, string userId);
    Task<List<JobDto>> GetJobsByRecruiterAsync(string userId);
}




