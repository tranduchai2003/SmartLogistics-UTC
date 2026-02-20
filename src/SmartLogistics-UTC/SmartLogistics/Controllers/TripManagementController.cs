using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmartLogistics.Data;
using SmartLogistics.Models;
using SmartLogistics.Models.ViewModels;
using SmartLogistics.Helpers;

namespace SmartLogistics.Controllers
{
    [Authorize]
    public class TripManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TripManagementController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /TripManagement
        public async Task<IActionResult> Index(string? search, TripStatus? status, int page = 1)
        {
            var query = _context.Trips
                .Include(t => t.Xe)
                .Include(t => t.TaiXe)
                .Include(t => t.TripDetails)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(t => t.TaiXe!.FullName!.ToLower().Contains(search)
                    || t.Xe!.BienSo.ToLower().Contains(search)
                    || t.Id.ToString().Contains(search));
            }

            if (status.HasValue)
                query = query.Where(t => t.TrangThai == status.Value);

            var orderedQuery = query.OrderByDescending(t => t.ThoiGianBatDau);
            int pageSize = 10;
            var trips = await PaginatedList<Trip>.CreateAsync(orderedQuery, page, pageSize);

            // Stats
            ViewBag.NotStarted = await _context.Trips.CountAsync(t => t.TrangThai == TripStatus.ChuaBatDau);
            ViewBag.InProgress = await _context.Trips.CountAsync(t => t.TrangThai == TripStatus.DangThucHien);
            ViewBag.Completed = await _context.Trips.CountAsync(t => t.TrangThai == TripStatus.HoanThanh);

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewData["CurrentSearch"] = search;
            ViewData["CurrentStatus"] = status;

            ViewData["Breadcrumb"] = new List<(string Text, string Url)>
            {
                ("Admin", Url.Action("Index", "Admin")!),
                ("Quản lý Chuyến đi", "")
            };

