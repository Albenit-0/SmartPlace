using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface ILocationService
{
    Task<ErrorOr<List<LocationResponse>>> GetAllAsync();
    Task<ErrorOr<LocationResponse>> GetByIdAsync(int id);
    Task<ErrorOr<LocationResponse>> CreateAsync(CreateLocationRequest request);
    Task<ErrorOr<LocationResponse>> UpdateAsync(int id, UpdateLocationRequest request);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}