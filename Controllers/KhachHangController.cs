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
    /// [FIX M-04] Đã xóa KiemTraDangNhap() — AuthorizeSessionAttribute global xử lý.
    /// </summary>
    public class KhachHangController : Controller
    {
        private QuanLyDonHangEntities db = new QuanLyDonHangEntities();

        // GET: /KhachHang/
        public ActionResult Index(string search)
        {

            var khachHangs = db.KhachHang.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                khachHangs = khachHangs.Where(kh =>
                    kh.TenKH.Contains(search) ||
                    (kh.DienThoai != null && kh.DienThoai.Contains(search)) ||
                    (kh.DiaChi != null && kh.DiaChi.Contains(search)));
            }

            khachHangs = khachHangs.OrderBy(kh => kh.TenKH);

            if (Request.IsAjaxRequest())
            {
                return PartialView("_KhachHangList", khachHangs.ToList());
            }

            return View(khachHangs.ToList());
        }

        // GET: /KhachHang/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: /KhachHang/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TenKH,DienThoai,DiaChi")] KhachHang khachHang)
        {

            if (string.IsNullOrWhiteSpace(khachHang.TenKH))
            {
                ModelState.AddModelError("TenKH", "Tên khách hàng không được để trống!");
            }

            if (ModelState.IsValid)
            {
                db.KhachHang.Add(khachHang);
                db.SaveChanges();
                TempData["ThongBao"] = "Thêm khách hàng thành công!";
                return RedirectToAction("Index");
            }

            return View(khachHang);
        }

        // GET: /KhachHang/Edit/5
        [HttpGet]
        public ActionResult Edit(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            KhachHang khachHang = db.KhachHang.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }
            return View(khachHang);
        }

        // POST: /KhachHang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaKH,TenKH,DienThoai,DiaChi")] KhachHang khachHang)
        {

            if (string.IsNullOrWhiteSpace(khachHang.TenKH))
            {
                ModelState.AddModelError("TenKH", "Tên khách hàng không được để trống!");
            }

            if (ModelState.IsValid)
            {
                db.Entry(khachHang).State = EntityState.Modified;
                db.SaveChanges();
                TempData["ThongBao"] = "Cập nhật khách hàng thành công!";
                return RedirectToAction("Index");
            }
            return View(khachHang);
        }

        // GET: /KhachHang/Delete/5
        [HttpGet]
        public ActionResult Delete(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            KhachHang khachHang = db.KhachHang.Find(id);
            if (khachHang == null)
            {
                return HttpNotFound();
            }
            return View(khachHang);
        }

        // POST: /KhachHang/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int MaKH)
        {

            KhachHang khachHang = db.KhachHang.Find(MaKH);
            if (khachHang != null)
            {
                // Kiểm tra có đơn hàng không
                var coDonHang = db.DonHang.Any(d => d.MaKH == MaKH);
                if (coDonHang)
                {
                    TempData["Loi"] = "Khách hàng đang có đơn hàng, không thể xóa!";
                    return RedirectToAction("Delete", new { id = MaKH });
                }

                db.KhachHang.Remove(khachHang);
                db.SaveChanges();
                TempData["ThongBao"] = "Xóa khách hàng thành công!";
            }
            return RedirectToAction("Index");
        }

        // GET: /KhachHang/Details/5
        public ActionResult Details(int? id)
        {

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            KhachHang khachHang = db.KhachHang
                .Include(kh => kh.DonHang)
                .FirstOrDefault(kh => kh.MaKH == id);

            if (khachHang == null)
            {
                return HttpNotFound();
            }
            return View(khachHang);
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
