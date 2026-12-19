using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Repositories;

public class MovieRepository : GenericRepository<Movie>, IMovieRepository
{
    private readonly ApplicationDbContext _appContext;

    public MovieRepository(ApplicationDbContext context) : base(context)
    {
        _appContext = context;
    }

    public async Task<IEnumerable<Movie>> GetByGenreAsync(Guid genreId)
    {
        return await _appContext.Movies
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Movie>> GetAvailableAsync()
    {
        return await _appContext.Movies
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .ToListAsync();
    }
}