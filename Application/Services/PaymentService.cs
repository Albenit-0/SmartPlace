
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaymentResponse?> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        return payment?.ToResponse();
    }

    public async Task<IEnumerable<PaymentResponse>> GetAllAsync()
    {
        var payments = await _repository.GetAllAsync();

        return payments.Select(payment => payment.ToResponse());
    }

    public async Task<PaymentResponse> CreateAsync(CreatePaymentRequest request)
    {
        var payment = request.ToEntity();

        await _repository.AddAsync(payment);

        return payment.ToResponse();
    }

    public async Task<PaymentResponse> UpdateAsync(UpdatePaymentRequest request)
    {
        var payment = await _repository.GetByIdAsync(request.Id);

        if (payment == null)
            throw new KeyNotFoundException(
                $"Payment with ID {request.Id} was not found.");

        payment.UpdateEntity(request);

        await _repository.UpdateAsync(payment);

        return payment.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
