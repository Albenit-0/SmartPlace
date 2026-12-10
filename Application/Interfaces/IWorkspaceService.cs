using Application.DTOs;

namespace Application.Interfaces;

public interface IWorkspaceService
{
    Task<WorkspaceResponse?> GetByIdAsync(int id);
    Task<IEnumerable<WorkspaceResponse>> GetAllAsync();
    Task<WorkspaceResponse> CreateAsync(CreateWorkspaceRequest request);
    Task<WorkspaceResponse?> UpdateAsync(int id, UpdateWorkspaceRequest request);
    Task DeleteAsync(int id);
}