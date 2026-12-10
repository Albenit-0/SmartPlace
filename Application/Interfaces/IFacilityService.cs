using Application.DTOs;

namespace Application.Services;

public interface IFacilityService
{
    Task<FacilityResponse?> GetByIdAsync(int id);
    Task<IEnumerable<FacilityResponse>> GetAllAsync();
    Task<FacilityResponse> CreateAsync(CreateFacilityRequest request);
    Task<FacilityResponse?> UpdateAsync(int id, UpdateFacilityRequest request);
    Task DeleteAsync(int id);
}
