using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Repositories;
using ErrorOr;

namespace Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<ErrorOr<List<ReviewResponse>>> GetAllAsync()
    {
        var reviews = await _repository.GetAllAsync();

        return reviews
            .Select(review => review.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<ReviewResponse>> GetByIdAsync(int id)
    {
        var review = await _repository.GetByIdAsync(id);

        if (review is null)
            return Error.NotFound(
                "Review.NotFound",
                $"Review with ID {id} was not found.");

        return review.ToResponse();
    }

    public async Task<ErrorOr<ReviewResponse>> CreateAsync(
        CreateReviewRequest request)
    {
        var review = request.ToEntity();

        await _repository.AddAsync(review);

        return review.ToResponse();
    }

    public async Task<ErrorOr<ReviewResponse>> UpdateAsync(
        int id,
        UpdateReviewRequest request)
    {
        var review = await _repository.GetByIdAsync(id);

        if (review is null)
            return Error.NotFound(
                "Review.NotFound",
                $"Review with ID {id} was not found.");

        review.UpdateEntity(request);

        await _repository.UpdateAsync(review);

        return review.ToResponse();
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var review = await _repository.GetByIdAsync(id);

        if (review is null)
            return Error.NotFound(
                "Review.NotFound",
                $"Review with ID {id} was not found.");

        await _repository.DeleteAsync(id);

        return Result.Deleted;
    }
}
