using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IWorkspaceService
{
    Task<ErrorOr<List<WorkspaceResponse>>> GetAllAsync();
    Task<ErrorOr<WorkspaceResponse>> GetByIdAsync(int id);
    Task<ErrorOr<WorkspaceResponse>> CreateAsync(CreateWorkspaceRequest request);
    Task<ErrorOr<WorkspaceResponse>> UpdateAsync(int id, UpdateWorkspaceRequest request);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}