import request from '@/utils/request'




export function getall() {
  return request({
    url: '/company/GetAll',
    method: 'get',
  })
}


export function myCompanys() {
  return request({
    url: '/company/GetMyCompanys',
    method: 'get',
  })
}

export function companyDepartmentList() {
  return request({
    url: '/company/GetCompanyDepartments',
    method: 'get',
  })
}


export function getCompanys(query) {
  return request({
    url: '/company/GetCompanys',
    method: 'get',
    params: query
  })
}



export function getById(deptId) {
  return request({
    url: '/company/GetById/' + deptId,
    method: 'get'
  })
}

export function add(data) {
  return request({
    url: '/company/Add',
    method: 'post',
    data: data
  })
}


export function updateCompany(data) {
  return request({
    url: '/company/update',
    method: 'post',
    data: data
  })
}


export function deleteCompany(id) {
  return request({
    url: '/company/delete/' ,
    method: 'post',
    data: id
  })
}