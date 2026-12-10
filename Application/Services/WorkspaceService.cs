using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class WorkspaceService : IWorkspaceService
{
    private readonly IWorkspaceRepository _repository;

    public WorkspaceService(IWorkspaceRepository repository)
    {
        _repository = repository;
    }

    public async Task<WorkspaceResponse?> GetByIdAsync(int id)
    {
        var workspace = await _repository.GetByIdAsync(id);
        return workspace?.ToResponse();
    }

    public async Task<IEnumerable<WorkspaceResponse>> GetAllAsync()
    {
        var workspaces = await _repository.GetAllAsync();
        return workspaces.Select(w => w.ToResponse());
    }

    public async Task<WorkspaceResponse> CreateAsync(CreateWorkspaceRequest request)
    {
        var workspace = request.ToEntity();
        await _repository.AddAsync(workspace);
        return workspace.ToResponse();
    }

    public async Task<WorkspaceResponse?> UpdateAsync(int id, UpdateWorkspaceRequest request)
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