using System.Web;
using System.Web.Mvc;

namespace QuanLyDonHang
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            // [FIX H-01] Global auth filter — mọi action đều yêu cầu đăng nhập
            // LoginController cần thêm [AllowAnonymous] để bỏ qua
            filters.Add(new AuthorizeSessionAttribute());
        }
    }
}
