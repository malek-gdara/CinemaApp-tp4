using AspCoreFirstApp.Models;
using MongoDB.Driver;

namespace AspCoreFirstApp.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IConfiguration config)
    {
        var client = new MongoClient(config["MongoSettings:ConnectionString"]);
        var database = client.GetDatabase(config["MongoSettings:DatabaseName"]);
        _reviews = database.GetCollection<Review>(config["MongoSettings:CollectionName"]);
    }

    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        => await _reviews.Find(r => r.MovieId == movieId)
                         .SortByDescending(r => r.CreatedAt)
                         .ToListAsync();

    public async Task AddAsync(Review review)
        => await _reviews.InsertOneAsync(review);
}