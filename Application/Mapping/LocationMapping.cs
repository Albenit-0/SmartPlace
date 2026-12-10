using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class LocationMapping
{
    public static Location ToEntity(this CreateLocationRequest request)
    {
        return new Location
        {
            Address = request.Address,
            City = request.City,
            Country = request.Country,
            PostalCode = request.PostalCode
        };
    }

    public static void UpdateEntity(this Location location, UpdateLocationRequest request)
    {
        location.Address = request.Address;
        location.City = request.City;
        location.Country = request.Country;
        location.PostalCode = request.PostalCode;
    }

    public static LocationResponse ToResponse(this Location location)
    {
        return new LocationResponse
        {
            Id = location.Id,
            Address = location.Address,
            City = location.City,
            Country = location.Country,
            PostalCode = location.PostalCode
        };
    }
}