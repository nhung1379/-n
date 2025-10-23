using Gallery_Art_System.Models;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using BCrypt.Net;
using X.PagedList.Extensions;

namespace Gallery_Art_System.Controllers
{
    public class UserController : Controller
    {
        private readonly ONLINE_GALLERY_ART_SYSTEMContext ctx = new ONLINE_GALLERY_ART_SYSTEMContext();

        // ✅ DANH SÁCH NGƯỜI DÙNG (ADMIN)
        public IActionResult Index(string? FullName, int pageNumber = 1)
        {
            int pageSize = 10;
            var users = ctx.Users.AsQueryable();

            if (!string.IsNullOrEmpty(FullName))
            {
                users = users.Where(u => u.FullName.Contains(FullName));
            }

            ViewBag.FullName = FullName;
            var pagedList = users.OrderByDescending(u => u.UserId).ToPagedList(pageNumber, pageSize);
            return View(pagedList);
        }

        // ✅ CREATE USER
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(User data)
        {
            if (!ModelState.IsValid)
                return View(data);

            data.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);
            data.CreatedAt = DateTime.Now;
            ctx.Users.Add(data);
            ctx.SaveChanges();

            return RedirectToAction("Index");
        }

        // ✅ EDIT USER
        public IActionResult Edit(int id)
        {
            var user = ctx.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User data)
        {
            var existing = ctx.Users.FirstOrDefault(u => u.UserId == data.UserId);
            if (existing == null) return NotFound();

            if (!string.IsNullOrEmpty(data.Password))
                existing.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);

            existing.FullName = data.FullName;
            existing.Gender = data.Gender;
            existing.Age = data.Age;
            existing.Email = data.Email;
            existing.Phone = data.Phone;
            existing.Address = data.Address;

            ctx.SaveChanges();
            return RedirectToAction("Index");
        }

        // ✅ DELETE
        public IActionResult Delete(int id)
        {
            var user = ctx.Users.Find(id);
            if (user != null)
            {
                ctx.Users.Remove(user);
                ctx.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ✅ ĐĂNG KÝ
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User data)
        {
            if (ctx.Users.Any(u => u.Username == data.Username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View(data);
            }

            data.Password = BCrypt.Net.BCrypt.HashPassword(data.Password);
            data.CreatedAt = DateTime.Now;

            ctx.Users.Add(data);
            ctx.SaveChanges();

            return RedirectToAction("Login");
        }

        // ✅ LOGIN
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(User data)
        {
            var user = ctx.Users.FirstOrDefault(u => u.Username == data.Username);
            if (user != null && BCrypt.Net.BCrypt.Verify(data.Password, user.Password))
            {
                HttpContext.Session.SetString("UserName", user.Username);
                HttpContext.Session.SetString("FullName", user.FullName ?? "");
                HttpContext.Session.SetInt32("UserId", user.UserId);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View(data);
        }

        // ✅ LOGOUT
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ✅ CHANGE PASSWORD
        public IActionResult ChangePassword() => View();

        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login");

            var user = ctx.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login");

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.Password))
            {
                ViewBag.Error = "Mật khẩu cũ không chính xác!";
                return View();
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            ctx.SaveChanges();
            ViewBag.Success = "Đổi mật khẩu thành công!";
            return View();
        }
    }
}
