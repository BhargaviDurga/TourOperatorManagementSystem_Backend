using TourMgmtAPI.Models;

namespace TourMgmtAPI.Services
{
    public interface ITripMasterService
    {
        Task<int> AddTM(TripMaster tm);
        Task<int> UpdateTM(int id, TripMaster tm);
        Task<int> DeleteTM(int id);
        Task<IEnumerable<TripMaster>> GetTM();
        Task<TripMaster> FindTMById(int id);
        Task<IEnumerable<TripMaster>> FindTripMastersByName(string name);


        
    }
}
