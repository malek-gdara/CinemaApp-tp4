using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;

namespace AspCoreFirstApp.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public async Task<List<Review>> GetReviewsByMovieIdAsync(int movieId)
        => await _reviewRepository.GetByMovieIdAsync(movieId);

    public async Task AddReviewAsync(Review review)
        => await _reviewRepository.AddAsync(review);

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await _reviewRepository.GetByMovieIdAsync(movieId);
        return reviews.Count == 0 ? 0 : Math.Round(reviews.Average(r => r.Rating), 1);
    }
}