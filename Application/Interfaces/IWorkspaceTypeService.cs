using Application.DTOs;

namespace Application.Interfaces;

public interface IWorkspaceTypeService
{
    Task<WorkspaceTypeResponse?> GetByIdAsync(int id);
    Task<IEnumerable<WorkspaceTypeResponse>> GetAllAsync();
    Task<WorkspaceTypeResponse> CreateAsync(CreateWorkspaceTypeRequest request);
    Task<WorkspaceTypeResponse?> UpdateAsync(int id, UpdateWorkspaceTypeRequest request);
    Task DeleteAsync(int id);
}