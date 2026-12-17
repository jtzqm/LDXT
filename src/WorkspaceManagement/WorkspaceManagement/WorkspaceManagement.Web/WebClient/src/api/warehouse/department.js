import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/WarehouseDepartment/GetListByPage',
    method: 'get',
    params: query
  })
}


// 通过Id查询
export function findById(id) {
  return request({
    url: '/WarehouseDepartment/FindById/'+id,
    method: 'get',
  })
}

//创建
export function add(model){
  return request({
    url: '/WarehouseDepartment/Create',
    method: 'post',
    data:model
  })
}

//更新
export function update(model){
  return request({
    url: '/WarehouseDepartment/Update',
    method: 'post',
    data:model
  })
}
// 删除
export function del(ids) {
  return request({
    url: '/WarehouseDepartment/Delete/'+ids,
    method: 'delete',
  })
}