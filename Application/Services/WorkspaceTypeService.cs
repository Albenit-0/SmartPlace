using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class WorkspaceTypeService : IWorkspaceTypeService
{
    private readonly IWorkspaceTypeRepository _repository;

    public WorkspaceTypeService(IWorkspaceTypeRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<WorkspaceTypeResponse>>> GetAllAsync()
    {
        var workspaceTypes = await _repository.GetAllAsync();
        return workspaceTypes.Select(wt => wt.ToResponse()).ToList();
    }

    public async Task<ErrorOr<WorkspaceTypeResponse>> GetByIdAsync(int id)
    {
        var workspaceType = await _repository.GetByIdAsync(id);
        if (workspaceType is null)
        {
            return Error.NotFound("WorkspaceType.NotFound", $"WorkspaceType with ID {id} was not found.");
        }

        return workspaceType.ToResponse();
    }

    public async Task<ErrorOr<WorkspaceTypeResponse>> CreateAsync(CreateWorkspaceTypeRequest request)
    {
        var workspaceType = request.ToEntity();
        await _repository.AddAsync(workspaceType);
        return workspaceType.ToResponse();
    }

    public async Task<ErrorOr<WorkspaceTypeResponse>> UpdateAsync(int id, UpdateWorkspaceTypeRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("WorkspaceType.NotFound", $"WorkspaceType with ID {id} was not found.");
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
            return Error.NotFound("WorkspaceType.NotFound", $"WorkspaceType with ID {id} was not found.");
        }

        await _repository.DeleteAsync(id);
        return Result.Deleted;
    }
}