namespace SmartLogistics.Models
{
    public enum VehicleStatus
    {
        SanSang,
        DangDi,
        BaoTri
    }

    public class Vehicle
    {
        public int Id { get; set; }
        public string BienSo { get; set; } = string.Empty;
        public string? LoaiXe { get; set; }
        public decimal TrongTai { get; set; }
        public VehicleStatus TrangThai { get; set; } = VehicleStatus.SanSang;
        public string? TaiXeId { get; set; }
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        // Navigation properties
        public AppUser? TaiXe { get; set; }
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
