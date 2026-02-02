using JobMatchingPlatform.API.DTOs;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Interface for job application service
/// </summary>
public interface IApplicationService
{
    Task<ApplicationDto> CreateApplicationAsync(CreateApplicationDto createApplicationDto, string applicantId);
    Task<ApplicationDto?> GetApplicationByIdAsync(int id);
    Task<ApplicationListDto> GetApplicationsByJobAsync(int jobId, int pageNumber = 1, int pageSize = 10);
    Task<ApplicationListDto> GetApplicationsByApplicantAsync(string applicantId, int pageNumber = 1, int pageSize = 10);
    Task<ApplicationDto> UpdateApplicationStatusAsync(int id, UpdateApplicationStatusDto updateDto, string userId);
}




