using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class FacilityMapping
{
    public static Facility ToEntity(this CreateFacilityRequest request)
    {
        return new Facility
        {
            Name = request.Name,
            WorkspaceId = request.WorkspaceId
        };
    }

    public static void UpdateEntity(this Facility facility, UpdateFacilityRequest request)
    {
        facility.Name = request.Name;
        facility.WorkspaceId = request.WorkspaceId;
    }

    public static FacilityResponse ToResponse(this Facility facility)
    {
        return new FacilityResponse
        {
            Id = facility.Id,
            Name = facility.Name,
            WorkspaceId = facility.WorkspaceId
        };
    }
}