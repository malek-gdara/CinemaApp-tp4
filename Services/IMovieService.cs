using AspCoreFirstApp.Models;
using AspCoreFirstApp.Models.ViewModels;

namespace AspCoreFirstApp.Services;

public interface IMovieService
{
    Task<List<Movie>> GetByGenreNameAsync(string genreName);
    Task<List<Movie>> GetOrderedByNameThenGenreAsync();
    Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
    Task<List<Movie>> GetAvailableByGenreAsync(Guid genreId, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreMovieCountVm>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);
    Task<List<MostRentedMovieVm>> GetMostRentedMoviesAsync(int top);
    Task<List<Movie>> GetNeverRentedMoviesAsync();

    Task<(List<Movie> Movies, int Page, int TotalPages)> GetPagedAsync(string sortOrder, int page, int pageSize);
    Task<Movie?> GetDetailsAsync(int id);
    Task CreateAsync(Movie movie);
    Task UpdateAsync(Movie movie);
    Task DeleteAsync(int id);
}
