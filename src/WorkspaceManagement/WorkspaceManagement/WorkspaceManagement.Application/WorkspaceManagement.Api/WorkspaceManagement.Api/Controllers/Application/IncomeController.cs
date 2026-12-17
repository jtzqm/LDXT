using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncomeController :ApiBaseController  
    {
        private readonly IIncomeService _incomeService;
        private readonly IUserService _userService;
        private readonly IRoleMenuService _roleMenuService;

        public IncomeController(IIncomeService incomeService, IUserService userService, IRoleMenuService roleMenuService)
        {
            _incomeService = incomeService;
            _userService = userService;
            _roleMenuService = roleMenuService;
        }

        [HttpGet(nameof(GetList))]
        public async Task<IActionResult> GetList([FromQuery] IncomeQuery query)
        {
            if (query.CompanyIds == null)
            {
                var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
                var userId = Guid.Parse(userIdstring);
                var users = _userService.GetById(userId);
                var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);
                if (userPermissions.FirstOrDefault(item => item.MenuId == 1904) != null)
                {
                    query.CompanyIds = null;
                }
                else
                {
                    query.CompanyIds = new List<int> { (int)users.CompanyId };
                }
            }
            return Success(await _incomeService.GetIncomesAsync(query));
        }
        [HttpGet($"{nameof(GetById)}/{{id}}")]
        public IActionResult GetById(int id)
        {
            var data = _incomeService.GetById(id);
            return Success(data);
        }



        [HttpPost(nameof(Create))]
        public IActionResult Create([FromBody] IncomeEntity entity)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            entity.CreateUserId = userId;
            entity.CreateTime = DateTime.Now;
            _incomeService.Create(entity);
            return Success();
        }

        [HttpPost(nameof(Update))]
        public IActionResult Update([FromBody] IncomeEntity entity)
        {
            _incomeService.Update(entity);
            return Success();
        }
        [HttpPost(nameof(Deleteitem))]
        public IActionResult Deleteitem([FromBody] int id)
        {
            var entity = _incomeService.GetById(id);
            _incomeService.Delete(entity);
            return Success();
        }
    }
}
