using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieIdAsync(int movieId);
    Task AddAsync(Review review);
}