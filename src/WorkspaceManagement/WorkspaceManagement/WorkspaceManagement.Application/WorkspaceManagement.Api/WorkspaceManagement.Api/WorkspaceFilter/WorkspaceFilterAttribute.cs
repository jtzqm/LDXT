using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Reflection;
using WorkspaceManagement.Models;

namespace WorkspaceManagement.Api.WorkspaceFilter
{
    public class WorkspaceFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var action = context.ActionDescriptor as ControllerActionDescriptor;
            if (action == null)
            {
                base.OnActionExecuting(context);
                return;
            }

            var allowAnonymous = action.MethodInfo.GetCustomAttribute<AllowAnonymousAttribute>();
            if (allowAnonymous != null)
            {
                base.OnActionExecuting(context);
                return;
            }

            var permission = action.MethodInfo.GetCustomAttribute<WorkspacePermissionAttribute>();
            if (permission == null)
            {
                base.OnActionExecuting(context);
                return;
            }

            // 旧版本 token 可能没有 funcs 声明，空值按“无权限”处理而不是抛 NullReferenceException
            var funcs = context.HttpContext.User?.Claims.FirstOrDefault(item => item.Type == "funcs")?.Value;
            bool hasPermission = !string.IsNullOrEmpty(funcs)
                && funcs.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Any(a => a.Trim() == permission.PermissionId.ToString());

            if (!hasPermission)
            {
                context.Result = new ObjectResult(new ApiResult() { Code = 403, Data = null, Messages = "权限不足,无法访问" });
            }

            base.OnActionExecuting(context);
        }
    }
}
