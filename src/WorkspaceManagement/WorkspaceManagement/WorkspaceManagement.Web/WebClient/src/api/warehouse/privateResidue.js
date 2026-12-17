import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehousePrivateResidue/GetListByPage',
    method: 'get',
    params: query
  })
}


// 查询内容列表
export function getTypeList() {
  return request({
    url: '/warehousePrivateResidue/getTypeList',
    method: 'get',
  })
}

// 查询内容列表
export function exportList(query) {
  return request({
    url: '/warehousePrivateResidue/Export',
    method: 'get',
    params: query
  })
}