using System.Configuration;

namespace QuanLyDonHang
{
    /// <summary>
    /// [FIX H-05] Tập trung thông tin ngân hàng VietQR.
    /// Thay vì hardcode ở nhiều nơi (Controller, View, JS),
    /// tất cả lấy từ đây. Có thể chuyển sang Web.config sau.
    /// </summary>
    public static class BankConfig
    {
        /// <summary>Tên ngân hàng hiển thị</summary>
        public static string TenNganHang => "MB Bank";

        /// <summary>Mã ngân hàng VietQR (BIN/shortname)</summary>
        public static string MaNganHang => "MB";

        /// <summary>Số tài khoản</summary>
        public static string SoTaiKhoan => "000011176666";

        /// <summary>Tên chủ tài khoản</summary>
        public static string ChuTaiKhoan => "LE HOAI LINH";
    }
}
