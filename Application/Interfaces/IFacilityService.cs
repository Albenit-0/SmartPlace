using Application.DTOs;
using ErrorOr;

namespace Application.Services;

public interface IFacilityService
{
    Task<ErrorOr<List<FacilityResponse>>> GetAllAsync();
    Task<ErrorOr<FacilityResponse>> GetByIdAsync(int id);
    Task<ErrorOr<FacilityResponse>> CreateAsync(CreateFacilityRequest request);
    Task<ErrorOr<FacilityResponse>> UpdateAsync(int id, UpdateFacilityRequest request);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}