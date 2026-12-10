using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<CustomerResponse>>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();

        return customers
            .Select(customer => customer.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<CustomerResponse>> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            return Error.NotFound(
                "Customer.NotFound",
                $"Customer with ID {id} was not found.");

        return customer.ToResponse();
    }

    public async Task<ErrorOr<CustomerResponse>> CreateAsync(
        CreateCustomerRequest request)
    {
        var customer = request.ToEntity();

        await _repository.AddAsync(customer);

        return customer.ToResponse();
    }

    public async Task<ErrorOr<CustomerResponse>> UpdateAsync(
        int id,
        UpdateCustomerRequest request)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            return Error.NotFound(
                "Customer.NotFound",
                $"Customer with ID {id} was not found.");

        customer.UpdateEntity(request);

        await _repository.UpdateAsync(customer);

        return customer.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        if (customer is null)
            return Error.NotFound(
                "Customer.NotFound",
                $"Customer with ID {id} was not found.");

        await _repository.DeleteAsync(id);

        return Result.Deleted;
    }
}
