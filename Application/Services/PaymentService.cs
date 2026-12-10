using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repository;

    public PaymentService(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<PaymentResponse>>> GetAllAsync()
    {
        var payments = await _repository.GetAllAsync();

        return payments
            .Select(payment => payment.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<PaymentResponse>> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment is null)
            return Error.NotFound(
                "Payment.NotFound",
                $"Payment with ID {id} was not found.");

        return payment.ToResponse();
    }

    public async Task<ErrorOr<PaymentResponse>> CreateAsync(
        CreatePaymentRequest request)
    {
        var payment = request.ToEntity();

        await _repository.AddAsync(payment);

        return payment.ToResponse();
    }

    public async Task<ErrorOr<PaymentResponse>> UpdateAsync(
        int id,
        UpdatePaymentRequest request)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment is null)
            return Error.NotFound(
                "Payment.NotFound",
                $"Payment with ID {id} was not found.");

        payment.UpdateEntity(request);

        await _repository.UpdateAsync(payment);

        return payment.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment is null)
            return Error.NotFound(
                "Payment.NotFound",
                $"Payment with ID {id} was not found.");

        await _repository.DeleteAsync(id);

        return Result.Deleted;
    }
}
