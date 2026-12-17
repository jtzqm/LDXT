using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Interfaces.Applicaton;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ApiBaseController
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet(nameof(GetAll))]
        public async Task<IActionResult> GetAll()
        {
            var rst =  _customerService.GetAll();
            return Success(rst);
        }

        [HttpGet(nameof(GetCustomers))]
        public async Task<IActionResult> GetCustomers([FromQuery] CustomerQuery query)
        {
            var rst = await _customerService.GetPageCustomersAsync(query);
            return Success(rst);
        }

        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] CustomerEntity dept)
        {
            var department = _customerService.Create(dept);
            return Success(department);
        }

        [HttpPost(nameof(Delete))]
        public async Task<IActionResult> Delete([FromBody] Guid[] ids)
        {
            foreach (var item in ids)
            {
                var customer = _customerService.GetById(item);
                _customerService.Delete(customer);
            }
            return Success();
        }

        [HttpPost(nameof(Update))]
        public async Task<IActionResult> Update([FromBody] CustomerEntity data)
        {
            var department = _customerService.Update(data);
            return Success(department);
        }
        [HttpGet($"{nameof(GetCustomer)}/{{id}}")]
        public async Task<IActionResult> GetCustomer(Guid id)
        {
            var dep = _customerService.GetById(id);
            if (dep != null)
            {
                return Success(dep);
            }
            return Fail("未获取到数据");
        }
    }
}
