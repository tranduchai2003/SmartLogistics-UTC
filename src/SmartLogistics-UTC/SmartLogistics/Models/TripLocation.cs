namespace SmartLogistics.Models
{
    public class TripLocation
    {
        public int Id { get; set; }
        public int ChuyenDiId { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal TocDo { get; set; }
        public DateTime ThoiGian { get; set; } = DateTime.Now;

        // Navigation properties
        public Trip? ChuyenDi { get; set; }
    }
}
