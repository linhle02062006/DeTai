using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using QuanLyDonHang.Models;

namespace QuanLyDonHang.Controllers
{
    public class ThanhToanController : Controller
    {
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        private bool KiemTraDangNhap()
        {
            return Session["Username"] != null;
        }

        // GET: /ThanhToan/
        public ActionResult Index(string search, string trangThai)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            var thanhToans = db.ThanhToan
                .Include(t => t.DonHang)
                .Include(t => t.DonHang.KhachHang)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                thanhToans = thanhToans.Where(t =>
                    t.DonHang.MaDon.ToString().Contains(search) ||
                    (t.DonHang.KhachHang != null && t.DonHang.KhachHang.TenKH.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "all")
            {
                thanhToans = thanhToans.Where(t => t.TrangThaiThanhToan == trangThai);
            }

            thanhToans = thanhToans.OrderByDescending(t => t.NgayThanhToan);

            return View(thanhToans.ToList());
        }

        // GET: /ThanhToan/Details/5
        public ActionResult Details(int? id)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            ThanhToan thanhToan = db.ThanhToan
                .Include(t => t.DonHang)
                .Include(t => t.DonHang.KhachHang)
                .FirstOrDefault(t => t.MaThanhToan == id);

            if (thanhToan == null)
            {
                return HttpNotFound();
            }

            return View(thanhToan);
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
