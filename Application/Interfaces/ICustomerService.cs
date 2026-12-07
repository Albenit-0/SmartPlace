using Application.DTOs;

namespace Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse?> GetByIdAsync(int id);

    Task<IEnumerable<CustomerResponse>> GetAllAsync();

    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request);

    Task<CustomerResponse> UpdateAsync(UpdateCustomerRequest request);

    Task DeleteAsync(int id);
}
