using System.Collections.Generic;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Service.Interfaces.System;

namespace WorkspaceManagement.Service.Implementations.System
{
    public class RoleMenuService : BaseService<RoleMenuEntity>, IRoleMenuService
    {
        private readonly IRoleMenuRepository roleMenuRepository;
        private readonly IMenuRepository menuRepository;
        private readonly IUserRepository userRepository;
        public RoleMenuService(IRoleMenuRepository repository, IMenuRepository menu, IUserRepository userRepository) : base(repository)
        {
            roleMenuRepository = repository;
            this.menuRepository = menu;
            this.userRepository = userRepository;
        }

        public async Task<bool> DeleteRoleMenusByRoleIdAsync(int roleId)
        {
            var roleMenus = await roleMenuRepository.GetSysMenusByRoleIdAsync(roleId);
            foreach (var item in roleMenus)
            {
                roleMenuRepository.Delete(item);
            }
            return true;
        }

        public async Task<IEnumerable<RoleMenuEntity>> GetSysMenusByRoleIdAsync(int roleId)
        {
            return await roleMenuRepository.GetSysMenusByRoleIdAsync(roleId);
        }

        public async Task<IEnumerable<RoleMenuEntity>> GetSysMenusFuncsByRoleIdAsync(int roleId)
        {
            return await roleMenuRepository.GetSysMenusFuncsByRoleIdAsync(roleId);
        }

        public async Task<bool> UpdateRoleMenusFuncs(int roleId, List<int> menuIds)
        {
            var  menuFuncs=await menuRepository.GetSysMenusFuncsByIdsAsync(menuIds.ToArray());
            List<RoleMenuEntity> roleMenus = new List<RoleMenuEntity>();
            foreach (var item in menuFuncs)
            {
                roleMenus.Add(new RoleMenuEntity() { IsMenu=item.IsMenu, MenuId=item.MenuId, RoleId=roleId});
            }
            var rst = roleMenuRepository.UpdateRoleMenusFuncs(roleId, roleMenus);
            // 角色权限变了：该角色下所有用户的旧令牌（内含 funcs 权限声明）立即失效，重新登录后生效
            await userRepository.IncrementTokenVersionByRoleAsync(roleId);
            return rst;
        }
    }
}
