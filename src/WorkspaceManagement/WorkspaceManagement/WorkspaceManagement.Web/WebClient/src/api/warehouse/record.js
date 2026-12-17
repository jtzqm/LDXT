import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehouseRecord/GetListByPage',
    method: 'get',
    params: query
  })
}

// 查询类型内容列表
export function getTypeList() {
  return request({
    url: '/warehouseRecord/GetTypeList',
    method: 'get',
  })
}

// 撤销列表
export function exportList(query) {
  return request({
    url: '/warehouseRecord/Export',
    method: 'get',
    params: query
  })
}

export function revoke(ids) {
  return request({
    url: '/warehouseRecord/Revoke/'+ids,
    method: 'delete',
  })
}

