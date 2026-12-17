using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WorkspaceManagement.Api.Tools;
using WorkspaceManagement.Common;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Api.Controllers.System
{

    [ApiController]
    [Route("api/[controller]")]
    public class AccessController : ApiBaseController
    {
        private readonly IUserService userService;
        private readonly  IRoleMenuService _roleMenuService;

        public AccessController(IUserService service, IRoleMenuService roleMenuService)
        {
            this.userService = service;
            this._roleMenuService = roleMenuService;
        }
        [AllowAnonymous]
        [HttpPost(nameof(UserLogin))]
        public  async Task<IActionResult> UserLogin([FromBody]Login  login)
        {
            if (login == null || string.IsNullOrWhiteSpace(login.UserName) || string.IsNullOrEmpty(login.Password))
            {
                return Fail("用户名或密码不能为空");
            }

            string userCode = login.UserName.Trim();
            string clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            string throttleKey = clientIp + "|" + userCode.ToLowerInvariant();

            if (LoginThrottle.IsBlocked(throttleKey))
            {
                return Fail("登录失败次数过多，请 15 分钟后再试");
            }

            var userentity = await userService.GetUserByUserCodeAsync(userCode);
            if (userentity == null || !EncryptionHelper.VerifyPassword(login.Password, userentity.Pwd))
            {
                LoginThrottle.RecordFailure(throttleKey);
                // 统一提示，不暴露账号是否存在
                return Fail("用户名密码错误");
            }

            if (userentity.Locked == true)
            {
                return Fail("账户已被锁定，请联系管理员");
            }

            // 存量 MD5 记录在登录成功后透明升级为 PBKDF2
            if (EncryptionHelper.NeedsRehash(userentity.Pwd))
            {
                await userService.ChangePasswordAsync(userentity.Id, EncryptionHelper.HashPassword(login.Password));
            }

            LoginThrottle.Reset(throttleKey);

            if (userentity!=null)
            {
                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim(ClaimTypes.Name, userentity.UserCode));
                claims.Add(new Claim("userId", userentity.Id.ToString()));
                claims.Add(new Claim(ClaimTypes.Role, userentity.RoleId.ToString()));
                claims.Add(new Claim("departmentId", userentity.DepartmentId.ToString()));
                claims.Add(new Claim("locked", userentity.Locked.ToString()));
                // 令牌版本：登出 / 改密 / 角色权限变更后自增，旧令牌立即失效
                claims.Add(new Claim("tv", userentity.TokenVersion.ToString()));
                var roleMenus =await _roleMenuService.GetSysMenusFuncsByRoleIdAsync(userentity.RoleId);
                var funcs = string.Join(",", roleMenus.Select(a => a.MenuId).ToArray());
                claims.Add(new Claim("funcs", funcs));
                claims.Add(new Claim("companyId", userentity.CompanyId.ToString()));
                var token = JwtManage.CreateToken(claims);
                return Success(token);
            }
            return Fail("用户名密码错误");
        }
        [HttpPost(nameof(Logout))]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            if (!HttpContext.User.Identity.IsAuthenticated)
            {
                return Success();
            }
            var userIdstring = User.Claims.FirstOrDefault(item => item.Type == "userId").Value;
            var userId = Guid.Parse(userIdstring);
            var user = userService.GetById(userId);
            user.UserStatus =  UserStatusEnum.Offline;
            // 令牌吊销：自增版本号，使本次登录签发的 token 立即失效
            user.TokenVersion += 1;
            userService.Update(user);
            return Success();
        }


    }
}
