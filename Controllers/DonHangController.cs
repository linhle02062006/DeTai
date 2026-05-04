using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QuanLyDonHang.Models;

namespace QuanLyDonHang.Controllers
{
    /// <summary>
    /// Controller quản lý đơn hàng (CRUD).
    /// Yêu cầu đăng nhập trước khi truy cập.
    /// </summary>
    public class DonHangController : Controller
    {
        // ===== KẾT NỐI DATABASE =====
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        /// <summary>
        /// Kiểm tra đăng nhập trước mỗi action.
        /// Nếu chưa đăng nhập → chuyển về trang Login.
        /// </summary>
        private bool KiemTraDangNhap()
        {
            return Session["Username"] != null;
        }

        // =============================================
        // 1. INDEX - HIỂN THỊ DANH SÁCH ĐƠN HÀNG
        // =============================================

        /// <summary>
        /// GET: /DonHang/
        /// Lấy danh sách tất cả đơn hàng kèm thông tin khách hàng và trạng thái.
        /// </summary>
        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            // Lấy danh sách đơn hàng, Include các bảng liên quan
            var danhSachDonHang = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.TrangThaiDonHang)
                .Include(d => d.ThanhToan)
                .OrderByDescending(d => d.MaDon)
                .ToList();

            return View(danhSachDonHang);
        }

        // =============================================
        // 2. CREATE - THÊM ĐƠN HÀNG MỚI
        // =============================================

        /// <summary>
        /// GET: /DonHang/Create
        /// Hiển thị form thêm đơn hàng mới.
        /// </summary>
        [HttpGet]
        public ActionResult Create()
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.KhachHangs = db.KhachHang.OrderBy(k => k.TenKH).ToList();
            ViewBag.SanPhams = db.SanPham.Where(sp => sp.SoLuongTon > 0).OrderBy(sp => sp.TenSP).ToList();
            
            return View();
        }

        [HttpPost]
        public ActionResult CreateAjax(OrderPayload payload)
        {
            if (!KiemTraDangNhap())
            {
                return Json(new { success = false, message = "Chưa đăng nhập!" });
            }

            if (payload == null || payload.ChiTiets == null || !payload.ChiTiets.Any())
            {
                return Json(new { success = false, message = "Đơn hàng phải có ít nhất 1 sản phẩm!" });
            }

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    // 1. Tạo đơn hàng
                    var trangThaiCho = db.TrangThaiDonHang.FirstOrDefault(t => t.TenTrangThai.Contains("Chờ") || t.TenTrangThai.Contains("chờ"))?.MaTrangThai ?? 1;
                    var trangThaiXacNhan = db.TrangThaiDonHang.FirstOrDefault(t => t.TenTrangThai.Contains("Xác nhận") || t.TenTrangThai.Contains("xác nhận"))?.MaTrangThai ?? 2;
                    
                    DonHang donHang = new DonHang
                    {
                        MaKH = payload.MaKH,
                        NgayDat = DateTime.Now,
                        MaTrangThai = payload.PhuongThucThanhToan == "Chuyển khoản" ? trangThaiXacNhan : trangThaiCho
                    };
                    
                    db.DonHang.Add(donHang);
                    db.SaveChanges(); // Lưu để lấy MaDon

                    decimal tongTien = 0;

                    // 2. Thêm chi tiết đơn hàng
                    foreach (var item in payload.ChiTiets)
                    {
                        var sp = db.SanPham.Find(item.MaSP);
                        if (sp == null || sp.SoLuongTon < item.SoLuong)
                        {
                            throw new Exception($"Sản phẩm '{sp?.TenSP}' không đủ tồn kho!");
                        }

                        ChiTietDonHang ct = new ChiTietDonHang
                        {
                            MaDon = donHang.MaDon,
                            MaSP = item.MaSP,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia
                        };
                        db.ChiTietDonHang.Add(ct);

                        // Trừ tồn kho
                        sp.SoLuongTon -= item.SoLuong;
                        
                        tongTien += (item.SoLuong * item.DonGia);
                    }

                    // 3. Tạo thanh toán
                    ThanhToan tt = new ThanhToan
                    {
                        MaDon = donHang.MaDon,
                        NgayThanhToan = DateTime.Now,
                        SoTien = tongTien,
                        PhuongThuc = payload.PhuongThucThanhToan,
                        TrangThaiThanhToan = payload.PhuongThucThanhToan == "Chuyển khoản" ? "Thành công" : "Chờ duyệt"
                    };
                    db.ThanhToan.Add(tt);

                    db.SaveChanges();
                    transaction.Commit();

                    TempData["ThongBao"] = "Tạo đơn hàng thành công!";
                    return Json(new { success = true, message = "Tạo đơn hàng thành công!", orderId = donHang.MaDon });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Json(new { success = false, message = "Lỗi: " + ex.Message });
                }
            }
        }

        // =============================================
        // 3. EDIT - CHỈNH SỬA ĐƠN HÀNG
        // =============================================

        /// <summary>
        /// GET: /DonHang/Edit/5
        /// Hiển thị form chỉnh sửa đơn hàng theo mã.
        /// </summary>
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            // Kiểm tra id có hợp lệ không
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Tìm đơn hàng theo mã
            DonHang donHang = db.DonHang.Find(id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            // Chuẩn bị dropdown với giá trị đã chọn
            ViewBag.MaKH = new SelectList(db.KhachHang, "MaKH", "TenKH", donHang.MaKH);
            ViewBag.MaTrangThai = new SelectList(db.TrangThaiDonHang, "MaTrangThai", "TenTrangThai", donHang.MaTrangThai);

            return View(donHang);
        }

        /// <summary>
        /// POST: /DonHang/Edit/5
        /// Xử lý cập nhật thông tin đơn hàng.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaDon,MaKH,NgayDat,MaTrangThai")] DonHang donHang)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (ModelState.IsValid)
            {
                // Đánh dấu entity đã được chỉnh sửa
                db.Entry(donHang).State = EntityState.Modified;
                db.SaveChanges();

                // Thông báo thành công
                TempData["ThongBao"] = "Cập nhật đơn hàng #" + donHang.MaDon + " thành công!";
                return RedirectToAction("Index");
            }

            // Nếu validation lỗi → hiển thị lại form
            ViewBag.MaKH = new SelectList(db.KhachHang, "MaKH", "TenKH", donHang.MaKH);
            ViewBag.MaTrangThai = new SelectList(db.TrangThaiDonHang, "MaTrangThai", "TenTrangThai", donHang.MaTrangThai);

            return View(donHang);
        }

        // =============================================
        // 4. DELETE - XÓA ĐƠN HÀNG
        // =============================================

        /// <summary>
        /// GET: /DonHang/Delete/5
        /// Hiển thị trang xác nhận xóa đơn hàng.
        /// </summary>
        [HttpGet]
        public ActionResult Delete(int? id)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Tìm đơn hàng kèm thông tin liên quan
            DonHang donHang = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.TrangThaiDonHang)
                .FirstOrDefault(d => d.MaDon == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            return View(donHang);
        }

        /// <summary>
        /// POST: /DonHang/Delete/5
        /// Xử lý xóa đơn hàng khỏi database.
        /// Xóa các bảng con trước (ChiTietDonHang, ThanhToan).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int MaDon)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            // Tìm đơn hàng
            DonHang donHang = db.DonHang.Find(MaDon);

            if (donHang != null)
            {
                // Xóa các chi tiết đơn hàng trước
                var chiTiets = db.ChiTietDonHang.Where(ct => ct.MaDon == MaDon).ToList();
                db.ChiTietDonHang.RemoveRange(chiTiets);

                // Xóa các thanh toán trước
                var thanhToans = db.ThanhToan.Where(tt => tt.MaDon == MaDon).ToList();
                db.ThanhToan.RemoveRange(thanhToans);

                // Xóa đơn hàng
                db.DonHang.Remove(donHang);
                db.SaveChanges();

                // Thông báo thành công
                TempData["ThongBao"] = "Xóa đơn hàng #" + MaDon + " thành công!";
            }

            return RedirectToAction("Index");
        }

        // =============================================
        // 5. DETAILS - CHI TIẾT ĐƠN HÀNG
        // =============================================

        /// <summary>
        /// GET: /DonHang/Details/5
        /// Hiển thị chi tiết đơn hàng kèm danh sách sản phẩm và thanh toán.
        /// </summary>
        [HttpGet]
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

            DonHang donHang = db.DonHang
                .Include(d => d.KhachHang)
                .Include(d => d.TrangThaiDonHang)
                .Include(d => d.ChiTietDonHang.Select(ct => ct.SanPham))
                .Include(d => d.ThanhToan)
                .FirstOrDefault(d => d.MaDon == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            ViewBag.SanPhams = db.SanPham.Where(sp => sp.SoLuongTon > 0).ToList();
            ViewBag.TrangThais = db.TrangThaiDonHang.ToList();

            return View(donHang);
        }

        // =============================================
        // 6. CHI TIẾT - THÊM SẢN PHẨM VÀO ĐƠN HÀNG
        // =============================================

        /// <summary>
        /// POST: /DonHang/ChiTiet
        /// Thêm sản phẩm vào đơn hàng + tự động trừ tồn kho.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChiTiet(int MaDon, int MaSP, int SoLuong)
        {
            if (!KiemTraDangNhap())
            {
                return Json(new { success = false, message = "Chưa đăng nhập!" });
            }

            if (SoLuong <= 0)
            {
                return Json(new { success = false, message = "Số lượng phải lớn hơn 0!" });
            }

            // Kiểm tra đơn hàng tồn tại
            var donHang = db.DonHang.Find(MaDon);
            if (donHang == null)
            {
                return Json(new { success = false, message = "Đơn hàng không tồn tại!" });
            }

            // Kiểm tra sản phẩm tồn tại
            var sanPham = db.SanPham.Find(MaSP);
            if (sanPham == null)
            {
                return Json(new { success = false, message = "Sản phẩm không tồn tại!" });
            }

            // Kiểm tra tồn kho
            if (sanPham.SoLuongTon < SoLuong)
            {
                return Json(new { success = false, message = "Số lượng tồn kho không đủ! Còn " + sanPham.SoLuongTon + " sản phẩm." });
            }

            // Kiểm tra sản phẩm đã có trong đơn chưa
            var chiTietHienCo = db.ChiTietDonHang
                .FirstOrDefault(ct => ct.MaDon == MaDon && ct.MaSP == MaSP);

            if (chiTietHienCo != null)
            {
                // Cập nhật số lượng + trừ thêm tồn kho
                int soLuongThem = SoLuong;
                if (sanPham.SoLuongTon < soLuongThem)
                {
                    return Json(new { success = false, message = "Số lượng tồn kho không đủ! Còn " + sanPham.SoLuongTon + " sản phẩm." });
                }
                chiTietHienCo.SoLuong += soLuongThem;
                sanPham.SoLuongTon -= soLuongThem;
            }
            else
            {
                // Thêm mới chi tiết đơn hàng
                ChiTietDonHang chiTiet = new ChiTietDonHang
                {
                    MaDon = MaDon,
                    MaSP = MaSP,
                    SoLuong = SoLuong,
                    DonGia = sanPham.Gia ?? 0
                };
                db.ChiTietDonHang.Add(chiTiet);

                // Trừ tồn kho
                sanPham.SoLuongTon -= SoLuong;
            }

            db.SaveChanges();

            decimal tongTien = db.ChiTietDonHang
                .Where(ct => ct.MaDon == MaDon)
                .Sum(ct => (ct.SoLuong ?? 0) * (ct.DonGia ?? 0));

            return Json(new
            {
                success = true,
                message = "Thêm sản phẩm thành công!",
                tongTien = tongTien.ToString("N0")
            });
        }

        /// <summary>
        /// POST: /DonHang/XoaChiTiet
        /// Xóa sản phẩm khỏi đơn hàng + hoàn tồn kho.
        /// </summary>
        [HttpPost]
        public ActionResult XoaChiTiet(int MaCT)
        {
            if (!KiemTraDangNhap())
            {
                return Json(new { success = false, message = "Chưa đăng nhập!" });
            }

            ChiTietDonHang chiTiet = db.ChiTietDonHang
                .Include(ct => ct.SanPham)
                .FirstOrDefault(ct => ct.MaCT == MaCT);

            if (chiTiet == null)
            {
                return Json(new { success = false, message = "Chi tiết không tồn tại!" });
            }

            int maDon = chiTiet.MaDon ?? 0;

            // Hoàn tồn kho
            if (chiTiet.SanPham != null && chiTiet.SoLuong.HasValue)
            {
                chiTiet.SanPham.SoLuongTon += chiTiet.SoLuong;
            }

            db.ChiTietDonHang.Remove(chiTiet);
            db.SaveChanges();

            decimal tongTien = db.ChiTietDonHang
                .Where(ct => ct.MaDon == maDon)
                .Sum(ct => (ct.SoLuong ?? 0) * (ct.DonGia ?? 0));

            return Json(new
            {
                success = true,
                message = "Đã xóa sản phẩm!",
                tongTien = tongTien.ToString("N0")
            });
        }

        // =============================================
        // 7. CẬP NHẬT TRẠNG THÁI (AJAX)
        // =============================================

        /// <summary>
        /// POST: /DonHang/UpdateTrangThai
        /// Cập nhật trạng thái đơn hàng qua AJAX.
        /// </summary>
        [HttpPost]
        public ActionResult UpdateTrangThai(int MaDon, int MaTrangThai)
        {
            if (!KiemTraDangNhap())
            {
                return Json(new { success = false, message = "Chưa đăng nhập!" });
            }

            DonHang donHang = db.DonHang.Find(MaDon);
            if (donHang == null)
            {
                return Json(new { success = false, message = "Đơn hàng không tồn tại!" });
            }

            var trangThai = db.TrangThaiDonHang.Find(MaTrangThai);
            if (trangThai == null)
            {
                return Json(new { success = false, message = "Trạng thái không hợp lệ!" });
            }

            donHang.MaTrangThai = MaTrangThai;
            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Cập nhật trạng thái thành công!",
                tenTrangThai = trangThai.TenTrangThai
            });
        }

        // =============================================
        // 8. THANH TOÁN
        // =============================================

        /// <summary>
        /// POST: /DonHang/ThanhToan
        /// Thêm thanh toán cho đơn hàng.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThanhToan(int MaDon, decimal SoTien, string PhuongThuc, string TrangThaiThanhToan)
        {
            if (!KiemTraDangNhap())
            {
                return Json(new { success = false, message = "Chưa đăng nhập!" });
            }

            var donHang = db.DonHang.Find(MaDon);
            if (donHang == null)
            {
                return Json(new { success = false, message = "Đơn hàng không tồn tại!" });
            }

            ThanhToan thanhToan = new ThanhToan
            {
                MaDon = MaDon,
                NgayThanhToan = DateTime.Now,
                SoTien = SoTien,
                PhuongThuc = PhuongThuc,
                TrangThaiThanhToan = TrangThaiThanhToan
            };

            db.ThanhToan.Add(thanhToan);
            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Thanh toán thành công!",
                ngayThanhToan = thanhToan.NgayThanhToan.Value.ToString("dd/MM/yyyy HH:mm")
            });
        }

        // =============================================
        // DISPOSE - GIẢI PHÓNG TÀI NGUYÊN
        // =============================================

        /// <summary>
        /// Giải phóng kết nối database khi controller bị hủy.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    public class OrderPayload
    {
        public int MaKH { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public List<OrderDetailPayload> ChiTiets { get; set; }
    }

    public class OrderDetailPayload
    {
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
}