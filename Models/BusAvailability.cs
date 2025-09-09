namespace TourMgmtAPI.Models
{
    public class BusAvailability
    {
        public Bus Bus { get; set; }
        public bool IsAvailable { get; set; }
        public int? AssignedTripId { get; set; }
    }
}
