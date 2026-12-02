using MongoDB.Driver;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Services
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDbSettings:ConnectionString"]?? throw new InvalidOperationException("MongoDB ConnectionString manquante.");

            var databaseName =configuration["MongoDbSettings:DatabaseName"]?? throw new InvalidOperationException("MongoDB DatabaseName manquant." );

            var collectionName =configuration["MongoDbSettings:CollectionName"]?? throw new InvalidOperationException("MongoDB CollectionName manquant." );

            var client = new MongoClient(connectionString);

            var database = client.GetDatabase(databaseName);

            _reviews = database.GetCollection<Review>(collectionName);
        }

        public async Task<List<Review>> GetAllAsync()
        {
            return await _reviews
                .Find(_ => true)
                .ToListAsync();
        }

        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();
        }

        public async Task CreateAsync(Review review)
        {
            await _reviews.InsertOneAsync(review);
            Console.WriteLine("Avis inséré avec succès dans MongoDB !");
        }
        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var reviews = await _reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();

            if (reviews.Count == 0)
                return 0;

            return reviews.Average(r => r.Rating);
        }
    }
}