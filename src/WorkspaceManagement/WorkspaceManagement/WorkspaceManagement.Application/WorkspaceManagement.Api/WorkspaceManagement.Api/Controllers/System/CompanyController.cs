using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ApiBaseController
    {
        private readonly   ICompanyService companyService;
        private readonly  IDepartmentService departmentService;
        private readonly IRoleMenuService _roleMenuService;
        private readonly IUserService _userService;
        public CompanyController(ICompanyService companyService, IDepartmentService departmentService, IRoleMenuService roleMenuService, IUserService userService)
        {
            this.companyService = companyService;
            this.departmentService = departmentService;
            _roleMenuService = roleMenuService;
            _userService = userService;
        }

        [HttpGet(nameof(GetCompanys))]
        public async Task<IActionResult> GetCompanys([FromQuery] BaseQuery query)
        {
            return Success(await companyService.GetPageCompanysAsync(query));
        }

        [HttpGet(nameof(GetAll))]
        public async Task<IActionResult> GetAll()
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var users = _userService.GetById(userId);
            var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);
            var companys = companyService.GetAll();
            if (userPermissions.FirstOrDefault(item => item.MenuId == 1904) != null)
            {
                return Success(companys);
            }
            return Success(companys.Where(item=>item.Id==users.CompanyId));

        }
        [HttpGet($"{nameof(GetById)}/{{id}}")]
        public async Task<IActionResult> GetById(int id)
        {
            var dep = companyService.GetById(id);
            if (dep != null)
            {
                return Success(dep);
            }
            return Fail("未获取到数据");
        }
   
        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] CompanyEntity company)
        {
            var department = companyService.Create(company);
            return Success(department);
        }

    
        [HttpPost(nameof(Delete))]
        public async Task<IActionResult> Delete([FromBody] int id)
        {
            companyService.Delete(new CompanyEntity { Id = id });
            return Success();
        }
      
        [HttpPost(nameof(Update))]
        public async Task<IActionResult> Update([FromBody] CompanyEntity dept)
        {
            var department = companyService.Update(dept);
            return Success(department);
        }

   
        [HttpGet(nameof(GetCompanyDepartments))]
        public async Task<IActionResult> GetCompanyDepartments()
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var users = _userService.GetById(userId);
            var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);


            var allCompanies = companyService.GetAll();
            var departments = departmentService.GetAll();
            if (userPermissions.FirstOrDefault(item=>item.MenuId==1904)==null)
            {
                allCompanies = allCompanies.Where(item => item.Id == users.CompanyId);
            }
            List<CompanyDepartments> companyDepartments = new List<CompanyDepartments>();
            foreach (var company in allCompanies)
            {
                var companyDepartment = new CompanyDepartments
                {
                    Company = company,
                    Departments = departments.Where(d => d.CompanyId == company.Id).ToList()
                };
                companyDepartments.Add(companyDepartment);
            }
            var rst = companyDepartments.Select(a => new { label = a.Company.CompanyName, value = a.Company.Id, children = a.Departments.Select(dep => new { label = dep.DepartmentName, value = dep.Id }) });
            return Success(rst);
        }


        [HttpGet(nameof(GetMyCompanys))]
        public async Task<IActionResult> GetMyCompanys()
        {
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var users = _userService.GetById(userId);
            var userPermissions = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(users.RoleId);

            var allCompanies = companyService.GetAll();
         
            if (userPermissions.FirstOrDefault(item => item.MenuId == 1904) == null)
            {
                allCompanies = allCompanies.Where(item => item.Id == users.CompanyId);
            }
            return Success(allCompanies);
        }
    }
}
