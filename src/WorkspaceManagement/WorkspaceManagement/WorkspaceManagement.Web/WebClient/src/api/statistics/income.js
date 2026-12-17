import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";


export function  add(entity) {
  return request({
    url: '/income/create/',
    method: 'post',
    data: entity
  })
}

export function  getbyId(id) {
  return request({
    url: '/income/GetById/'+id,
    method: 'get',
   
  })
}


export function getList(query) {
  return request({
    url: '/income/getList/',
    method: 'get',
    params :query
  })
}


// 修改用户敏感数据
export function  modify(data) {
  return request({
    url: '/income/Update/',
    method: 'post',
    data: data
  })
}


// 查询用户列表
export function deleteinc(id) {
  return request({
    url: '/income/Deleteitem',
    method: 'post',
    data: id
  })
}