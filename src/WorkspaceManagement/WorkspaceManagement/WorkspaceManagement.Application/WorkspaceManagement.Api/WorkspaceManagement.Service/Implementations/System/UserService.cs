using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Service.Interfaces.System;
using System.Data;
using WorkspaceManagement.Common;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.IRepository.Application;
using Microsoft.AspNetCore.Http;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class UserService : BaseService<UserEntity>, IUserService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly IRoleService _roleService;
        private readonly IUserDetailRepository _userDetailRepository;
        private readonly IDepartmentRepository _departmentRepository;
        private readonly ICompanyRepository _companyRepository;
        public UserService(IUserRepository userRepository, IRoleService roleService, IUserDetailRepository userDetailRepository, IDepartmentRepository departmentRepository, ICompanyRepository companyRepository, IHttpContextAccessor httpContextAccessor)
         : base(userRepository)
        {
            this._userRepository = userRepository;
            _roleService = roleService;
            _roleService = roleService;
            _userDetailRepository = userDetailRepository;
            _departmentRepository = departmentRepository;
            _companyRepository = companyRepository;
            this.httpContextAccessor = httpContextAccessor;
        }
        public async Task<PageResult<UserDto>> GetPageUsersAsync(UserQuery query)
        {
            int companyId=0;
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                companyId= httpContextAccessor.HttpContext.GetCompanyId();
            }
            var usersResult= await _userRepository.GetPageUsersAsync(query, companyId);
            var roles = _roleService.GetAll();
            var depts = _departmentRepository.GetAll();
            var companies = _companyRepository.GetAll();
            PageResult<UserDto> result = new PageResult<UserDto>();
            result.PageNum = usersResult.PageNum;
            result.DataTotal = usersResult.DataTotal;
            result.PageTotal = usersResult.PageTotal;
              var list= new List<UserDto>();
            foreach (var item in usersResult.Data)
            {
                string status = "";
                switch (item.UserStatus)
                {
                    case UserStatusEnum.Online:
                        status = "在线";
                        break;
                    case UserStatusEnum.Busy:
                        status = "接单";
                        break;
                    case UserStatusEnum.Offline:
                        status = "离线";
                        break;
                    default:
                        break;
                }
                UserDto dto = new UserDto()
                {
                    CreateTime = item.CreateTime,
                    DepartmentId = item.DepartmentId,
                    DepartmentName = depts.FirstOrDefault(dpt => dpt.Id == item.DepartmentId)?.DepartmentName ?? "",
                    Id = item.Id,
                    Remarks = item.Remarks,
                    RoleId = item.RoleId,
                    RoleName = roles.FirstOrDefault(r => r.Id == item.RoleId)?.RoleName ?? "-",
                    UserCode = item.UserCode,
                    UserName = item.UserName,
                    UserStatus = status,
                    CompanyName = companies.FirstOrDefault(c => c.Id == item.CompanyId)?.CompanyName ?? "-",
                    Locked = bool .TryParse( item.Locked.ToString(),out bool locked)? locked :false
                };
                list.Add(dto);
            }
            result.Data = list;
            return result;
        }

        public async Task<PageResult<UserDto>> GetPageUsersStatusAsync(UserStatusQuery userQuery)
        {
            int companyId = 0;
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                companyId = httpContextAccessor.HttpContext.GetCompanyId();
            }
            var usersResult = await _userRepository.GetPageUsersStatusAsync(userQuery, companyId);
            var roles = _roleService.GetAll();
            var depts = _departmentRepository.GetAll();
            PageResult<UserDto> result = new PageResult<UserDto>();
            result.PageNum = usersResult.PageNum;
            result.DataTotal = usersResult.DataTotal;
            result.PageTotal = usersResult.PageTotal;
            var list = new List<UserDto>();
            foreach (var item in usersResult.Data)
            {
                string status = "";
                switch (item.UserStatus)
                {
                    case UserStatusEnum.Online:
                        status = "在线";
                        break;
                    case UserStatusEnum.Busy:
                        status = "接单";
                        break;
                    case UserStatusEnum.Offline:
                        status = "离线";
                        break;
                    default:
                        break;
                }
                UserDto dto = new UserDto()
                {
                    CreateTime = item.CreateTime,
                    DepartmentId = item.DepartmentId,
                    DepartmentName = depts.FirstOrDefault(dpt => dpt.Id == item.DepartmentId)?.DepartmentName ?? "",
                    Id = item.Id,
                    Remarks = item.Remarks,
                    RoleId = item.RoleId,
                    RoleName = roles.FirstOrDefault(r => r.Id == item.RoleId)?.RoleName ?? "-",
                    UserCode = item.UserCode,
                    UserName = item.UserName,
                    UserStatus = status,
                };
                list.Add(dto);
            }
            result.Data = list;
            return result;
        }

        public async Task<UserEntity> GetUserByNamePasswordAsync(string userCode, string password)
        {
            return await _userRepository.GetUserByNamePasswordAsync(userCode, password);
        }

        public async Task<UserEntity> GetUserByUserCodeAsync(string userCode)
        {
            return await _userRepository.GetUserByUserCodeAsync(userCode);
        }

        public async Task<bool> ChangePasswordAsync(Guid userId, string newPasswordHash)
        {
            var userEntity = this.GetById(userId);
            if (userEntity == null)
            {
                return false;
            }

            userEntity.Pwd = newPasswordHash;
            this.Update(userEntity);
            return await Task.FromResult(true);
        }
        public override IEnumerable<UserEntity> GetAll()
        {
            int companyId = 0;
            if (!httpContextAccessor.HttpContext.HasCompanyAllPermission())
            {
                companyId = httpContextAccessor.HttpContext.GetCompanyId();
                return base.GetAll().Where(item => item.CompanyId == companyId);
            }
            return base.GetAll();
        }
        public async Task<UserDto> GetUserDtoByUserCodeAsync(string userCode)
        {
            var user = await _userRepository.GetUserByUserCodeAsync(userCode);
            if (user==null)
            {
                return null;
            }
            string status = "";
            switch (user.UserStatus)
            {
                case UserStatusEnum.Online:
                    status = "在线";
                    break;
                case UserStatusEnum.Busy:
                    status = "接单";
                    break;
                case UserStatusEnum.Offline:
                    status = "离线";
                    break;
                default:
                    break;
            }
            return new UserDto()
            {
                CreateTime = user.CreateTime,
                DepartmentId = user.DepartmentId,
                DepartmentName = "",
                Id = user.Id,
                Remarks = user.Remarks,
                RoleId = user.RoleId,
                RoleName = "",
                UserCode = user.UserCode,
                UserName = user.UserName,
                UserStatus= status,
                CompanyId=  int.TryParse( user.CompanyId.ToString(),out int companyId) ? companyId : 0,
            };
        }

        public async Task<IEnumerable<UserEntity>> GetUsersByDeptIdAsync(int deptId)
        {
            return await _userRepository.GetUsersByDeptIdAsync(deptId);
        }

        public async Task<IEnumerable<UserEntity>> GetUsersByRoleIdAsync(int roleId)
        {
            return await _userRepository.GetUsersByRoleIdAsync(roleId);
        }

        public async Task<bool> LockOrUnLockUsers(Guid[] ids,bool locked)
        {
            await _userRepository.LockeOrUnLockUsers(ids,locked);
            return true;
        }

        public async Task<bool> LogicalDeleteUser(Guid userId)
        {
            var user=this.GetById(userId);
            user.Deleted = true;
            this.Update(user);
            await _userDetailRepository.DeleteUserDetail(userId);
            return true;
        }

        public bool ResetUserPassword(ResetPassword resetPassword)
        {
            var userEntity = this.GetById(resetPassword.UserId);
            //if (userEntity.LastModifyTag != resetPassword.LastModifyTag)
            //{
            //    throw new InvalidDataException("当前用户信息已经被修改,请刷新后再尝试");
            //}
            userEntity.Pwd = EncryptionHelper.HashPassword(resetPassword.Password);
            // 管理员重置密码后，该用户已登录的旧令牌立即失效
            userEntity.TokenVersion += 1;
            this.Update(userEntity);
            return true;
        }

        public async Task RevokeUserTokens(Guid userId)
        {
            await _userRepository.IncrementTokenVersionAsync(userId);
        }

        public async Task<UserEntity> UpdateUser(UpdateUser user)
        {
            var userEntity = this.GetById(user.Id);
            bool roleChanged = userEntity.RoleId != user.RoleId;
            userEntity.UserName = user.UserName;
            userEntity.RoleId = user.RoleId;
            userEntity.Remarks = user.Remarks;
            userEntity.DepartmentId=user.DepartmentId;
            userEntity.CompanyId = user.CompanyId;
            if (roleChanged)
            {
                // 角色变更会改变 token 里的 funcs 权限声明，旧令牌必须失效
                userEntity.TokenVersion += 1;
            }
            return await Task.FromResult( base.Update(userEntity));
        }
    }
}
