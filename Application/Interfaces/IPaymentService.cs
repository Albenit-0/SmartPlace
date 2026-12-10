using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IPaymentService
{
    Task<ErrorOr<List<PaymentResponse>>> GetAllAsync();

    Task<ErrorOr<PaymentResponse>> GetByIdAsync(int id);

    Task<ErrorOr<PaymentResponse>> CreateAsync(CreatePaymentRequest request);

    Task<ErrorOr<PaymentResponse>> UpdateAsync(
        int id,
        UpdatePaymentRequest request);

    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
