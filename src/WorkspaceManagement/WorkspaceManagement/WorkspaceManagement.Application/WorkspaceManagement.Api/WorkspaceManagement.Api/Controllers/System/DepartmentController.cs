using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController : ApiBaseController
    {
        private readonly IDepartmentService _departmentService;
        private readonly IUserService _userService;
        private readonly IRoleMenuService _roleMenuService;

        public DepartmentController(IDepartmentService departmentService, IUserService userService, IRoleMenuService roleMenuService)
        {
            this._departmentService = departmentService;
            _userService = userService;
            _roleMenuService = roleMenuService;
        }
        [HttpGet(nameof(GetDepartment))]
        public async Task<IActionResult> GetDepartment([FromQuery]BaseQuery query)
        {
            return Success(await _departmentService.GetPageDepartmentsAsync(query));
        }

        [HttpGet(nameof(GetAll))]
        public async  Task<IActionResult> GetAll()
        {
            var depts = _departmentService.GetAll();
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var user = _userService.GetById(userId);
            var roles = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(user.RoleId);
            if (roles.Select(item=>item.MenuId).Contains(1904))
            {
                return Success(depts);
            }
            else
            {
                var userDepts = depts.Where(item => item.CompanyId == user.CompanyId);
                return Success(userDepts);
            }
            
        }
        [HttpGet($"{nameof(GetDept)}/{{id}}")]
        public async Task<IActionResult> GetDept(int id)
        {
            var dep =  _departmentService.GetById(id);
            if (dep!=null)
            {
                return Success(dep);
            }
            return Fail("未获取到数据");
        }
        [WorkspacePermission(401)]
        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] DepartmentEntity dept)
        {
            var department = _departmentService.Create(dept);
            return Success(department);
        }

        [WorkspacePermission(403)]
        [HttpPost(nameof(Delete))]
        public async Task< IActionResult> Delete([FromBody] int id)
        {
            var users=await _userService.GetUsersByDeptIdAsync(id);
            if (users!=null && users.Count()>0)
            {
                return Fail("该部门下面有员工信息,不能删除");
            }
             _departmentService.Delete(new DepartmentEntity { Id= id });
            return Success();
        }
        [WorkspacePermission(402)]
        [HttpPost(nameof(Update))]
        public async Task<IActionResult> Update([FromBody] DepartmentEntity dept)
        {
            var department = _departmentService.Update(dept);
            return Success(department);
        }

        [HttpGet(nameof(GetDepartmentUsers))]
        public async Task<IActionResult> GetDepartmentUsers()
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var user= _userService.GetById(userId);
            var rolePermissions= await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(user.RoleId);
            if (rolePermissions.FirstOrDefault(a=>a.MenuId==1904)!=null)
            {
                var data = await _departmentService.GetDepartmentUserDtos(0);
                return Success(data);
            }
            else
            {
                var data = await _departmentService.GetDepartmentUserDtos((int)user.CompanyId);
                return Success(data);
            }
         
        }

        [HttpGet(nameof(GetDepartmentManagers))]
        public async Task<IActionResult> GetDepartmentManagers()
        {
            var data = await _departmentService.GetDepartmentManagers();
            return Success(data);
        }

        [HttpGet($"{nameof(GetCompanyDepts)}/{{companyId}}")]
        public async Task<IActionResult> GetCompanyDepts(int companyId)
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var users =   _userService.GetById(userId);
            var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);
            var data = _departmentService.GetAll();
            if (userPermissions.FirstOrDefault(item=>item.MenuId==1904)!=null)
            {
                var rst = data.Where(item => item.CompanyId == companyId).ToList();
                return Success(rst);
            }
            return   Success(  data.Where(item => item.CompanyId == users.CompanyId).ToList());

        }
    }
}
