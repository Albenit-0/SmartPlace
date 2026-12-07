
using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class PersonMapping
{
    public static Person ToEntity(this CreatePersonRequest request)
    {
        return new Person
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone
        };
    }

    public static void UpdateEntity(this Person person, UpdatePersonRequest request)
    {
        person.FullName = request.FullName;
        person.Email = request.Email;
        person.Phone = request.Phone;
    }

    public static PersonResponse ToResponse(this Person person)
    {
        return new PersonResponse
        {
            Id = person.Id,
            FullName = person.FullName,
            Email = person.Email,
            Phone = person.Phone
        };
    }
}
