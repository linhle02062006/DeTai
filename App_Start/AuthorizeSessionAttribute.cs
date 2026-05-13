using System.Web.Mvc;
using System.Web.Routing;

namespace QuanLyDonHang
{
    /// <summary>
    /// [FIX H-01 + M-04] Global authentication filter.
    /// Thay thế KiemTraDangNhap() lặp lại ở mọi controller.
    /// Tự động redirect về Login nếu chưa đăng nhập.
    /// LoginController được bỏ qua (AllowAnonymous).
    /// </summary>
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Bỏ qua nếu action/controller có [AllowAnonymous]
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) ||
                filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                return;
            }

            if (filterContext.HttpContext.Session["Username"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary
                    {
                        { "controller", "Login" },
                        { "action", "Index" }
                    });
            }
        }
    }
}
