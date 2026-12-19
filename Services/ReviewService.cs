using MongoDB.Driver;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoSettings:ConnectionString"]);
            var database = client.GetDatabase(config["MongoSettings:DatabaseName"]);
            _reviews = database.GetCollection<Review>(config["MongoSettings:CollectionName"]);
        }

        // 1. Récupérer tous les avis d'un film
        public async Task<List<Review>> GetReviewsByMovieIdAsync(int movieId)
            => await _reviews.Find(r => r.MovieId == movieId)
                             .SortByDescending(r => r.CreatedAt)
                             .ToListAsync();

        // 2. Insérer un avis
        public async Task AddReviewAsync(Review review)
            => await _reviews.InsertOneAsync(review);

        // 3. Calculer la moyenne des avis (ratings)
        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var reviews = await GetReviewsByMovieIdAsync(movieId);
            return reviews.Count == 0 ? 0 : Math.Round(reviews.Average(r => r.Rating), 1);
        }
    }
}