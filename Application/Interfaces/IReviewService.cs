using Application.DTOs;

namespace Application.Interfaces;

public interface IReviewService
{
    Task<ReviewResponse?> GetByIdAsync(int id);
    Task<IEnumerable<ReviewResponse>> GetAllAsync();
    Task<ReviewResponse> CreateAsync(CreateReviewRequest request);
    Task<ReviewResponse> UpdateAsync(UpdateReviewRequest request);
    Task DeleteAsync(int id);
}
