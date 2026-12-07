using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings;

public static class ReviewMapping
{
    public static Review ToEntity(this CreateReviewRequest request)
    {
        return new Review
        {
            Rating = request.Rating,
            Comment = request.Comment,
            CustomerId = request.CustomerId,
            WorkspaceId = request.WorkspaceId
        };
    }

    public static void UpdateEntity(this Review review, UpdateReviewRequest request)
    {
        review.Rating = request.Rating;
        review.Comment = request.Comment;
        review.CustomerId = request.CustomerId;
        review.WorkspaceId = request.WorkspaceId;
    }

    public static ReviewResponse ToResponse(this Review review)
    {
        return new ReviewResponse
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            CustomerId = review.CustomerId,
            WorkspaceId = review.WorkspaceId
        };
    }
}
