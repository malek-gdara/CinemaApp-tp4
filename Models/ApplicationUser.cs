using Microsoft.AspNetCore.Identity;

namespace AspCoreFirstApp.Models
{
    /// <summary>
    /// Utilisateur Identity. Stocké dans IdentityDb.db (AppIdentityDbContext).
    /// CustomerId est une clé LOGIQUE vers Customer (RentalDb.db) : pas de FK,
    /// car deux fichiers SQLite distincts ne peuvent pas porter de contrainte entre eux.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string? City { get; set; }
        public int? CustomerId { get; set; }
    }
}
