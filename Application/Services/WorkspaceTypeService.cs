using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class WorkspaceTypeService : IWorkspaceTypeService
{
    private readonly IWorkspaceTypeRepository _repository;

    public WorkspaceTypeService(IWorkspaceTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<WorkspaceTypeResponse?> GetByIdAsync(int id)
    {
        var workspaceType = await _repository.GetByIdAsync(id);
        return workspaceType?.ToResponse();
    }

    public async Task<IEnumerable<WorkspaceTypeResponse>> GetAllAsync()
    {
        var workspaceTypes = await _repository.GetAllAsync();
        return workspaceTypes.Select(wt => wt.ToResponse());
    }

    public async Task<WorkspaceTypeResponse> CreateAsync(CreateWorkspaceTypeRequest request)
    {
        var workspaceType = request.ToEntity();
        await _repository.AddAsync(workspaceType);
        return workspaceType.ToResponse();
    }

    public async Task<WorkspaceTypeResponse?> UpdateAsync(int id, UpdateWorkspaceTypeRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return null;
        }

        existing.UpdateEntity(request);
        await _repository.UpdateAsync(existing);
        return existing.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}