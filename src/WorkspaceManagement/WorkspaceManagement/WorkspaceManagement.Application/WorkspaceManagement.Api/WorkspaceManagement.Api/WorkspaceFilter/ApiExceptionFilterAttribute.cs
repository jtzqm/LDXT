using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models;
using WorkspaceManagement.Api.Tools;
using WorkspaceManagement.Common;

namespace WorkspaceManagement.Api.WorkspaceFilter
{
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            Log.WriteMsg(context.Exception);
            context.HttpContext.Response.StatusCode = 200;
            var apiRst = new ApiResult() { Code = 500, Data = null, Messages = "服务器异常" };
            context.Result = new OkObjectResult(apiRst);
            context.ExceptionHandled = true;
        }
        public override Task OnExceptionAsync(ExceptionContext context)
        {
            OnException(context);
            return Task.CompletedTask;
        }

    }
}
