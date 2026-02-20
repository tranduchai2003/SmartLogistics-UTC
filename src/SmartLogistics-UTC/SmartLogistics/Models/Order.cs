namespace SmartLogistics.Models
{
    public enum OrderStatus
    {
        ChoXuLy,
        DaGan,
        DangGiao,
        HoanThanh,
        Huy
    }

    public class Order
    {
        public int Id { get; set; }
        public int KhachHangId { get; set; }
        public string DiemDi { get; set; } = string.Empty;
        public decimal DiemDiLat { get; set; }
        public decimal DiemDiLng { get; set; }
        public string DiemDen { get; set; } = string.Empty;
        public decimal DiemDenLat { get; set; }
        public decimal DiemDenLng { get; set; }
        public decimal KhoiLuong { get; set; }
        public decimal GiaCuoc { get; set; }
        public OrderStatus TrangThai { get; set; } = OrderStatus.ChoXuLy;
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayGiaoHang { get; set; }

        // Navigation properties
        public Customer? KhachHang { get; set; }
        public ICollection<TripDetail> TripDetails { get; set; } = new List<TripDetail>();
    }
}
