using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class AdminMapping
{
    public static Admin ToEntity(this CreateAdminRequest request)
    {
        return new Admin
        {
            Name = request.FullName,
            Email = request.Email
        };
    }

    public static void UpdateEntity(this Admin admin, UpdateAdminRequest request)
    {
        admin.Name = request.FullName;
        admin.Email = request.Email;
    }

    public static AdminResponse ToResponse(this Admin admin)
    {
        return new AdminResponse
        {
            Id = admin.Id,
            FullName = admin.Name,
            Email = admin.Email
        };
    }
}
