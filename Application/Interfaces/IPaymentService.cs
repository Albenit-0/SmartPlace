using Application.DTOs;

namespace Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponse?> GetByIdAsync(int id);
        Task<IEnumerable<PaymentResponse>> GetAllAsync();
        Task<PaymentResponse> CreateAsync(CreatePaymentRequest request);
        Task<PaymentResponse> UpdateAsync(UpdatePaymentRequest request);
        Task DeleteAsync(int id);
    }
}