using Application.DTOs;
using ErrorOr;

namespace Application.Interfaces;

public interface IReviewService
{
    Task<ErrorOr<List<ReviewResponse>>> GetAllAsync();

    Task<ErrorOr<ReviewResponse>> GetByIdAsync(int id);

    Task<ErrorOr<ReviewResponse>> CreateAsync(CreateReviewRequest request);

    Task<ErrorOr<ReviewResponse>> UpdateAsync(
        int id,
        UpdateReviewRequest request);

    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
