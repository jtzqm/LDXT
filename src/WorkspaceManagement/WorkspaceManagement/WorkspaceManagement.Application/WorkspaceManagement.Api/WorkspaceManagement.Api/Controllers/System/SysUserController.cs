using Microsoft.AspNetCore.Mvc;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Common;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Service.Implementations.System;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using WorkspaceManagement.Service.Interfaces.System;
using WorkspaceManagement.Service;


namespace WorkspaceManagement.Api.Controllers.System
{

    [ApiController]
    [Route("api/[controller]")]
    public class SysUserController : ApiBaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleMenuService _roleMenuService;
        private readonly IUserDetailService _userDetailService;

        public SysUserController(IUserService userService, IRoleMenuService roleMenuService, IUserDetailService userDetailService)
        {
            this._userService = userService;
            _roleMenuService = roleMenuService;
            _userDetailService = userDetailService;
        }
        [HttpGet(nameof(GetAll))]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            var userList = new List<UserDto>();
            foreach (var item in users)
            {
                UserDto u = new UserDto()
                {
                    CreateTime = item.CreateTime,
                    DepartmentId = item.DepartmentId,
                    DepartmentName = "",
                    Id = item.Id,
                    Remarks = item.Remarks,
                    RoleId = item.RoleId,
                    UserCode = item.UserCode,
                    UserName = item.UserName,
                };
                userList.Add(u);
            }
            return Success(userList);
        }


        [WorkspacePermission(203)]
        [HttpPost(nameof(Delete))]
        public  async Task< IActionResult> Delete([FromBody] Guid[] ids)
        {
            foreach (var id in ids)
            {
                _userService.LogicalDeleteUser(id);
            }
            return Success();
        }
      


        [HttpGet($"{nameof(GetUser)}/{{usercode}}")]
        public async Task<IActionResult> GetUser(string usercode)
        {
            var currentUser = await _userService.GetUserDtoByUserCodeAsync(usercode);
            return Success(currentUser);
        }
        [WorkspacePermission(202)]
        [HttpPost(nameof(Update))]
        public IActionResult Update([FromBody] UpdateUser update)
        {
            var rst = _userService.UpdateUser(update);
            return Success();
        }
        [WorkspacePermission(204)]
        [HttpPost(nameof(ResetPassword))]
        public IActionResult ResetPassword([FromBody] ResetPassword resetPassword)
        {
            return Success(_userService.ResetUserPassword(resetPassword));
        }
        [WorkspacePermission(201)]
        [HttpPost(nameof(Add))]
        public async Task<IActionResult> Add([FromBody] CreteUser creteUser)
        {
            var tempUser =await _userService.GetUserDtoByUserCodeAsync(creteUser.UserCode);
            if (tempUser != null)
            {
                return Fail("用户名已存在");
            }
            var entity = new UserEntity()
            {
                CreateTime = DateTime.Now,
                Id = Guid.NewGuid(),
                Deleted = false,
               
                Pwd = EncryptionHelper.HashPassword(creteUser.Password),
                Remarks = creteUser.Remakrs,
                RoleId = creteUser.RoleId,
                UserCode = creteUser.UserCode,
                UserName = creteUser.UserName,
                UserStatus= UserStatusEnum.Offline,
                CompanyId= creteUser.CompanyId
            };
            if (creteUser.DepartmentId!=null &&creteUser.DepartmentId>0)
            {
                entity.DepartmentId = creteUser.DepartmentId;
            }
            _userService.Create(entity);
            return Success(entity);
        }
        [HttpGet(nameof(GetUsers))]
        public async Task<IActionResult> GetUsers([FromQuery] UserQuery query)
        {
            var rst = await _userService.GetPageUsersAsync(query);
            return Ok(rst);
        }
        [HttpGet(nameof(GetCurrentUserInfo))]
        public async Task<IActionResult> GetCurrentUserInfo()
        {
            var userCode = User.Identity.Name;
            var currentUser = await _userService.GetUserDtoByUserCodeAsync(userCode);
            var roleMenus = await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(currentUser.RoleId);
            LoginUser uservm = new LoginUser();
            uservm.Permissions = new List<string>() { };/*"system:user:add", "system:user:edit"*/
            //for (int i = 0; i < 10000; i++)
            //{
            //    uservm.Permissions.Add(i.ToString());
            //}
            uservm.Permissions.AddRange(roleMenus.Select(a => a.MenuId.ToString()).ToList());
            uservm.Roles = new List<string>() { currentUser.RoleId.ToString() };
            uservm.User = new RuoyiUser()
            {
                UserName = currentUser.UserName,
                UserStatus= currentUser.UserStatus,
                //Admin = true,
                Avatar = "",
                DeptId = "1"
            };
            return Success(uservm);
        }


        [HttpGet(nameof(GetUsersStatus))]
        public async Task<IActionResult> GetUsersStatus([FromQuery] UserStatusQuery query)
        {
            var rst = await _userService.GetPageUsersStatusAsync(query);
            return Ok(rst);
        }

        [WorkspacePermission(205)]
        [HttpGet($"{nameof(GetUserDetail)}/{{userid}}")]
        public async Task<IActionResult> GetUserDetail(Guid userId)
        {
            var details = await _userDetailService.GetUserDetail(userId);
            return Success(details);
        }

        [HttpPost(nameof(AddDetail))]
        public async Task<IActionResult> AddDetail(UserDetailEntity data)
        {
            var rst=  _userDetailService.Create(data);
            return Success(rst);
        }

        [HttpPost(nameof(UpdateDetail))]
        public async Task<IActionResult> UpdateDetail(UserDetailEntity data)
        {
            var rst = _userDetailService.Update(data);
            return Success(rst);
        }

        [HttpPost(nameof(UpdateStatus))]
        public async Task<IActionResult> UpdateStatus([FromBody]UserStatusEnum status)
        {
            if (status!=UserStatusEnum.Busy&& status!=UserStatusEnum.Offline && status!= UserStatusEnum.Online)
            {
                return Fail("状态无效");
            }
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var  user=  _userService.GetById(userId);
            user.UserStatus=status;
            _userService.Update(user);
            return Success();

        }


        [HttpGet($"{nameof(GetCompanyUsers)}/{{companyId}}")]
        public async Task<IActionResult> GetCompanyUsers(int  companyId)
        {
            var users = _userService.GetAll().Where(item=>item.CompanyId==companyId);
            var userList = new List<UserDto>();
            foreach (var item in users)
            {
                UserDto u = new UserDto()
                {
                    CreateTime = item.CreateTime,
                    DepartmentId = item.DepartmentId,
                    DepartmentName = "",
                    Id = item.Id,
                    Remarks = item.Remarks,
                    RoleId = item.RoleId,
                    UserCode = item.UserCode,
                    UserName = item.UserName,
                };
                userList.Add(u);
            }
            return Success(userList);
      
        }

        [HttpPost(nameof(Lock))]
        public async Task<IActionResult> Lock([FromBody] Guid[] ids)
        {
    
            await _userService.LockOrUnLockUsers(ids,true   );
            return Success();
        }

        [HttpPost(nameof(UnLock))]
        public async Task<IActionResult> UnLock([FromBody] Guid[] ids)
        {
            await _userService.LockOrUnLockUsers(ids,false);
            return Success();
        }
    }
}
