import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

export function customerAll() {
  return request({
    url: '/Customer/GetAll',
    method: 'get',
  })
}


export function customerList(query) {
  return request({
    url: '/Customer/GetCustomers',
    method: 'get',
    params :query
  })
}

 
export function getById(id) {
  return request({
    url: '/Customer/GetCustomer/' + id,
    method: 'get'
  })
}

 

// 修改 
export function update(data) {
  return request({
    url: '/Customer/Update',
    method: 'post',
    data: data
  })
}


// 添加
export function create(data) {
  return request({
    url: '/Customer/Add',
    method: 'post',
    data: data
  })
}

export function delCustomers(ids) {
  return request({
    url: '/Customer/delete',
    method: 'post',
    data:ids
  })
}
 
 