import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

export function getOrderDetail(id) {
  return request({
    url: '/Order/GetOrderDetail/' + id,
    method: 'get'
  })
}

export function updateDetail(data) {
  return request({
    url: '/Order/UpdateOrderAndDetail',
    method: 'post',
    data: data
  })
}



export function orderList(query) {
  return request({
    url: '/Order/GetOrders',
    method: 'get',
    params :query
  })
}

 
export function getById(id) {
  return request({
    url: '/Order/GetOrder/' + id,
    method: 'get'
  })
}

 

// 修改 
export function update(data) {
  return request({
    url: '/Order/Update',
    method: 'post',
    data: data
  })
}


// 添加
export function create(data) {
  return request({
    url: '/Order/Add',
    method: 'post',
    data: data
  })
}

export function delOrders(ids) {
  return request({
    url: '/Order/delete',
    method: 'post',
    data:ids
  })
}
 
 //关闭订单
export function  closeOrder(data) {
  return request({
    url: '/Order/FinishedOrder',
    method: 'post',
    data:data
  })
}