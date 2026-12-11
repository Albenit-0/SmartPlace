using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IReservationService
{
    Task<ErrorOr<List<ReservationResponse>>> GetAllAsync();
    Task<ErrorOr<ReservationResponse>> GetByIdAsync(int id);
    Task<ErrorOr<ReservationResponse>> CreateAsync(CreateReservationRequest request);
    Task<ErrorOr<ReservationResponse>> UpdateAsync(int id, UpdateReservationRequest request);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}