using TourMgmtAPI.Models;

namespace TourMgmtAPI.Services
{
    public interface IBusService
    {
        Task<int> AddBus(Bus bus);
        Task<int> UpdateBus(int id, Bus bus);
        Task<int> DeleteBus(int id);
        Task<IEnumerable<Bus>> GetBuses();
        Task<Bus?> FindBusById(int id);
        Task<IEnumerable<Bus>> FindBusByName(string name);
        Task<IEnumerable<BusAvailability>> GetBusesWithAvailability(DateOnly date);
    }
}
