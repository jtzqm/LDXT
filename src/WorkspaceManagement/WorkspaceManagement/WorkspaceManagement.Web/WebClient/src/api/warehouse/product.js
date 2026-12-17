import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehouseProduct/GetListByPage',
    method: 'get',
    params: query
  })
}


// 通过Id查询
export function findById(id) {
  return request({
    url: '/warehouseProduct/FindById/'+id,
    method: 'get',
  })
}

// 获取全部类型
export function getTypeList() {
  return request({
    url: '/warehouseProduct/GetTypeList',
    method: 'get',
  })
}

// 获取全部部门
export function getDepartmentList() {
  return request({
    url: '/warehouseProduct/GetDepartmentList',
    method: 'get',
  })
}

//入库
export function inStorage(model){
  return request({
    url: '/warehouseProduct/inStorage',
    method: 'post',
    data:model
  })
}

//出库
export function outStorage(model){
  return request({
    url: '/warehouseProduct/outStorage',
    method: 'post',
    data:model
  })
}

//更新
export function update(model){
  return request({
    url: '/warehouseProduct/Update',
    method: 'post',
    data:model
  })
}
// 删除
export function del(ids) {
  return request({
    url: '/warehouseProduct/Delete/'+ids,
    method: 'delete',
  })
}