
using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rental;

        public RentalService(ApplicationDbContext catalog,  RentalDbContext rental)
        {
            _catalog = catalog;
            _rental = rental;
        }

        public async Task<(bool Success, string Message)> RentAsync(
            int movieId,
            int customerId)
        {
            var movie = await _catalog.Movies
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null)
                return (false, "Film introuvable.");

            if (!movie.IsAvailable)
                return (false, "Ce film n'est plus disponible.");

            bool customerExists = await _rental.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
                return (false, "Client introuvable.");

            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            };

            _rental.Rentals.Add(rental);

            await _rental.SaveChangesAsync();

            try
            {
                movie.IsAvailable = false;

                await _catalog.SaveChangesAsync();

                return (true, "Location effectuée avec succès.");
            }
            catch (DbUpdateConcurrencyException)
            {
                _rental.Rentals.Remove(rental);
                await _rental.SaveChangesAsync();

                return (false,"Le film vient d'être loué par un autre utilisateur.");
            }
            catch (Exception)
            {
                _rental.Rentals.Remove(rental);
                await _rental.SaveChangesAsync();

                return ( false, "La mise à jour du catalogue a échoué. "+ "La location a été annulée.");
            }
        }
    }
}