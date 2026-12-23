using Microsoft.AspNetCore.Identity;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services
{
    public interface IUserCustomerService
    {
        /// <summary>
        /// Retourne l'Id du Customer lié à l'utilisateur ; le crée (et lie) s'il n'existe pas encore.
        /// À appeler à l'inscription ET (création paresseuse) avant la première location.
        /// </summary>
        Task<int> EnsureCustomerAsync(ApplicationUser user);
    }

    public class UserCustomerService : IUserCustomerService
    {
        private readonly RentalDbContext _rentalDb;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserCustomerService(RentalDbContext rentalDb, UserManager<ApplicationUser> userManager)
        {
            _rentalDb = rentalDb;
            _userManager = userManager;
        }

        public async Task<int> EnsureCustomerAsync(ApplicationUser user)
        {
            // Déjà lié et le Customer existe toujours ?
            if (user.CustomerId is int existingId &&
                await _rentalDb.Customers.FindAsync(existingId) != null)
                return existingId;

            // Écriture 1 (RentalDb) : création du Customer (abonnement Standard = 1)
            var customer = new Customer
            {
                Name = user.Email ?? user.UserName ?? "Client",
                Email = user.Email,
                MembershipTypeId = 1
            };
            _rentalDb.Customers.Add(customer);
            await _rentalDb.SaveChangesAsync();

            // Écriture 2 (IdentityDb) : lien user -> customer
            user.CustomerId = customer.Id;
            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
            {
                // Compensation : on annule l'écriture 1 pour ne pas laisser de Customer orphelin
                _rentalDb.Customers.Remove(customer);
                await _rentalDb.SaveChangesAsync();
                user.CustomerId = null;
                throw new InvalidOperationException("Impossible de lier le client à l'utilisateur : "
                    + string.Join("; ", update.Errors.Select(e => e.Description)));
            }

            return customer.Id;
        }
    }
}
