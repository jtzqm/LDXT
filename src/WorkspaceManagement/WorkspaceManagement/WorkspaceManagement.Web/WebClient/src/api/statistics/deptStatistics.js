import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";
//员工当月绩效前10统计
export function getEmpPerformance() {
  return request({
    url: '/Performance/EmpPerformance',
    method: 'get',
  })
}
//部门绩效对比图
export function getDetpPerformance() {
  return request({
    url: '/Performance/DetpPerformance',
    method: 'get',
  })
}

 

export function getDeptOrders(query) {
  return request({
    url: '/Performance/GetDeptReport',
    method: 'get',
    params :query
  })
}
//部门报表导出
export function  deptReportExport(data) {
  return request({
    url: '/Performance/DeptReportExport',
    method: 'post',
    data: data
  })
}

export function getPersonalOrders(query) {
  return request({
    url: '/Performance/GetPersonalReport',
    method: 'get',
    params :query
  })
}
//部门报表导出
export function  perspnalReportExport(data) {
  return request({
    url: '/Performance/PersonalReportExport',
    method: 'post',
    data: data,
  //  responseType: 'blob' // 设置响应类型为 blob
  })
}

export function getPartnerOrders(query) {
  return request({
    url: '/Performance/GetPartnerReport',
    method: 'get',
    params :query
  })
}
//部门报表导出
export function  partnerReportExport(data) {
  return request({
    url: '/Performance/PartnerReportExport',
    method: 'post',
    data: data,
 //   responseType: 'blob' // 设置响应类型为 blob
  })
}


export function userOwnOrders(query) {
  return request({
    url: '/Performance/GetUserOwnOrderReport',
    method: 'get',
    params :query
  })
}
//部门报表导出
export function  userOwnOrdersReportExport(data) {
  return request({
    url: '/Performance/UserOwnOrderReportExport',
    method: 'post',
    data: data,
  //  responseType: 'blob' // 设置响应类型为 blob
  })
}