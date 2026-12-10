using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class ReservationMapping
{
    public static Reservation ToEntity(this CreateReservationRequest request)
    {
        return new Reservation
        {
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            WorkspaceId = request.WorkspaceId,
            CustomerId = request.CustomerId
        };
    }

    public static void UpdateEntity(this Reservation reservation, UpdateReservationRequest request)
    {
        reservation.StartTime = request.StartTime;
        reservation.EndTime = request.EndTime;
        reservation.WorkspaceId = request.WorkspaceId;
        reservation.CustomerId = request.CustomerId;
    }

    public static ReservationResponse ToResponse(this Reservation reservation)
    {
        return new ReservationResponse
        {
            Id = reservation.Id,
            StartTime = reservation.StartTime,
            EndTime = reservation.EndTime,
            WorkspaceId = reservation.WorkspaceId,
            CustomerId = reservation.CustomerId
        };
    }
}