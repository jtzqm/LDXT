using Microsoft.AspNetCore.Http;

namespace WorkspaceManagement.Service
{
    public  static class HttpExt
    {
        public static Guid GetUserId(this HttpContext httpContext)
        {
            var userIdstring = httpContext.User.Claims.FirstOrDefault(item => item.Type == "userId")?.Value;
            if (string.IsNullOrEmpty(userIdstring) || !Guid.TryParse(userIdstring, out var userId))
            {
                return Guid.Empty;
            }
            return userId;
        }

        public static int GetCompanyId(this HttpContext httpContext)
        {
            var companyId = httpContext.User.Claims.FirstOrDefault(item => item.Type == "companyId")?.Value;
            if (string.IsNullOrEmpty(companyId) || !int.TryParse(companyId, out var result))
            {
                return 0;
            }
            return result;
        }

        public static bool  HasCompanyAllPermission(this HttpContext httpContext)
        {
            var funcstr = httpContext.User.Claims.FirstOrDefault(item => item.Type == "funcs")?.Value;
            if (string.IsNullOrEmpty(funcstr))
            {
                return false;
            }
            var funcs = funcstr.Split(',');
            if (funcs.FirstOrDefault(a => a.Equals("1904")) != null)
            {
                return true;
            }
            return false;
        }
    }
}
