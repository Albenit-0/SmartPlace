using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IWorkspaceTypeService
{
    Task<ErrorOr<List<WorkspaceTypeResponse>>> GetAllAsync();
    Task<ErrorOr<WorkspaceTypeResponse>> GetByIdAsync(int id);
    Task<ErrorOr<WorkspaceTypeResponse>> CreateAsync(CreateWorkspaceTypeRequest request);
    Task<ErrorOr<WorkspaceTypeResponse>> UpdateAsync(int id, UpdateWorkspaceTypeRequest request);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}