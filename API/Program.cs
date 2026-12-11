using Application.DTOs;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class FacilityService : IFacilityService
{
    private readonly IFacilityRepository _repository;

    public FacilityService(IFacilityRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<FacilityResponse>>> GetAllAsync()
    {
        var facilities = await _repository.GetAllAsync();
        return facilities.Select(f => f.ToResponse()).ToList();
    }

    public async Task<ErrorOr<FacilityResponse>> GetByIdAsync(int id)
    {
        var facility = await _repository.GetByIdAsync(id);
        if (facility is null)
        {
            return Error.NotFound("Facility.NotFound", $"Facility with ID {id} was not found.");
        }

        return facility.ToResponse();
    }

    public async Task<ErrorOr<FacilityResponse>> CreateAsync(CreateFacilityRequest request)
    {
        var facility = request.ToEntity();
        await _repository.AddAsync(facility);
        return facility.ToResponse();
    }

    public async Task<ErrorOr<FacilityResponse>> UpdateAsync(int id, UpdateFacilityRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Facility.NotFound", $"Facility with ID {id} was not found.");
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
            return Error.NotFound("Facility.NotFound", $"Facility with ID {id} was not found.");
        }

        await _repository.DeleteAsync(id);
        return Result.Deleted;
    }
}