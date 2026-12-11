using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _repository;

    public LocationService(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<LocationResponse>>> GetAllAsync()
    {
        var locations = await _repository.GetAllAsync();
        return locations.Select(l => l.ToResponse()).ToList();
    }

    public async Task<ErrorOr<LocationResponse>> GetByIdAsync(int id)
    {
        var location = await _repository.GetByIdAsync(id);
        if (location is null)
        {
            return Error.NotFound("Location.NotFound", $"Location with ID {id} was not found.");
        }

        return location.ToResponse();
    }

    public async Task<ErrorOr<LocationResponse>> CreateAsync(CreateLocationRequest request)
    {
        var location = request.ToEntity();
        await _repository.AddAsync(location);
        return location.ToResponse();
    }

    public async Task<ErrorOr<LocationResponse>> UpdateAsync(int id, UpdateLocationRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Location.NotFound", $"Location with ID {id} was not found.");
        }

        existing.UpdateEntity(request);
        await _repository.UpdateAsync(existing);
        return existing.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Location.NotFound", $"Location with ID {id} was not found.");
        }

        await _repository.DeleteAsync(id);
        return Result.Deleted;
    }
}