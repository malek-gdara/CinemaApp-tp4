using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;
using AspCoreFirstApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IGenericRepository<Rental> _rentals;
    private readonly ILogger<MovieService> _logger;

    public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres,
        IGenericRepository<Rental> rentals, ILogger<MovieService> logger)
    {
        _movies = movies;
        _genres = genres;
        _rentals = rentals;
        _logger = logger;
    }

    private IQueryable<Movie> WithGenre() => _movies.Query().AsNoTracking().Include(m => m.Genre);

    // I.4 - 1
    public Task<List<Movie>> GetByGenreNameAsync(string genreName)
        => WithGenre().Where(m => m.Genre!.Name == genreName).ToListAsync();

    // I.4 - 2
    public Task<List<Movie>> GetOrderedByNameThenGenreAsync()
        => WithGenre().OrderBy(m => m.Name).ThenBy(m => m.Genre!.Name).ToListAsync();

    // I.4 - 3
    public Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
        => WithGenre().Where(m => m.GenreId == genreId).ToListAsync();

    // I.4 - 4 : filtre, tri et pagination exécutés en SQL
    public async Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, int page, int pageSize)
    {
        page = Math.Max(1, page);
        var query = WithGenre()
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        _logger.LogInformation("SQL différé :\n{Sql}", query.ToQueryString());

        // Démonstration : un ToList() ici chargerait TOUS les films avant de filtrer
        var tooEarly = WithGenre();
        _logger.LogInformation("SQL avec ToList() trop tôt :\n{Sql}", tooEarly.ToQueryString());
        var inMemory = tooEarly.ToList()
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        _logger.LogInformation("Résultat en mémoire : {Count} film(s)", inMemory.Count);

        return await query.ToListAsync();
    }

    // 5
    public Task<List<MovieListItemVm>> GetMovieListAsync()
        => _movies.Query()
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();

    // 6 : les genres sans film ont un effectif de 0
    public async Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await _movies.Query()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.GenreId, x => x.Count);
        var genres = await _genres.Query().AsNoTracking().ToListAsync();

        return genres
            .Select(g => new GenreMovieCountVm(g.Name, counts.GetValueOrDefault(g.Id)))
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    // 7
    public Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = WithGenre();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));
        }
        if (genreId.HasValue) query = query.Where(m => m.GenreId == genreId.Value);
        if (onlyAvailable) query = query.Where(m => m.IsAvailable);
        return query.OrderBy(m => m.Name).ToListAsync();
    }

    // 8
    public async Task<bool> CanDeleteGenreAsync(Guid genreId)
        => !await _movies.Query().AnyAsync(m => m.GenreId == genreId);

    // 10 : agrégation dans la base Location, titres en une 2e requête
    public async Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top)
    {
        var stats = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(top)
            .ToListAsync();

        var ids = stats.Select(s => s.MovieId).ToList();
        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return stats
            .Select(s => new MostRentedMovieVm(titles.GetValueOrDefault(s.MovieId, "Film supprimé"), s.Count))
            .ToList();
    }

    // 11 : deux contextes
    public async Task<List<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query().Select(r => r.MovieId).Distinct().ToListAsync();
        return await WithGenre().Where(m => !rentedIds.Contains(m.Id)).ToListAsync();
    }

    public async Task<(List<Movie> Movies, int Page, int TotalPages)> GetPagedAsync(string sortOrder, int page, int pageSize)
    {
        var query = WithGenre();
        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(m => m.Name),
            "genre_asc" => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _ => query.OrderBy(m => m.Name)
        };

        var totalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);
        page = Math.Clamp(page, 1, Math.Max(1, totalPages));
        var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (movies, page, totalPages);
    }

    public Task<Movie?> GetDetailsAsync(int id)
        => WithGenre().FirstOrDefaultAsync(m => m.Id == id);

    public async Task CreateAsync(Movie movie)
    {
        movie.IsAvailable = true;
        await _movies.AddAsync(movie);
        await _movies.SaveChangesAsync();
    }

    // Ne modifie pas IsAvailable
    public async Task UpdateAsync(Movie movie)
    {
        var existing = await _movies.GetByIdAsync(movie.Id);
        if (existing == null) return;
        existing.Name = movie.Name;
        existing.GenreId = movie.GenreId;
        await _movies.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie == null) return;
        _movies.Remove(movie);
        await _movies.SaveChangesAsync();
    }
}
