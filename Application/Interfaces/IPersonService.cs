using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IPersonService
{
    Task<ErrorOr<List<PersonResponse>>> GetAllAsync();

    Task<ErrorOr<PersonResponse>> GetByIdAsync(int id);

    Task<ErrorOr<PersonResponse>> CreateAsync(CreatePersonRequest request);

    Task<ErrorOr<PersonResponse>> UpdateAsync(
        int id,
        UpdatePersonRequest request);

    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
