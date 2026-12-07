using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);

        return customer?.ToResponse();
    }

    public async Task<IEnumerable<CustomerResponse>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();

        return customers.Select(customer => customer.ToResponse());
    }

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request)
    {
        var customer = request.ToEntity();

        await _repository.AddAsync(customer);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> UpdateAsync(UpdateCustomerRequest request)
    {
        var customer = await _repository.GetByIdAsync(request.Id);

        if (customer == null)
            throw new KeyNotFoundException(
                $"Customer with ID {request.Id} was not found.");

        customer.UpdateEntity(request);

        await _repository.UpdateAsync(customer);

        return customer.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
