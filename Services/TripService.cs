using TourMgmtAPI.Services;
using TourMgmtAPI.Models;
using TourMgmtAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace TourMgmtAPI.Services
{
    public class TripService : ITripService
    {
        private readonly TourMgmtDbContext _context;
        public TripService(TourMgmtDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddTrip(Trip trip)
        {
            _context.Trips.Add(trip);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteTrip(int id)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<Trip?> FindTripById(int id)
        {
            return await _context.Trips.FindAsync(id);
        }

        public async Task<Trip?> FindTripByName(string name)
        {
            return await _context.Trips.FirstOrDefaultAsync(t => t.NameOfTrip == name);
        }

        public async Task<IEnumerable<Trip>> GetTrips()
        {
            return await _context.Trips.ToListAsync();
        }

        public async Task<int> UpdateTrip(int id, Trip updatedTrip)
        {
            var existingTrip = await _context.Trips.FindAsync(id);
            if(existingTrip == null)
            {
                return 0;
            }
            existingTrip.NameOfTrip = updatedTrip.NameOfTrip;
            existingTrip.StartingLocation = updatedTrip.StartingLocation;
            existingTrip.DestinationLocation = updatedTrip.DestinationLocation;
            existingTrip.DurationOfTrip = updatedTrip.DurationOfTrip;
            existingTrip.CostOfTrip = updatedTrip.CostOfTrip;

            _context.Trips.Update(existingTrip);
            return await _context.SaveChangesAsync();
            
        }
    }
}
