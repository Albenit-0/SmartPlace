using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class WorkspaceTypeMapping
{
    public static WorkspaceType ToEntity(this CreateWorkspaceTypeRequest request)
    {
        return new WorkspaceType
        {
            Name = request.Name,
            Description = request.Description,
            PricePerHour = request.PricePerHour
        };
    }

    public static void UpdateEntity(this WorkspaceType workspaceType, UpdateWorkspaceTypeRequest request)
    {
        workspaceType.Name = request.Name;
        workspaceType.Description = request.Description;
        workspaceType.PricePerHour = request.PricePerHour;
    }

    public static WorkspaceTypeResponse ToResponse(this WorkspaceType workspaceType)
    {
        return new WorkspaceTypeResponse
        {
            Id = workspaceType.Id,
            Name = workspaceType.Name,
            Description = workspaceType.Description,
            PricePerHour = workspaceType.PricePerHour
        };
    }
}