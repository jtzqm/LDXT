import request from '@/utils/request'

// 查询树形列表
export function listCategory(query) {
  return request({
    url: '/Category/GetTree',
    method: 'get',
    params: query
  })
}


// 查询树形列表
export function get2LevelCategory() {
    return request({
      url: '/Category/CategoryTree',
      method: 'get',
    })
  }

// 查询单个
export function findById(id) {
  return request({
    url: '/Category/FindById/'  +id,
    method: 'get'
  })
}

// 新增分类
export function addCategory(data) {
  return request({
    url: '/Category/Create',
    method: 'post',
    data: data
  })
}

// 修改用户
export function updateCategory(data) {
  return request({
    url: '/Category/Update',
    method: 'post',
    data: data
  })
}

// 删除用户
export function delCategory(id) {
  return request({
    url: '/Category/delete/'+id,
    method: 'delete' 
  })
}

//获取一级分类
export function getOneLevel(){
  return request({
    url: '/Category/GetOneLevel',
    method: 'get',
  })
}
 
 
 

 
 

 

 