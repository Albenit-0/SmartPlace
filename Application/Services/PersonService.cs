using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repository;

    public PersonService(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<PersonResponse>>> GetAllAsync()
    {
        var persons = await _repository.GetAllAsync();

        return persons
            .Select(person => person.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<PersonResponse>> GetByIdAsync(int id)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
            return Error.NotFound(
                "Person.NotFound",
                $"Person with ID {id} was not found.");

        return person.ToResponse();
    }

    public async Task<ErrorOr<PersonResponse>> CreateAsync(
        CreatePersonRequest request)
    {
        var person = request.ToEntity();

        await _repository.AddAsync(person);

        return person.ToResponse();
    }

    public async Task<ErrorOr<PersonResponse>> UpdateAsync(
        int id,
        UpdatePersonRequest request)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
            return Error.NotFound(
                "Person.NotFound",
                $"Person with ID {id} was not found.");

        person.UpdateEntity(request);

        await _repository.UpdateAsync(person);

        return person.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
            return Error.NotFound(
                "Person.NotFound",
                $"Person with ID {id} was not found.");

        await _repository.DeleteAsync(id);

        return Result.Deleted;
    }
}
