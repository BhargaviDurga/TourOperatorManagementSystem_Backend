using TourMgmtAPI.Services;
using TourMgmtAPI.Models;
using TourMgmtAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace TourMgmtAPI.Services
{
    public class TripMasterService : ITripMasterService
    {
        private readonly TourMgmtDbContext _context;
        public TripMasterService(TourMgmtDbContext context)
        {
            _context = context;
        }
        public async Task<bool> HasSchedulingConflict(TripMaster tm)
        {
            // Check for same bus on same day
            var busConflict = await _context.TripMasters
                .AnyAsync(existing => existing.BusId == tm.BusId &&
                                    existing.TripDate == tm.TripDate &&
                                    existing.TripMasterId != tm.TripMasterId);

            // Check for same driver on same day
            var driverConflict = await _context.TripMasters
                .AnyAsync(existing => existing.DriverName == tm.DriverName &&
                                    existing.TripDate == tm.TripDate &&
                                    existing.TripMasterId != tm.TripMasterId);

            // Check for same conductor on same day
            var conductorConflict = await _context.TripMasters
                .AnyAsync(existing => existing.ConductorName == tm.ConductorName &&
                                    existing.TripDate == tm.TripDate &&
                                    existing.TripMasterId != tm.TripMasterId);

            return busConflict || driverConflict || conductorConflict;
        }

        public async Task<ValidationResult> ValidateTripMaster(TripMaster tm)
        {
            var result = new ValidationResult { IsValid = true };

            // Check bus capacity
            var bus = await _context.Buses.FindAsync(tm.BusId);
            if (bus != null && tm.NumberOfPassengers > bus.Capacity)
            {
                result.IsValid = false;
                result.Errors.Add($"Number of passengers ({tm.NumberOfPassengers}) exceeds bus capacity ({bus.Capacity}).");
            }

            // Check scheduling conflicts
            if (await HasSchedulingConflict(tm))
            {
                result.IsValid = false;

                var busConflict = await _context.TripMasters
                    .AnyAsync(existing => existing.BusId == tm.BusId &&
                                        existing.TripDate == tm.TripDate &&
                                        existing.TripMasterId != tm.TripMasterId);

                var driverConflict = await _context.TripMasters
                    .AnyAsync(existing => existing.DriverName == tm.DriverName &&
                                        existing.TripDate == tm.TripDate &&
                                        existing.TripMasterId != tm.TripMasterId);

                var conductorConflict = await _context.TripMasters
                    .AnyAsync(existing => existing.ConductorName == tm.ConductorName &&
                                        existing.TripDate == tm.TripDate &&
                                        existing.TripMasterId != tm.TripMasterId);

                if (busConflict)
                    result.Errors.Add("This bus is already assigned to another trip on the same day.");
                if (driverConflict)
                    result.Errors.Add("This driver is already assigned to another trip on the same day.");
                if (conductorConflict)
                    result.Errors.Add("This conductor is already assigned to another trip on the same day.");
            }

            return result;
        }

        public async Task<int> AddTM(TripMaster tm)
        {
            var validation = await ValidateTripMaster(tm);
            if (!validation.IsValid)
            {
                throw new InvalidOperationException(string.Join(" ", validation.Errors));
            }

            _context.TripMasters.Add(tm);
            return await _context.SaveChangesAsync();
        }
        //public async Task<int> AddTM(TripMaster tm)
        //{
        //    _context.TripMasters.Add(tm);
        //    return await _context.SaveChangesAsync();
        //}

        public async Task<int> DeleteTM(int id)
        {
            var t = await _context.TripMasters.FindAsync(id);
            if (t != null)
            {
                _context.TripMasters.Remove(t);
                return await _context.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<TripMaster> FindTMById(int id)
        {
            return await _context.TripMasters
                .Include(tm => tm.Bus)
                .Include(tm => tm.Trip)
                .FirstOrDefaultAsync(tm => tm.TripMasterId == id);
        }
        public async Task<IEnumerable<TripMaster>> FindTripMastersByName(string name)
        {
            return await _context.TripMasters
                .Include(tm => tm.Bus)
                .Include(tm => tm.Trip)
                .Where(tm => tm.DriverName == name)
                .ToListAsync();
        }
        public async Task<IEnumerable<TripMaster>> GetTM()
        {
            return await _context.TripMasters
                .Include(tm => tm.Bus)
                .Include(tm => tm.Trip)
                .ToListAsync();
        }

        public async Task<int> UpdateTM(int id, TripMaster updatedTm)
        {
            var validation = await ValidateTripMaster(updatedTm);
            if (!validation.IsValid)
            {
                throw new InvalidOperationException(string.Join(" ", validation.Errors));
            }

            var existingTm = await _context.TripMasters.FindAsync(id);
            if (existingTm == null)
            {
                return 0;
            }

            existingTm.BusId = updatedTm.BusId;
            existingTm.TripId = updatedTm.TripId;
            existingTm.NumberOfPassengers = updatedTm.NumberOfPassengers;
            existingTm.TripDate = updatedTm.TripDate;
            existingTm.ConductorName = updatedTm.ConductorName;
            existingTm.DriverName = updatedTm.DriverName;

            _context.TripMasters.Update(existingTm);
            return await _context.SaveChangesAsync();
        }
    }
}
