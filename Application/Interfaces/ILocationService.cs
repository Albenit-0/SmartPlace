using Application.DTOs;

namespace Application.Interfaces;

public interface ILocationService
{
    Task<LocationResponse?> GetByIdAsync(int id);
    Task<IEnumerable<LocationResponse>> GetAllAsync();
    Task<LocationResponse> CreateAsync(CreateLocationRequest request);
    Task<LocationResponse?> UpdateAsync(int id, UpdateLocationRequest request);
    Task DeleteAsync(int id);
}