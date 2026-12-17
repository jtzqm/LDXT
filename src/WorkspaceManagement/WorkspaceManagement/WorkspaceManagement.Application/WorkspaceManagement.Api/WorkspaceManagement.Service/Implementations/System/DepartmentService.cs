using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class DepartmentService : BaseService<DepartmentEntity>, IDepartmentService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IUserRepository _userRepository;
        public DepartmentService(IDepartmentRepository departmentRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor) : base(departmentRepository)
        {
            _departmentRepository = departmentRepository;
            _userRepository = userRepository;
            this.httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<DepartmentUserDto>> GetDepartmentManagers()
        {
            var userDtos = new List<DepartmentUserDto>();
        
            var depts = _departmentRepository.GetAll();
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                var companyId = httpContextAccessor.HttpContext.GetCompanyId();
                depts= depts.Where(item => item.CompanyId == companyId);
            }
            foreach (var item in depts)
            {
                if (item.MangerUserId!=null && item.MangerUserId!=Guid.Empty)
                {
                    var manager =  _userRepository.GetById(item.MangerUserId);
                    if (manager == null)
                    {
                        // 部门经理用户记录不存在时跳过，避免空引用导致接口 500
                        continue;
                    }
                    var dto = new DepartmentUserDto() { DeptId = item.Id, DeptName = item.DepartmentName, Users = new List<DetpUser>() };
                     dto.Users.Add(new DetpUser() { UserCode = manager.UserCode, UserId = manager.Id, UserName = manager.UserName });
                    userDtos.Add(dto);
                }
            }
            //查询无部门用户
            //var nodeptUsers = await _userRepository.GetUsersByDeptIdAsync(0);
            //var nodUsers = new DepartmentUserDto() { DeptId = 0, DeptName = "无部门人员清单", Users = new List<DetpUser>() };
            //foreach (var u in nodeptUsers)
            //{
            //    if (!u.UserCode.Equals("admin",StringComparison.OrdinalIgnoreCase))
            //    {
            //        nodUsers.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserName });
            //    }
            //}
            //userDtos.Add(nodUsers);
            return userDtos;
        }

        public async Task<IEnumerable<DepartmentUserDto>> GetDepartmentUserDtos(int companyId)
        {
            var userDtos = new List<DepartmentUserDto>();
            var detps = _departmentRepository.GetAll();
            if (companyId!=0)
            {
                 detps = detps.Where(item => item.CompanyId == companyId);
            }
            foreach (var item in detps)
            {
                var users = await _userRepository.GetUsersByDeptIdAsync(item.Id);
                var dto=    new DepartmentUserDto() {  DeptId = item.Id, DeptName=item.DepartmentName, Users= new List<DetpUser>() };
                foreach (var u in users)
                {
                    dto.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserName });
                }
                userDtos.Add(dto);  


            }
            //查询无部门用户
            var nodeptUsers = await _userRepository.GetUsersByDeptIdAsync(0);
            var nodto = new DepartmentUserDto() { DeptId = 0, DeptName = "无部门人员清单", Users = new List<DetpUser>() };
            foreach (var u in nodeptUsers)
            {
                nodto.Users.Add(new DetpUser() { UserCode = u.UserCode, UserId = u.Id, UserName = u.UserName });
            }
            userDtos.Add(nodto);
            return userDtos;
        }

        public async Task<PageResult<DepartmentDto>> GetPageDepartmentsAsync(BaseQuery query)
        {
            int companyId = 0;
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                companyId = httpContextAccessor.HttpContext.GetCompanyId();
            }

            if (query.PageNum==0)
            {
                query.PageNum = 1;
            }
            return await _departmentRepository.GetPageDepartmentsAsync(query,companyId);
        }
    }
}
