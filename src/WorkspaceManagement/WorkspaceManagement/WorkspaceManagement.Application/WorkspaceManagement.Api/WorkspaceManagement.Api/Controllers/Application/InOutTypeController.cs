using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class InOutTypeController : ApiBaseController  
    {
         private readonly IInOutTypeService  inOutTypeService;

        public InOutTypeController(IInOutTypeService inOutTypeService)
        {
            this.inOutTypeService = inOutTypeService;
        }
        [HttpGet(nameof(GetAll))]
        public IActionResult GetAll()
        {
            return Success(inOutTypeService.GetAll());
        }
    }
}
