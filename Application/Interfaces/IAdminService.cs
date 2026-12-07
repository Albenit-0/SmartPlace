
using Application.DTOs;

namespace Application.Interfaces;

public interface IAdminService
{
    Task<AdminResponse?> GetByIdAsync(int id);
    Task<IEnumerable<AdminResponse>> GetAllAsync();
    Task<AdminResponse> CreateAsync(CreateAdminRequest request);
    Task<AdminResponse> UpdateAsync(UpdateAdminRequest request);
    Task DeleteAsync(int id);
}
