using Application.DTOs;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class FacilityService : IFacilityService
{
    private readonly IFacilityRepository _repository;

    public FacilityService(IFacilityRepository repository)
    {
        _repository = repository;
    }

    public async Task<FacilityResponse?> GetByIdAsync(int id)
    {
        var facility = await _repository.GetByIdAsync(id);
        return facility?.ToResponse();
    }

    public async Task<IEnumerable<FacilityResponse>> GetAllAsync()
    {
        var facilities = await _repository.GetAllAsync();
        return facilities.Select(f => f.ToResponse());
    }

    public async Task<FacilityResponse> CreateAsync(CreateFacilityRequest request)
    {
        var facility = request.ToEntity();
        await _repository.AddAsync(facility);
        return facility.ToResponse();
    }

    public async Task<FacilityResponse?> UpdateAsync(int id, UpdateFacilityRequest request)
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