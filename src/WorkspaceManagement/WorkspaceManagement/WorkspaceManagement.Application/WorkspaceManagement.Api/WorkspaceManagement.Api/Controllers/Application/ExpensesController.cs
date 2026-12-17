using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpensesController : ApiBaseController  
    {
        private readonly IExpensesService _expensesService;
        private readonly IUserService _userService;
        private readonly IRoleMenuService _roleMenuService;
        public ExpensesController(IExpensesService expensesService, IUserService userService, IRoleMenuService roleMenuService)
        {
            _expensesService = expensesService;
            _userService = userService;
            _roleMenuService = roleMenuService;
        }
        [HttpGet(nameof(GetList))]
        public  async  Task<IActionResult> GetList([FromQuery]ExpensesQuery query)
        {
            if ( query.CompanyIds == null )
            {
                var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
                var userId = Guid.Parse(userIdstring);
                var users = _userService.GetById(userId);
                var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);
                if (userPermissions.FirstOrDefault(item => item.MenuId == 1904) != null)
                {
                    query.CompanyIds= null;
                }
                else
                {
                    query.CompanyIds = new List<int> { (int)users.CompanyId };
                }
            }
            return Success(await _expensesService.GetExpensesAsync(query));
        }
        [HttpGet($"{nameof(GetById)}/{{id}}")]  
        public IActionResult GetById(int id)
        {
            var data = _expensesService.GetById(id);
            return Success(data);
        }



        [HttpPost(nameof(Create))]
        public   IActionResult Create([FromBody] ExpensesEntity entity)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            entity.CreateUserId = userId;
            entity.CreateTime = DateTime.Now;
            _expensesService.Create(entity);
           return Success();
        }

        [HttpPost(nameof(Update))]
        public IActionResult Update([FromBody] ExpensesEntity entity)
        {
            _expensesService.Update(entity);
            return Success();
        }
        [HttpPost(nameof(DeleteExp))]
        public IActionResult DeleteExp([FromBody]int  id  )
        {
             var  entity=   _expensesService.GetById(id);
            _expensesService.Delete(entity);
            return Success();
        }

    }
}
