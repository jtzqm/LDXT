using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.Applicaton;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartnerController : ApiBaseController
    {
        private readonly IPartnerService _partnerService;
        public PartnerController(IPartnerService partnerService)
        {
            _partnerService = partnerService;
        }
        
        [HttpGet(nameof(GetAll))]
        public async Task<IActionResult> GetAll()
        {
            var data =   _partnerService.GetAll();
            return Success(data);
        }


        [HttpGet(nameof(GetPartners))]
        public async Task<IActionResult> GetPartners([FromQuery]PartnerListQuery query)
        {
          var data=await  _partnerService.GetPagePartnersAsync(query);
            return Success(data);
        }

        [HttpGet($"{nameof(GetById)}/{{id}}")]
        public   IActionResult GetById(Guid  id)
        {
            var data =   _partnerService.GetById(id);
            return Success(data);
        }

        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] PartnerEntity data)
        {
            data.Id= Guid.NewGuid();
            data.CreateTime= DateTime.Now;
            _partnerService.Create(data);
            return Success();
        }

        [HttpPost(nameof(Delete))]
        public async Task<IActionResult> Delete([FromBody] Guid[] ids)
        {
            foreach (var item in ids)
            {
                var customer = _partnerService.GetById(item);
                _partnerService.Delete(customer);
            }
            return Success();
        }

        [HttpPost(nameof(Update))]
        public async Task<IActionResult> Update([FromBody] PartnerEntity data)
        {
            var department = _partnerService.Update(data);
            return Success(department);
        }
    }
}
