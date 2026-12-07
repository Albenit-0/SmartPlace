
using Application.DTOs;

namespace Application.Interfaces;

public interface IPersonService
{
    Task<PersonResponse?> GetByIdAsync(int id);
    Task<IEnumerable<PersonResponse>> GetAllAsync();
    Task<PersonResponse> CreateAsync(CreatePersonRequest request);
    Task<PersonResponse> UpdateAsync(UpdatePersonRequest request);
    Task DeleteAsync(int id);
}
