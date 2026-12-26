namespace AspCoreFirstApp.Models.ViewModels;

public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);
public record GenreMovieCountVm(string GenreName, int Count);
public record RentalHistoryItemVm(string Title, DateTime RentedAt);
public record MostRentedMovieVm(string Title, int RentalCount);
