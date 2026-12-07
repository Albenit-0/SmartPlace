
using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;

namespace Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<ReviewResponse?> GetByIdAsync(int id)
    {
        var review = await _repository.GetByIdAsync(id);

        return review?.ToResponse();
    }

    public async Task<IEnumerable<ReviewResponse>> GetAllAsync()
    {
        var reviews = await _repository.GetAllAsync();

        return reviews.Select(review => review.ToResponse());
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request)
    {
        var review = request.ToEntity();

        await _repository.AddAsync(review);

        return review.ToResponse();
    }

    public async Task<ReviewResponse> UpdateAsync(UpdateReviewRequest request)
    {
        var review = await _repository.GetByIdAsync(request.Id);

        if (review == null)
            throw new KeyNotFoundException(
                $"Review with ID {request.Id} was not found.");

        review.UpdateEntity(request);

        await _repository.UpdateAsync(review);

        return review.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
