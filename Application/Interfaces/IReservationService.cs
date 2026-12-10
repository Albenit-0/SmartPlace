using Application.DTOs;

namespace Application.Interfaces;

public interface IReservationService
{
    Task<ReservationResponse?> GetByIdAsync(int id);
    Task<IEnumerable<ReservationResponse>> GetAllAsync();
    Task<ReservationResponse> CreateAsync(CreateReservationRequest request);
    Task<ReservationResponse?> UpdateAsync(int id, UpdateReservationRequest request);
    Task DeleteAsync(int id);
}