import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

export function  changeCurrentUserStatus(status) {
  return request({
    url: '/SysUser/UpdateStatus/',
    method: 'post',
    data: status
  })
}

// 查询用户详细（敏感）数据
export function getUserDetail(userid) {
  return request({
    url: '/SysUser/GetUserDetail/' + parseStrEmpty(userid),
    method: 'get'
  })
}
// 添加用户敏感数据
export function  addUserDetail(data) {
  return request({
    url: '/SysUser/AddDetail/',
    method: 'post',
    data: data
  })
}
// 修改用户敏感数据
export function  updateUserDetail(data) {
  return request({
    url: '/SysUser/UpdateDetail/',
    method: 'post',
    data: data
  })
}

// 查询用户列表
export function allUsers() {
  return request({
    url: '/SysUser/GetAll',
    method: 'get',
  })
}

// 查询用户列表
export function listUser(query) {
  return request({
    url: '/SysUser/GetUsers',
    method: 'get',
    params: query
  })
}

export function listUserStatus(query) {
  return request({
    url: '/SysUser/GetUsersStatus',
    method: 'get',
    params: query
  })
}

// 查询用户
export function getUser(userCode) {
  return request({
    url: '/SysUser/GetUser/' + parseStrEmpty(userCode),
    method: 'get'
  })
}

// 新增用户
export function addUser(data) {
  return request({
    url: '/sysuser/add',
    method: 'post',
    data: data
  })
}

// 修改用户
export function updateUser(data) {
  return request({
    url: '/sysuser/Update',
    method: 'post',
    data: data
  })
}

// 删除用户
export function delUser(userId) {
  return request({
    url: '/sysUser/delete',
    method: 'post',
    data:userId
  })
}

export function lockUsers(userIds) {
  return request({
    url: '/sysUser/lock',
    method: 'post',
    data:userIds
  })
}
export function unlockUsers(userIds) {
  return request({
    url: '/sysUser/UnLock',
    method: 'post',
    data:userIds
  })
}

export function companyUsers(companyId) {
  return request({
    url: '/sysUser/GetCompanyUsers/'+companyId,
    method: 'get'
   
  })
}



// 用户密码重置
export function resetUserPwd(userId, password) {
  const data = {
    userId,
    password

  }
  return request({
    url: '/sysUser/resetPassword',
    method: 'post',
    data: data
  })
}

// 用户状态修改
export function changeUserStatus(userId, status) {
  const data = {
    userId,
    status
  }
  return request({
    url: '/system/user/changeStatus',
    method: 'put',
    data: data
  })
}

// 查询用户个人信息
export function getUserProfile() {
  return request({
    url: '/system/user/profile',
    method: 'get'
  })
}

// 修改用户个人信息
export function updateUserProfile(data) {
  return request({
    url: '/system/user/profile',
    method: 'put',
    data: data
  })
}

// 用户密码重置
export function updateUserPwd(oldPassword, newPassword) {
  const data = {
    oldPassword,
    newPassword
  }
  return request({
    url: '/system/user/profile/updatePwd',
    method: 'put',
    params: data
  })
}

// 用户头像上传
export function uploadAvatar(data) {
  return request({
    url: '/system/user/profile/avatar',
    method: 'post',
    data: data
  })
}

// 查询授权角色
export function getAuthRole(userId) {
  return request({
    url: '/system/user/authRole/' + userId,
    method: 'get'
  })
}

// 保存授权角色
export function updateAuthRole(data) {
  return request({
    url: '/system/user/authRole',
    method: 'put',
    params: data
  })
}

// 查询部门下拉树结构
export function deptTreeSelect() {
  return request({
    url: '/system/user/deptTree',
    method: 'get'
  })
}
