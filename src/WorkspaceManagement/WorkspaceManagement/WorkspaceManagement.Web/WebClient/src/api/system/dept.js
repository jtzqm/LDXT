import request from '@/utils/request'


//部门用户组
export function deptUsers() {
  return request({
    url: '/department/GetDepartmentUsers',
    method: 'get',
  })
}

//部门用户组
export function deptManagerUsers() {
  return request({
    url: '/department/GetDepartmentManagers',
    method: 'get',
  })
}

// 查询部门列表
export function allDepts() {
  return request({
    url: '/department/GetAll',
    method: 'get',
  })
}


// 查询部门列表
export function getDepts(query) {
  return request({
    url: '/department/GetDepartment',
    method: 'get',
    params: query
  })
}

// 查询部门列表（排除节点）
export function listDeptExcludeChild(deptId) {
  return request({
    url: '/system/dept/list/exclude/' + deptId,
    method: 'get'
  })
}

// 查询部门详细
export function getDept(deptId) {
  return request({
    url: '/Department/GetDept/' + deptId,
    method: 'get'
  })
}

// 新增部门
export function addDept(data) {
  return request({
    url: '/Department/Add',
    method: 'post',
    data: data
  })
}

// 修改部门
export function updateDept(data) {
  return request({
    url: '/Department/update',
    method: 'post',
    data: data
  })
}

// 删除部门
export function delDept(id) {
  return request({
    url: '/Department/delete/' ,
    method: 'post',
    data: id
  })
}

export function companyDepts(companyId) {
  return request({
    url: '/Department/GetCompanyDepts/' + companyId,
    method: 'get'
  })
}