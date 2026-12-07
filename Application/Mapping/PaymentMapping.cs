
using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class PaymentMapping
{
    public static Payment ToEntity(this CreatePaymentRequest request)
    {
        return new Payment
        {
            Amount = request.Amount,
            Status = request.Status,
            PaymentMethod = request.PaymentMethod,
            ReservationId = request.ReservationId
        };
    }

    public static void UpdateEntity(this Payment payment, UpdatePaymentRequest request)
    {
        payment.Amount = request.Amount;
        payment.Status = request.Status;
        payment.PaymentMethod = request.PaymentMethod;
        payment.ReservationId = request.ReservationId;
    }

    public static PaymentResponse ToResponse(this Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            Status = payment.Status,
            PaymentMethod = payment.PaymentMethod,
            ReservationId = payment.ReservationId
        };
    }
}
