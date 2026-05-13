using System;
using System.Web;

namespace QuanLyDonHang.Models
{
    /// <summary>
    /// ViewModel chứa thông tin thanh toán QR VietQR.
    /// Dùng để truyền dữ liệu từ Controller sang View hiển thị mã QR chuyển khoản.
    /// </summary>
    public class OrderPaymentViewModel
    {
        // ===== THÔNG TIN NGÂN HÀNG =====
        /// <summary>MB BANK</summary>
        public string TenNganHang { get; set; }

        /// <summary>Mã BIN ngân hàng theo VietQR (VD: MB, VCB, TCB...)</summary>
        public string MaNganHang { get; set; }

        /// <summary>Số tài khoản ngân hàng</summary>
        public string SoTaiKhoan { get; set; }

        /// <summary>Tên chủ tài khoản</summary>
        public string ChuTaiKhoan { get; set; }

        // ===== THÔNG TIN ĐƠN HÀNG =====
        /// <summary>Mã đơn hàng</summary>
        public int MaDon { get; set; }

        /// <summary>Số tiền thanh toán (VNĐ)</summary>
        public decimal SoTien { get; set; }

        /// <summary>Nội dung chuyển khoản</summary>
        public string NoiDung { get; set; }

        /// <summary>Tên khách hàng</summary>
        public string TenKhachHang { get; set; }

        /// <summary>Thời gian tạo QR</summary>
        public DateTime ThoiGianTao { get; set; }

        /// <summary>Thời gian hết hạn QR (mặc định 5 phút)</summary>
        public DateTime ThoiGianHetHan { get; set; }

        // ===== COMPUTED PROPERTIES =====

        /// <summary>
        /// Tự động tạo URL ảnh QR VietQR dạng compact2.
        /// Format: https://img.vietqr.io/image/{BANK_ID}-{ACCOUNT_NO}-compact2.jpg?amount={AMOUNT}&addInfo={DESCRIPTION}&accountName={ACCOUNT_NAME}
        /// </summary>
        public string QRImageUrl
        {
            get
            {
                string bankId = MaNganHang ?? "MB";
                string accountNo = SoTaiKhoan ?? "";
                string template = "compact2";

                string url = $"https://img.vietqr.io/image/{bankId}-{accountNo}-{template}.png";

                // Thêm query parameters
                var queryParams = new System.Collections.Generic.List<string>();

                if (SoTien > 0)
                    queryParams.Add($"amount={SoTien:0}");

                if (!string.IsNullOrEmpty(NoiDung))
                    queryParams.Add($"addInfo={HttpUtility.UrlEncode(NoiDung)}");

                if (!string.IsNullOrEmpty(ChuTaiKhoan))
                    queryParams.Add($"accountName={HttpUtility.UrlEncode(ChuTaiKhoan)}");

                if (queryParams.Count > 0)
                    url += "?" + string.Join("&", queryParams);

                return url;
            }
        }

        /// <summary>Số tiền hiển thị dạng chuỗi có format (VD: 150,000)</summary>
        public string SoTienHienThi
        {
            get { return SoTien.ToString("N0"); }
        }
    }
}
