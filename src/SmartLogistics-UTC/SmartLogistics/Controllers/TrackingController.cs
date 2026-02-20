using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLogistics.Data;
using SmartLogistics.Models;

namespace SmartLogistics.Controllers
{
    [Authorize]
    public class TrackingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrackingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Tracking
        public async Task<IActionResult> Index(string? filter)
        {
            var query = _context.Vehicles
                .Include(v => v.TaiXe)
                .Include(v => v.Trips.Where(t => t.TrangThai == TripStatus.DangThucHien))
                .AsQueryable();

            if (filter == "active")
                query = query.Where(v => v.TrangThai == VehicleStatus.DangDi);

            var vehicles = await query.OrderByDescending(v => v.TrangThai == VehicleStatus.DangDi)
                                       .ThenBy(v => v.BienSo)
                                       .ToListAsync();

            // Get latest locations for active trips
            var activeTrips = await _context.Trips
                .Where(t => t.TrangThai == TripStatus.DangThucHien)
                .Select(t => t.Id)
                .ToListAsync();

            var latestLocations = new Dictionary<int, TripLocation>();
            foreach (var tripId in activeTrips)
            {
                var loc = await _context.TripLocations
                    .Where(l => l.ChuyenDiId == tripId)
                    .OrderByDescending(l => l.ThoiGian)
                    .FirstOrDefaultAsync();
                if (loc != null) latestLocations[tripId] = loc;
            }

            ViewBag.Filter = filter;
            ViewBag.LatestLocations = latestLocations;
            ViewBag.ActiveCount = vehicles.Count(v => v.TrangThai == VehicleStatus.DangDi);
            ViewBag.TotalCount = vehicles.Count;

            return View(vehicles);
        }
    }
}
