using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using QuanLyDonHang.Models;

namespace QuanLyDonHang.Controllers
{
    public class HomeController : Controller
    {
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        public ActionResult Index()
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Index", "Login");
            }

            var totalOrders = db.DonHang.Count();
            var pendingOrders = db.DonHang
                .Where(d => d.TrangThaiDonHang != null &&
                    (d.TrangThaiDonHang.TenTrangThai.Contains("Chờ")))
                .Count();
            var completedOrders = db.DonHang
                .Where(d => d.TrangThaiDonHang != null &&
                    (d.TrangThaiDonHang.TenTrangThai.Contains("Hoàn")))
                .Count();

            var totalRevenue = db.ThanhToan
                .Where(t => t.TrangThaiThanhToan == "Thành công")
                .Sum(t => t.SoTien) ?? 0;

            var totalProducts = db.SanPham.Count();
            var totalCustomers = db.KhachHang.Count();

            var recentOrders = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.TrangThaiDonHang)
                .OrderByDescending(d => d.MaDon)
                .Take(5)
                .ToList();

            ViewBag.TotalOrders = totalOrders;
            ViewBag.PendingOrders = pendingOrders;
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.RecentOrders = recentOrders;

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}