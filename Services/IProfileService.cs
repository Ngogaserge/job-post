using JobMatchingPlatform.API.DTOs;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Interface for applicant profile service
/// </summary>
public interface IProfileService
{
    Task<ApplicantProfileResponseDto> GetProfileAsync(string userId);
    Task<ApplicantProfileResponseDto> CreateOrUpdateProfileAsync(string userId, ApplicantProfileDto profileDto);
    Task<bool> UploadResumeAsync(string userId, IFormFile file);
    Task<byte[]?> DownloadResumeAsync(string userId);
}




