using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class WorkspaceMapping
{
    public static Workspace ToEntity(this CreateWorkspaceRequest request)
    {
        return new Workspace
        {
            Name = request.Name,
            Description = request.Description,
            LocationId = request.LocationId,
            WorkspaceTypeId = request.WorkspaceTypeId
        };
    }

    public static void UpdateEntity(this Workspace workspace, UpdateWorkspaceRequest request)
    {
        workspace.Name = request.Name;
        workspace.Description = request.Description;
        workspace.LocationId = request.LocationId;
        workspace.WorkspaceTypeId = request.WorkspaceTypeId;
    }

    public static WorkspaceResponse ToResponse(this Workspace workspace)
    {
        return new WorkspaceResponse
        {
            Id = workspace.Id,
            Name = workspace.Name,
            Description = workspace.Description,
            LocationId = workspace.LocationId,
            WorkspaceTypeId = workspace.WorkspaceTypeId
        };
    }
}