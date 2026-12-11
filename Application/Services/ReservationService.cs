using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _repository;

    public ReservationService(IReservationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<ReservationResponse>>> GetAllAsync()
    {
        var reservations = await _repository.GetAllAsync();
        return reservations.Select(r => r.ToResponse()).ToList();
    }

    public async Task<ErrorOr<ReservationResponse>> GetByIdAsync(int id)
    {
        var reservation = await _repository.GetByIdAsync(id);
        if (reservation is null)
        {
            return Error.NotFound("Reservation.NotFound", $"Reservation with ID {id} was not found.");
        }

        return reservation.ToResponse();
    }

    public async Task<ErrorOr<ReservationResponse>> CreateAsync(CreateReservationRequest request)
    {
        var reservation = request.ToEntity();
        await _repository.AddAsync(reservation);
        return reservation.ToResponse();
    }

    public async Task<ErrorOr<ReservationResponse>> UpdateAsync(int id, UpdateReservationRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            return Error.NotFound("Reservation.NotFound", $"Reservation with ID {id} was not found.");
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
            return Error.NotFound("Reservation.NotFound", $"Reservation with ID {id} was not found.");
        }

        await _repository.DeleteAsync(id);
        return Result.Deleted;
    }
}