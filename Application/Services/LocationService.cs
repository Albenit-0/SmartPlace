using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _repository;

    public LocationService(ILocationRepository repository)
    {
        _repository = repository;
    }

    public async Task<LocationResponse?> GetByIdAsync(int id)
    {
        var location = await _repository.GetByIdAsync(id);
        return location?.ToResponse();
    }

    public async Task<IEnumerable<LocationResponse>> GetAllAsync()
    {
        var locations = await _repository.GetAllAsync();
        return locations.Select(l => l.ToResponse());
    }

    public async Task<LocationResponse> CreateAsync(CreateLocationRequest request)
    {
        var location = request.ToEntity();
        await _repository.AddAsync(location);
        return location.ToResponse();
    }

    public async Task<LocationResponse?> UpdateAsync(int id, UpdateLocationRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return null;
        }

        existing.UpdateEntity(request);
        await _repository.UpdateAsync(existing);
        return existing.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}