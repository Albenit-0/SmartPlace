using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repository;

    public AdminService(IAdminRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<AdminResponse>> GetByIdAsync(int id)
    {
        var admin = await _repository.GetByIdAsync(id);

        if (admin is null)
            return Error.NotFound(
                "Admin.NotFound",
                $"Admin with ID {id} was not found.");

        return admin.ToResponse();
    }

    public async Task<ErrorOr<List<AdminResponse>>> GetAllAsync()
    {
        var admins = await _repository.GetAllAsync();

        return admins
            .Select(admin => admin.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<AdminResponse>> CreateAsync(CreateAdminRequest request)
    {
        var admin = request.ToEntity();

        await _repository.AddAsync(admin);

        return admin.ToResponse();
    }

    public async Task<ErrorOr<AdminResponse>> UpdateAsync(
        int id,
        UpdateAdminRequest request)
    {
        var admin = await _repository.GetByIdAsync(id);

        if (admin is null)
            return Error.NotFound(
                "Admin.NotFound",
                $"Admin with ID {id} was not found.");

        admin.UpdateEntity(request);

        await _repository.UpdateAsync(admin);

        return admin.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var admin = await _repository.GetByIdAsync(id);

        if (admin is null)
            return Error.NotFound(
                "Admin.NotFound",
                $"Admin with ID {id} was not found.");

        await _repository.DeleteAsync(id);

        return Result.Deleted;
    }
}
