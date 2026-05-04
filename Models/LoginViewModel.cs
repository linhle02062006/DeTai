using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QuanLyDonHang.Models
{
    /// <summary>
    /// ViewModel dùng cho chức năng đăng nhập hệ thống.
    /// Chứa các thuộc tính cần thiết cho form đăng nhập kèm validation.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Tên đăng nhập của người dùng
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; }

        /// <summary>
        /// Mật khẩu đăng nhập
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        /// <summary>
        /// Tùy chọn ghi nhớ đăng nhập
        /// </summary>
        [Display(Name = "Ghi nhớ đăng nhập")]
        public bool RememberMe { get; set; }
    }
}