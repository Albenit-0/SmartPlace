using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _repository;

    public ReservationService(IReservationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReservationResponse?> GetByIdAsync(int id)
    {
        var reservation = await _repository.GetByIdAsync(id);
        return reservation?.ToResponse();
    }

    public async Task<IEnumerable<ReservationResponse>> GetAllAsync()
    {
        var reservations = await _repository.GetAllAsync();
        return reservations.Select(r => r.ToResponse());
    }

    public async Task<ReservationResponse> CreateAsync(CreateReservationRequest request)
    {
        var reservation = request.ToEntity();
        await _repository.AddAsync(reservation);
        return reservation.ToResponse();
    }

    public async Task<ReservationResponse?> UpdateAsync(int id, UpdateReservationRequest request)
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