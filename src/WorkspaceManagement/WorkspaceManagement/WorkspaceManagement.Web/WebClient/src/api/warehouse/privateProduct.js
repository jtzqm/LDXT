import request from '@/utils/request'

 
// 查询内容列表
export function getList(query) {
  return request({
    url: '/warehousePrivateProduct/GetListByPage',
    method: 'get',
    params: query
  })
}


// 通过Id查询
export function findById(id) {
  return request({
    url: '/warehousePrivateProduct/FindById/'+id,
    method: 'get',
  })
}

// 获取全部类型
export function getTypeList() {
  return request({
    url: '/warehousePrivateProduct/GetTypeList',
    method: 'get',
  })
}

// 获取全部部门
export function getUserList() {
  return request({
    url: '/warehousePrivateProduct/GetUserList',
    method: 'get',
  })
}

//入库
export function inStorage(model){
  return request({
    url: '/warehousePrivateProduct/inStorage',
    method: 'post',
    data:model
  })
}

//出库
export function outStorage(model){
  return request({
    url: '/warehousePrivateProduct/outStorage',
    method: 'post',
    data:model
  })
}

//更新
export function update(model){
  return request({
    url: '/warehousePrivateProduct/Update',
    method: 'post',
    data:model
  })
}
// 删除
export function del(ids) {
  return request({
    url: '/warehousePrivateProduct/Delete/'+ids,
    method: 'delete',
  })
}