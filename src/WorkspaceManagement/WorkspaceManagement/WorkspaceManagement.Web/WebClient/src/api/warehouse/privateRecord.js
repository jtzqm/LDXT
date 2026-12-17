import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehousePrivateRecord/GetListByPage',
    method: 'get',
    params: query
  })
}

// 查询类型内容列表
export function getTypeList() {
  return request({
    url: '/warehousePrivateRecord/GetTypeList',
    method: 'get',
  })
}

// 撤销列表
export function exportList(query) {
  return request({
    url: '/warehousePrivateRecord/Export',
    method: 'get',
    params: query
  })
}

export function revoke(ids) {
  return request({
    url: '/warehousePrivateRecord/Revoke/'+ids,
    method: 'delete',
  })
}

