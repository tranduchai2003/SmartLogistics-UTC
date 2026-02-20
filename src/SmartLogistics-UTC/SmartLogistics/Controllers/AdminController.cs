using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLogistics.Data;
using SmartLogistics.Models;
using SmartLogistics.Models.ViewModels;

namespace SmartLogistics.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var totalStaff = await _userManager.Users.CountAsync();
            var totalVehicles = await _context.Vehicles.CountAsync();
            var activeVehicles = await _context.Vehicles.CountAsync(v => v.TrangThai == VehicleStatus.SanSang || v.TrangThai == VehicleStatus.DangDi);
            var pendingOrders = await _context.Orders.CountAsync(o => o.TrangThai == OrderStatus.ChoXuLy);
            var activeTrips = await _context.Trips.CountAsync(t => t.TrangThai == TripStatus.DangThucHien);
            var completedOrders = await _context.Orders.CountAsync(o => o.TrangThai == OrderStatus.HoanThanh);
            var deliveringOrders = await _context.Orders.CountAsync(o => o.TrangThai == OrderStatus.DangGiao);
            var cancelledOrders = await _context.Orders.CountAsync(o => o.TrangThai == OrderStatus.Huy);
            var assignedOrders = await _context.Orders.CountAsync(o => o.TrangThai == OrderStatus.DaGan);

            var model = new DashboardViewModel
            {
                TotalStaff = totalStaff,
                TotalVehicles = totalVehicles,
                ActiveVehicles = activeVehicles,
                PendingOrders = pendingOrders,
                ActiveTrips = activeTrips,
                CompletedOrders = completedOrders,
                DeliveringOrders = deliveringOrders,
                CancelledOrders = cancelledOrders,
                AssignedOrders = assignedOrders
            };

            return View(model);
        }
    }
}
