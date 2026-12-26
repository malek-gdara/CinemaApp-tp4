using AspCoreFirstApp.Models;
using AspCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public interface IGenreService
{
    Task<List<Genre>> GetAllAsync();
    Task CreateAsync(Genre genre);
}

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    public GenreService(IGenericRepository<Genre> genres) => _genres = genres;

    public Task<List<Genre>> GetAllAsync() => _genres.Query().AsNoTracking().ToListAsync();

    public async Task CreateAsync(Genre genre)
    {
        await _genres.AddAsync(genre);
        await _genres.SaveChangesAsync();
    }
}
