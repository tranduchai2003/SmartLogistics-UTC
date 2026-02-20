namespace SmartLogistics.Models
{
    public enum TripDetailStatus
    {
        ChuaGiao,
        DangGiao,
        DaGiao
    }

    public class TripDetail
    {
        public int Id { get; set; }
        public int ChuyenDiId { get; set; }
        public int DonHangId { get; set; }
        public int ThuTu { get; set; }
        public TripDetailStatus TrangThai { get; set; } = TripDetailStatus.ChuaGiao;
        public DateTime? ThoiGianGiao { get; set; }

        // Navigation properties
        public Trip? ChuyenDi { get; set; }
        public Order? DonHang { get; set; }
    }
}
