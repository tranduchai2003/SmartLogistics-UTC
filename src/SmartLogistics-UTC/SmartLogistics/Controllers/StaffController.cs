using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLogistics.Models;
using SmartLogistics.Models.ViewModels;
using SmartLogistics.Helpers;

namespace SmartLogistics.Controllers
{
    [Authorize]
    public class StaffController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public StaffController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: /Staff
        public async Task<IActionResult> Index(string? search, UserType? role, int page = 1)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(u => u.FullName!.ToLower().Contains(search)
                    || u.Email!.ToLower().Contains(search)
                    || u.UserName!.ToLower().Contains(search));
            }

            if (role.HasValue)
            {
                query = query.Where(u => u.UserType == role.Value);
            }

            var orderedQuery = query.OrderBy(u => u.UserType).ThenBy(u => u.FullName);
            int pageSize = 10;
            var users = await PaginatedList<AppUser>.CreateAsync(orderedQuery, page, pageSize);

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewData["CurrentSearch"] = search;
            ViewData["CurrentRole"] = role;
            ViewData["Breadcrumb"] = new List<(string Text, string Url)>
            {
                ("Admin", Url.Action("Index", "Admin")!),
                ("Quản lý Nhân sự", "")
            };

            return View(users);
        }

        // GET: /Staff/Create
        public IActionResult Create()
        {
            return View(new StaffCreateViewModel());
        }

        // POST: /Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StaffCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByNameAsync(model.UserName);
            if (existingUser != null)
            {
                ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại");
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                UserType = model.UserType,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                TempData["Success"] = $"Đã thêm nhân sự \"{model.FullName}\" thành công!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: /Staff/Edit/id
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var model = new StaffEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName ?? "",
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                UserType = user.UserType
            };

            ViewData["Breadcrumb"] = new List<(string Text, string Url)>
            {
                ("Admin", Url.Action("Index", "Admin")!),
                ("Quản lý Nhân sự", Url.Action("Index", "Staff")!),
                ("Chỉnh sửa", "")
            };

            return View(model);
        }

        // POST: /Staff/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StaffEditViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.UserType = model.UserType;

            // Kiểm tra username thay đổi
            if (user.UserName != model.UserName)
            {
                var existingUser = await _userManager.FindByNameAsync(model.UserName);
                if (existingUser != null)
                {
                    ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại");
                    return View(model);
                }
                user.UserName = model.UserName;
                user.NormalizedUserName = model.UserName.ToUpper();
            }

            user.NormalizedEmail = model.Email.ToUpper();

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Đổi mật khẩu nếu có
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                if (!passResult.Succeeded)
                {
                    foreach (var error in passResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    return View(model);
                }
            }

            TempData["Success"] = $"Đã cập nhật nhân sự \"{model.FullName}\" thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Staff/Delete/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Không cho xóa chính mình
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser?.Id == user.Id)
            {
                TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình!";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = $"Đã xóa nhân sự \"{user.FullName}\" thành công!";
            }
            else
            {
                TempData["Error"] = "Có lỗi khi xóa nhân sự. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
