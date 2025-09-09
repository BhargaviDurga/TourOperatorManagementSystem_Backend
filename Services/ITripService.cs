using TourMgmtAPI.Models;

namespace TourMgmtAPI.Services
{
    public interface ITripService
    {
        Task<int> AddTrip(Trip trip);
        Task<int> UpdateTrip(int id, Trip trip);
        Task<int> DeleteTrip(int id);
        Task<IEnumerable<Trip>> GetTrips();
        Task<Trip?> FindTripById(int id);
        Task<Trip?> FindTripByName(string name);
    }
}
