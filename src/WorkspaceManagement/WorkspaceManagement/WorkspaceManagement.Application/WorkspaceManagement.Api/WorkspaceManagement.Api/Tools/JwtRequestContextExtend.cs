using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Net.Http.Headers;

namespace WorkspaceManagement.Api.Tools
{
    public static class JwtRequestContextExtend
    {
        public static bool IsAjaxRequest(this ForbiddenContext context)
        {
            var isajax = string.Equals(context.Request.Query[HeaderNames.XRequestedWith], "XMLHttpRequest", StringComparison.Ordinal) ||
string.Equals(context.Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.Ordinal);
            return isajax;
        }

        public static bool IsAjaxRequest(this JwtBearerChallengeContext context)
        {
            var isajax = string.Equals(context.Request.Query[HeaderNames.XRequestedWith], "XMLHttpRequest", StringComparison.Ordinal) ||
string.Equals(context.Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.Ordinal);
            return isajax;
        }

        public static bool IsAjaxRequest(this AuthenticationFailedContext context)
        {
            var isajax = string.Equals(context.Request.Query[HeaderNames.XRequestedWith], "XMLHttpRequest", StringComparison.Ordinal) ||
string.Equals(context.Request.Headers.XRequestedWith, "XMLHttpRequest", StringComparison.Ordinal);
            return isajax;
        }
    }
}
