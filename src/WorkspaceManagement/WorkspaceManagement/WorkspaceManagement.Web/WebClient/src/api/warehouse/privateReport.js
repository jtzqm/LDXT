import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehousePrivateReport/GetListByPage',
    method: 'get',
    params: query
  })
}

// 查询内容列表
export function getTypeList() {
  return request({
    url: '/warehousePrivateReport/GetTypeList',
    method: 'get',
  })
}

// 查询内容列表
export function exportList(query) {
  return request({
    url: '/warehousePrivateReport/Export',
    method: 'get',
    params: query
  })
}
