import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehouseResidue/GetListByPage',
    method: 'get',
    params: query
  })
}


// 查询内容列表
export function getTypeList() {
  return request({
    url: '/warehouseResidue/getTypeList',
    method: 'get',
  })
}

// 查询内容列表
export function exportList(query) {
  return request({
    url: '/warehouseResidue/Export',
    method: 'get',
    params: query
  })
}