using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface ICustomerService
{
    Task<ErrorOr<List<CustomerResponse>>> GetAllAsync();

    Task<ErrorOr<CustomerResponse>> GetByIdAsync(int id);

    Task<ErrorOr<CustomerResponse>> CreateAsync(CreateCustomerRequest request);

    Task<ErrorOr<CustomerResponse>> UpdateAsync(
        int id,
        UpdateCustomerRequest request);

    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
