using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace KHOTEL.Filter
{
    public class RoleAuthorizeAttribute : TypeFilterAttribute
    {
        public RoleAuthorizeAttribute(string role) : base(typeof(RoleAuthorizeFilter))
        {
            Arguments = new object[] { role };
        }

        private class RoleAuthorizeFilter : IAuthorizationFilter
        {
            private readonly string _role;

            public RoleAuthorizeFilter(string role)
            {
                _role = role;
            }

            public void OnAuthorization(AuthorizationFilterContext context)
            {
                var session = context.HttpContext.Session;
                var userRole = session.GetString("VaiTro");

                
                if (string.IsNullOrEmpty(userRole))
                {
                    context.Result = new RedirectToActionResult("DangNhap", "Access", null);
                    return;
                }

                
                if (userRole != _role)
                {
                    context.Result = new RedirectToActionResult("DangNhap", "Access", null);
                }
            }
        }
    }
}