            return View(trips);
        }

        // GET: /TripManagement/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Xe)
                .Include(t => t.TaiXe)
                .Include(t => t.TripDetails)
                    .ThenInclude(td => td.DonHang)
                        .ThenInclude(o => o!.KhachHang)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null) return NotFound();

            ViewData["Breadcrumb"] = new List<(string Text, string Url)>
            {
                ("Admin", Url.Action("Index", "Admin")!),
                ("Quản lý Chuyến đi", Url.Action("Index")!),
                ($"Chi tiết #CD{trip.Id:D3}", "")
            };

            return View(trip);
        }

        // GET: /TripManagement/Create
        public async Task<IActionResult> Create()
        {
            var model = new TripFormViewModel
            {
                AvailableOrders = await _context.Orders
                    .Include(o => o.KhachHang)
                    .Where(o => o.TrangThai == OrderStatus.ChoXuLy)
                    .OrderBy(o => o.Id)
                    .ToListAsync()
            };

            await LoadVehicleAndDriverLists();

            ViewData["Breadcrumb"] = new List<(string Text, string Url)>
            {
                ("Admin", Url.Action("Index", "Admin")!),
                ("Quản lý Chuyến đi", Url.Action("Index")!),
                ("Tạo chuyến đi", "")
            };

            return View(model);
        }

        // POST: /TripManagement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TripFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableOrders = await _context.Orders
                    .Include(o => o.KhachHang)
                    .Where(o => o.TrangThai == OrderStatus.ChoXuLy)
                    .ToListAsync();
                await LoadVehicleAndDriverLists();
                return View(model);
            }

            var trip = new Trip
            {
                XeId = model.XeId,
                TaiXeId = model.TaiXeId,
                ThoiGianBatDau = model.ThoiGianBatDau,
                TongKhoangCach = model.TongKhoangCach,
                GhiChu = model.GhiChu,
                TrangThai = TripStatus.ChuaBatDau
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            // Gán đơn hàng vào chuyến
            if (model.SelectedOrderIds.Any())
            {
                var orderSeq = 1;
                foreach (var orderId in model.SelectedOrderIds)
                {
                    var order = await _context.Orders.FindAsync(orderId);
                    if (order != null && order.TrangThai == OrderStatus.ChoXuLy)
                    {
                        _context.TripDetails.Add(new TripDetail
                        {
                            ChuyenDiId = trip.Id,
                            DonHangId = orderId,
                            ThuTu = orderSeq++,
                            TrangThai = TripDetailStatus.ChuaGiao
                        });

                        order.TrangThai = OrderStatus.DaGan;
                    }
                }
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = $"Đã tạo chuyến đi #CD{trip.Id:D3} với {model.SelectedOrderIds.Count} đơn hàng!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /TripManagement/Start/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int id)
        {
            var trip = await _context.Trips.Include(t => t.TripDetails).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null) return NotFound();

            if (trip.TrangThai != TripStatus.ChuaBatDau)
            {
                TempData["Error"] = "Chuyến đi không ở trạng thái chờ bắt đầu!";
                return RedirectToAction(nameof(Details), new { id });
            }

            trip.TrangThai = TripStatus.DangThucHien;
            trip.ThoiGianBatDau = DateTime.Now;

            // Cập nhật trạng thái đơn hàng
            foreach (var td in trip.TripDetails)
            {
                var order = await _context.Orders.FindAsync(td.DonHangId);
                if (order != null)
                    order.TrangThai = OrderStatus.DangGiao;
                td.TrangThai = TripDetailStatus.DangGiao;
            }

            // Cập nhật trạng thái xe
            var vehicle = await _context.Vehicles.FindAsync(trip.XeId);
            if (vehicle != null)
                vehicle.TrangThai = VehicleStatus.DangDi;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã bắt đầu chuyến đi #CD{trip.Id:D3}!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /TripManagement/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id)
        {
            var trip = await _context.Trips.Include(t => t.TripDetails).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null) return NotFound();

            if (trip.TrangThai != TripStatus.DangThucHien)
            {
                TempData["Error"] = "Chuyến đi không ở trạng thái đang thực hiện!";
                return RedirectToAction(nameof(Details), new { id });
            }

            trip.TrangThai = TripStatus.HoanThanh;
            trip.ThoiGianKetThuc = DateTime.Now;

            // Cập nhật trạng thái đơn hàng
            foreach (var td in trip.TripDetails)
            {
                var order = await _context.Orders.FindAsync(td.DonHangId);
                if (order != null)
                    order.TrangThai = OrderStatus.HoanThanh;
                td.TrangThai = TripDetailStatus.DaGiao;
                td.ThoiGianGiao = DateTime.Now;
            }

            // Cập nhật trạng thái xe
            var vehicle = await _context.Vehicles.FindAsync(trip.XeId);
            if (vehicle != null)
                vehicle.TrangThai = VehicleStatus.SanSang;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã hoàn thành chuyến đi #CD{trip.Id:D3}!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: /TripManagement/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var trip = await _context.Trips.Include(t => t.TripDetails).FirstOrDefaultAsync(t => t.Id == id);
            if (trip == null) return NotFound();

            if (trip.TrangThai == TripStatus.DangThucHien)
            {
                TempData["Error"] = "Không thể xóa chuyến đi đang thực hiện!";
                return RedirectToAction(nameof(Index));
            }

            // Trả lại trạng thái đơn hàng
            foreach (var td in trip.TripDetails)
            {
                var order = await _context.Orders.FindAsync(td.DonHangId);
                if (order != null && order.TrangThai == OrderStatus.DaGan)
                    order.TrangThai = OrderStatus.ChoXuLy;
            }

            _context.TripDetails.RemoveRange(trip.TripDetails);
            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã xóa chuyến đi #CD{id:D3}!";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadVehicleAndDriverLists()
        {
            var vehicles = await _context.Vehicles
                .Where(v => v.TrangThai == VehicleStatus.SanSang)
                .OrderBy(v => v.BienSo)
                .Select(v => new SelectListItem
                {
                    Value = v.Id.ToString(),
                    Text = v.BienSo + " - " + v.LoaiXe
                })
                .ToListAsync();
            vehicles.Insert(0, new SelectListItem("-- Chọn xe --", ""));
            ViewBag.VehicleList = vehicles;

            var drivers = await _userManager.Users
                .Where(u => u.UserType == UserType.TaiXe)
                .OrderBy(u => u.FullName)
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.FullName + " (" + u.UserName + ")"
                })
                .ToListAsync();
            drivers.Insert(0, new SelectListItem("-- Chọn tài xế --", ""));
            ViewBag.DriverList = drivers;
        }
    }
}
