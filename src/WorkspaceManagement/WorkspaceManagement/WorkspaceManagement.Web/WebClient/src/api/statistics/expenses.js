import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";


export function  add(entity) {
  return request({
    url: '/Expenses/create/',
    method: 'post',
    data: entity
  })
}

export function  getbyId(id) {
  return request({
    url: '/Expenses/GetById/'+id,
    method: 'get',
   
  })
}


export function getList(query) {
  return request({
    url: '/Expenses/getList/',
    method: 'get',
    params :query
  })
}


// 修改用户敏感数据
export function  modify(data) {
  return request({
    url: '/Expenses/Update/',
    method: 'post',
    data: data
  })
}


// 查询用户列表
export function deleteexp(id) {
  return request({
    url: '/Expenses/DeleteExp',
    method: 'post',
    data: id
  })
}