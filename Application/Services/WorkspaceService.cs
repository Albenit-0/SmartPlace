using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class WorkspaceService : IWorkspaceService
{
    private readonly IWorkspaceRepository _repository;

    public WorkspaceService(IWorkspaceRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<WorkspaceResponse>>> GetAllAsync()
    {
        var workspaces = await _repository.GetAllAsync();
        return workspaces.Select(w => w.ToResponse()).ToList();
    }

    public async Task<ErrorOr<WorkspaceResponse>> GetByIdAsync(int id)
    {
        var workspace = await _repository.GetByIdAsync(id);
        if (workspace is null)
        {
            return Error.NotFound("Workspace.NotFound", $"Workspace with ID {id} was not found.");
        }

        return workspace.ToResponse();
    }

    public async Task<ErrorOr<WorkspaceResponse>> CreateAsync(CreateWorkspaceRequest request)
    {
        var workspace = request.ToEntity();
        await _repository.AddAsync(workspace);
        return workspace.ToResponse();
    }

    public async Task<ErrorOr<WorkspaceResponse>> UpdateAsync(int id, UpdateWorkspaceRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Workspace.NotFound", $"Workspace with ID {id} was not found.");
        }

        existing.UpdateEntity(request);
        await _repository.UpdateAsync(existing);
        return existing.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Workspace.NotFound", $"Workspace with ID {id} was not found.");
        }

        await _repository.DeleteAsync(id);
        return Result.Deleted;
    }
}