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
    public class SanPhamController : Controller
    {
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        private bool KiemTraDangNhap()
        {
            return Session["Username"] != null;
        }

        // GET: /SanPham/
        public ActionResult Index(string search, string loaiHang)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            var sanPhams = db.SanPham.AsQueryable();

            if (!string.IsNullOrWhiteSpace(loaiHang) && loaiHang != "all")
            {
                string tag = "[" + loaiHang + "]";
                sanPhams = sanPhams.Where(sp => sp.TenSP.StartsWith(tag));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                sanPhams = sanPhams.Where(sp => sp.TenSP.Contains(search));
            }

            sanPhams = sanPhams.OrderBy(sp => sp.TenSP);
            var list = sanPhams.ToList();

            // Lấy danh sách loại hàng từ việc parse TenSP
            var dbLoaiHangs = db.SanPham.Select(sp => sp.TenSP).ToList()
                .Where(t => t != null && t.StartsWith("[") && t.Contains("]"))
                .Select(t => t.Substring(1, t.IndexOf("]") - 1))
                .Distinct()
                .OrderBy(l => l)
                .ToList();
            
            ViewBag.LoaiHangList = dbLoaiHangs;

            return View(list);
        }

        // GET: /SanPham/Create
        [HttpGet]
        public ActionResult Create()
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.LoaiHangOptions = SanPhamViewModel.LayDanhSachLoaiHang();
            return View();
        }

        // POST: /SanPham/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanPhamViewModel vm)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (ModelState.IsValid)
            {
                SanPham sp = new SanPham
                {
                    TenSP = $"[{vm.LoaiHang}] {vm.TenSP}",
                    Gia = vm.Gia,
                    SoLuongTon = vm.SoLuongTon
                };
                db.SanPham.Add(sp);
                db.SaveChanges();
                TempData["ThongBao"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.LoaiHangOptions = SanPhamViewModel.LayDanhSachLoaiHang(vm.LoaiHang);
            return View(vm);
        }

        // GET: /SanPham/Edit/5
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            SanPham sp = db.SanPham.Find(id);
            if (sp == null)
            {
                return HttpNotFound();
            }

            string actualTen = sp.TenSP;
            string actualLoai = "";
            if (!string.IsNullOrEmpty(sp.TenSP) && sp.TenSP.StartsWith("[") && sp.TenSP.Contains("]"))
            {
                int endBracket = sp.TenSP.IndexOf("]");
                actualLoai = sp.TenSP.Substring(1, endBracket - 1);
                actualTen = sp.TenSP.Substring(endBracket + 1).Trim();
            }

            SanPhamViewModel vm = new SanPhamViewModel
            {
                MaSP = sp.MaSP,
                TenSP = actualTen,
                LoaiHang = actualLoai,
                Gia = sp.Gia,
                SoLuongTon = sp.SoLuongTon
            };

            ViewBag.LoaiHangOptions = SanPhamViewModel.LayDanhSachLoaiHang(vm.LoaiHang);
            return View(vm);
        }

        // POST: /SanPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPhamViewModel vm)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            if (ModelState.IsValid)
            {
                SanPham sp = db.SanPham.Find(vm.MaSP);
                if (sp == null)
                {
                    return HttpNotFound();
                }

                sp.TenSP = $"[{vm.LoaiHang}] {vm.TenSP}";
                sp.Gia = vm.Gia;
                sp.SoLuongTon = vm.SoLuongTon;

                db.SaveChanges();
                TempData["ThongBao"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.LoaiHangOptions = SanPhamViewModel.LayDanhSachLoaiHang(vm.LoaiHang);
            return View(vm);
        }

        // GET: /SanPham/Delete/5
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

            SanPham sanPham = db.SanPham.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
        }

        // POST: /SanPham/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int MaSP)
        {
            if (!KiemTraDangNhap())
            {
                return RedirectToAction("Index", "Login");
            }

            SanPham sanPham = db.SanPham.Find(MaSP);
            if (sanPham != null)
            {
                // Kiểm tra có trong chi tiết đơn hàng không
                var coChiTiet = db.ChiTietDonHang.Any(ct => ct.MaSP == MaSP);
                if (coChiTiet)
                {
                    TempData["Loi"] = "Sản phẩm đang có trong đơn hàng, không thể xóa!";
                    return RedirectToAction("Delete", new { id = MaSP });
                }

                db.SanPham.Remove(sanPham);
                db.SaveChanges();
                TempData["ThongBao"] = "Xóa sản phẩm thành công!";
            }
            return RedirectToAction("Index");
        }

        // GET: /SanPham/Details/5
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

            SanPham sanPham = db.SanPham.Find(id);
            if (sanPham == null)
            {
                return HttpNotFound();
            }
            return View(sanPham);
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
