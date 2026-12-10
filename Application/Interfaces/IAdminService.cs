
using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IAdminService
{
    Task<ErrorOr<List<AdminResponse>>> GetAllAsync();

    Task<ErrorOr<AdminResponse>> GetByIdAsync(int id);

    Task<ErrorOr<AdminResponse>> CreateAsync(CreateAdminRequest request);

    Task<ErrorOr<AdminResponse>> UpdateAsync(int id, UpdateAdminRequest request);

    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
