using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data
{
    // Troisième contexte, dédié à l'authentification/autorisation (tables AspNet*).
    public class AppIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // indispensable : configure les tables AspNet*

            // Pas de HasOne<Customer>() : Customer vit dans une autre base.
            builder.Entity<ApplicationUser>(b =>
            {
                b.Property(u => u.City).HasMaxLength(100);
            });
        }
    }
}
