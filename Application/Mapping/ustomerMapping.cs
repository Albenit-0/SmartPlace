using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class CustomerMapping
{
    public static Customer ToEntity(this CreateCustomerRequest request)
    {
        return new Customer
        {
            Name = request.FullName,
            Email = request.Email
        };
    }

    public static void UpdateEntity(this Customer customer, UpdateCustomerRequest request)
    {
        customer.Name = request.FullName;
        customer.Email = request.Email;
    }

    public static CustomerResponse ToResponse(this Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            FullName = customer.Name,
            Email = customer.Email
        };
    }
}
