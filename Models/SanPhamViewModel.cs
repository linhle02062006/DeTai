using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace QuanLyDonHang.Models
{
    /// <summary>
    /// ViewModel dùng cho thêm / chỉnh sửa sản phẩm.
    /// LoaiHang lưu trực tiếp vào cột LoaiHang trong bảng SanPham (NVARCHAR).
    /// KHÔNG thay đổi model gốc, không ảnh hưởng DB.
    /// </summary>
    public class SanPhamViewModel
    {
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [Display(Name = "Tên sản phẩm")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Loại hàng không được để trống!")]
        [Display(Name = "Loại hàng")]
        public string LoaiHang { get; set; }

        [Required(ErrorMessage = "Giá không được để trống!")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0!")]
        [Display(Name = "Giá bán")]
        public decimal? Gia { get; set; }

        [Required(ErrorMessage = "Số lượng tồn không được để trống!")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn không được âm!")]
        [Display(Name = "Số lượng tồn")]
        public int? SoLuongTon { get; set; }

        /// <summary>
        /// Danh sách loại hàng cố định (hardcoded).
        /// Dùng cho dropdown, không cần bảng LoaiHang riêng.
        /// </summary>
        public static IEnumerable<SelectListItem> LayDanhSachLoaiHang(string selected = null)
        {
            var items = new List<SelectListItem>
            {
                new SelectListItem { Value = "Đồ uống", Text = "Đồ uống" },
                new SelectListItem { Value = "Đồ ăn", Text = "Đồ ăn" },
                new SelectListItem { Value = "Thời trang", Text = "Thời trang" },
                new SelectListItem { Value = "Điện tử", Text = "Điện tử" },
                new SelectListItem { Value = "Gia dụng", Text = "Gia dụng" },
                new SelectListItem { Value = "Khác", Text = "Khác" }
            };

            if (!string.IsNullOrEmpty(selected))
            {
                foreach (var item in items)
                {
                    if (item.Value == selected) item.Selected = true;
                }
            }

            return items;
        }
    }
}
