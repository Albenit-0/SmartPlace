
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepository _repository;

    public PersonService(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<PersonResponse?> GetByIdAsync(int id)
    {
        var person = await _repository.GetByIdAsync(id);

        return person?.ToResponse();
    }

    public async Task<IEnumerable<PersonResponse>> GetAllAsync()
    {
        var persons = await _repository.GetAllAsync();

        return persons.Select(person => person.ToResponse());
    }

    public async Task<PersonResponse> CreateAsync(CreatePersonRequest request)
    {
        var person = request.ToEntity();

        await _repository.AddAsync(person);

        return person.ToResponse();
    }

    public async Task<PersonResponse> UpdateAsync(UpdatePersonRequest request)
    {
        var person = await _repository.GetByIdAsync(request.Id);

        if (person == null)
            throw new KeyNotFoundException(
                $"Person with ID {request.Id} was not found.");

        person.UpdateEntity(request);

        await _repository.UpdateAsync(person);

        return person.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
