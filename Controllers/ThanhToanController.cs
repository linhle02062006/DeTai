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
    /// <summary>
    /// [FIX M-04] Đã xóa KiemTraDangNhap() — dùng AuthorizeSessionAttribute global.
    /// [FIX H-05] Thông tin ngân hàng lấy từ BankConfig thay vì hardcode.
    /// </summary>
    public class ThanhToanController : Controller
    {
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        // GET: /ThanhToan/
        public ActionResult Index(string search, string trangThai)
        {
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

        // GET: /ThanhToan/QRPayment/5
        /// <summary>
        /// Hiển thị mã QR chuyển khoản VietQR cho đơn hàng.
        /// [FIX H-05] Thông tin ngân hàng từ BankConfig.
        /// </summary>
        public ActionResult QRPayment(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var donHang = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHang)
                .FirstOrDefault(d => d.MaDon == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            decimal tongTien = donHang.ChiTietDonHang
                .Sum(ct => (ct.SoLuong ?? 0) * (ct.DonGia ?? 0));

            string noiDung = "DH" + donHang.MaDon;
            if (donHang.KhachHang != null && !string.IsNullOrEmpty(donHang.KhachHang.TenKH))
            {
                noiDung += " " + donHang.KhachHang.TenKH;
            }

            var now = DateTime.Now;
            var viewModel = new OrderPaymentViewModel
            {
                TenNganHang = BankConfig.TenNganHang,
                MaNganHang = BankConfig.MaNganHang,
                SoTaiKhoan = BankConfig.SoTaiKhoan,
                ChuTaiKhoan = BankConfig.ChuTaiKhoan,
                MaDon = donHang.MaDon,
                SoTien = tongTien,
                NoiDung = noiDung,
                TenKhachHang = donHang.KhachHang?.TenKH ?? "Khách lẻ",
                ThoiGianTao = now,
                ThoiGianHetHan = now.AddMinutes(5)
            };

            return View(viewModel);
        }

        // POST: /ThanhToan/GenerateQRData/5
        /// <summary>
        /// Tạo lại dữ liệu QR mới (khi QR cũ hết hạn). Trả về JSON.
        /// [FIX C-02] Thêm ValidateAntiForgeryToken.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GenerateQRData(int? id)
        {
            if (id == null)
            {
                return Json(new { success = false, message = "Mã đơn không hợp lệ!" });
            }

            var donHang = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.ChiTietDonHang)
                .FirstOrDefault(d => d.MaDon == id);

            if (donHang == null)
            {
                return Json(new { success = false, message = "Đơn hàng không tồn tại!" });
            }

            decimal tongTien = donHang.ChiTietDonHang
                .Sum(ct => (ct.SoLuong ?? 0) * (ct.DonGia ?? 0));

            string noiDung = "DH" + donHang.MaDon;
            if (donHang.KhachHang != null && !string.IsNullOrEmpty(donHang.KhachHang.TenKH))
            {
                noiDung += " " + donHang.KhachHang.TenKH;
            }

            var now = DateTime.Now;
            var viewModel = new OrderPaymentViewModel
            {
                TenNganHang = BankConfig.TenNganHang,
                MaNganHang = BankConfig.MaNganHang,
                SoTaiKhoan = BankConfig.SoTaiKhoan,
                ChuTaiKhoan = BankConfig.ChuTaiKhoan,
                MaDon = donHang.MaDon,
                SoTien = tongTien,
                NoiDung = noiDung,
                TenKhachHang = donHang.KhachHang?.TenKH ?? "Khách lẻ",
                ThoiGianTao = now,
                ThoiGianHetHan = now.AddMinutes(5)
            };

            return Json(new
            {
                success = true,
                qrImageUrl = viewModel.QRImageUrl,
                soTien = viewModel.SoTienHienThi,
                noiDung = noiDung,
                thoiGianTao = now.ToString("dd/MM/yyyy HH:mm:ss"),
                thoiGianHetHan = viewModel.ThoiGianHetHan.ToString("yyyy-MM-ddTHH:mm:ss")
            });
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
