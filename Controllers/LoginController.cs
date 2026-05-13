using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QuanLyDonHang.Models;

namespace QuanLyDonHang.Controllers
{
    /// <summary>
    /// Controller xử lý chức năng đăng nhập / đăng xuất hệ thống.
    /// Sử dụng Session để lưu trạng thái đăng nhập.
    /// </summary>
    /// [FIX H-01] AllowAnonymous — bỏ qua AuthorizeSessionAttribute global
    [AllowAnonymous]
    public class LoginController : Controller
    {
        // ===== TÀI KHOẢN MẶC ĐỊNH (có thể thay bằng database) =====
        private const string DEFAULT_USERNAME = "admin";
        private const string DEFAULT_PASSWORD = "123456";
        private const string DEFAULT_HOTEN = "Quản trị viên";

        /// <summary>
        /// GET: /Login/
        /// Hiển thị form đăng nhập.
        /// Nếu đã đăng nhập thì chuyển thẳng đến trang Đơn hàng.
        /// </summary>
        [HttpGet]
        public ActionResult Index()
        {
            // Kiểm tra nếu đã đăng nhập → chuyển đến trang quản lý
            if (Session["Username"] != null)
            {
                return RedirectToAction("Index", "DonHang");
            }

            return View();
        }

        /// <summary>
        /// POST: /Login/
        /// Xử lý đăng nhập: kiểm tra username/password, lưu Session.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(LoginViewModel model)
        {
            // Kiểm tra validation (Required fields)
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Kiểm tra tài khoản đăng nhập
            if (model.Username == DEFAULT_USERNAME && model.Password == DEFAULT_PASSWORD)
            {
                // Đăng nhập thành công → Lưu thông tin vào Session
                Session["Username"] = model.Username;
                Session["HoTen"] = DEFAULT_HOTEN;

                // Chuyển hướng đến trang quản lý đơn hàng
                return RedirectToAction("Index", "DonHang");
            }
            else
            {
                // Đăng nhập thất bại → Hiển thị lỗi
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View(model);
            }
        }

        /// <summary>
        /// GET: /Login/Logout
        /// Xử lý đăng xuất: xóa toàn bộ Session và chuyển về trang đăng nhập.
        /// </summary>
        public ActionResult Logout()
        {
            // Xóa toàn bộ session
            Session.Clear();
            Session.Abandon();

            // Chuyển về trang đăng nhập
            return RedirectToAction("Index");
        }
    }
}