
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repository;

    public AdminService(IAdminRepository repository)
    {
        _repository = repository;
    }

    public async Task<AdminResponse?> GetByIdAsync(int id)
    {
        var admin = await _repository.GetByIdAsync(id);

        return admin?.ToResponse();
    }

    public async Task<IEnumerable<AdminResponse>> GetAllAsync()
    {
        var admins = await _repository.GetAllAsync();

        return admins.Select(admin => admin.ToResponse());
    }

    public async Task<AdminResponse> CreateAsync(CreateAdminRequest request)
    {
        var admin = request.ToEntity();

        await _repository.AddAsync(admin);

        return admin.ToResponse();
    }

    public async Task<AdminResponse> UpdateAsync(UpdateAdminRequest request)
    {
        var admin = await _repository.GetByIdAsync(request.Id);

        if (admin == null)
            throw new KeyNotFoundException(
                $"Admin with ID {request.Id} was not found.");

        admin.UpdateEntity(request);

        await _repository.UpdateAsync(admin);

        return admin.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
