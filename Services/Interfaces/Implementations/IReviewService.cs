using System;

public interface IReviewService
{
    Task AddReviewAsync(Review review);
}
