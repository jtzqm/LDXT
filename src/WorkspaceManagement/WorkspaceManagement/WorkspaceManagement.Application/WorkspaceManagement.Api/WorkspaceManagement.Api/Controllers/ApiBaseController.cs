using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models;

namespace WorkspaceManagement.Api.Controllers
{
    [WorkspaceFilter]
    [Authorize]
    public class ApiBaseController : ControllerBase
    {
        [NonAction]
        internal IActionResult Success(object data = null)
        {
            return Ok(new ApiResult()
            {
                Data = data,
                Messages = "success",
                Code = 200
            });
        }

        [NonAction]
        internal IActionResult Fail(string message,int code=500)
        {
            return Ok(new ApiResult()
            {
                Data = null,
                Messages = message,
                Code = code 
            });
        }
    }
}
