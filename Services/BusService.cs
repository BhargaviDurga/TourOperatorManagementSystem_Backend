using TourMgmtAPI.Services;
using TourMgmtAPI.Models;
using TourMgmtAPI.Data;
using Microsoft.EntityFrameworkCore;


namespace TourMgmtAPI.Services
{
    public class BusService : IBusService
    {
        private readonly TourMgmtDbContext _context;
        public BusService(TourMgmtDbContext context)
        {
            _context = context;
        }
        public async Task<int> AddBus(Bus bus)
        {
            _context.Buses.Add(bus);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteBus(int id)
        {
            var bus = await _context.Buses.FindAsync(id);
            if (bus != null)
            {
                _context.Buses.Remove(bus); 
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<Bus?> FindBusById(int id)
        {
            return await _context.Buses.FindAsync(id);
        }

        public async Task<IEnumerable<Bus>> FindBusByName(string name)
        {
            return await _context.Buses
                                 .Where(b => b.Manufacturer == name)
                                 .ToListAsync();
        }

        public async Task<IEnumerable<Bus>> GetBuses()
        {
            return await _context.Buses.ToListAsync();
        }

        public async Task<int> UpdateBus(int id, Bus updatedbus)
        {
            var existingBus = await _context.Buses.FindAsync(id);
            if(existingBus == null)
            {
                return 0;
            }
            existingBus.RegistrationNumber = updatedbus.RegistrationNumber;
            existingBus.FuelType = updatedbus.FuelType;
            existingBus.Capacity = updatedbus.Capacity;
            existingBus.ModelYear = updatedbus.ModelYear;
            existingBus.Manufacturer = updatedbus.Manufacturer;
            _context.Buses.Update(existingBus);
            return await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<BusAvailability>> GetBusesWithAvailability(DateOnly date)
        {
            var buses = await _context.Buses.ToListAsync();
            var tripMastersOnDate = await _context.TripMasters
                .Where(tm => tm.TripDate == date)
                .ToListAsync();

            var busIdsAssigned = tripMastersOnDate.Select(tm => tm.BusId).ToList();

            var result = buses.Select(bus => new BusAvailability
            {
                Bus = bus,
                IsAvailable = !busIdsAssigned.Contains(bus.BusId),
                AssignedTripId = busIdsAssigned.Contains(bus.BusId)
                    ? tripMastersOnDate.First(tm => tm.BusId == bus.BusId).TripId
                    : (int?)null
            }).ToList();

            return result;
        }
    }
}
