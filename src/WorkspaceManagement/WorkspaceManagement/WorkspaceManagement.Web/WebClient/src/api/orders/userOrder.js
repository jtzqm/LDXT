import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

export function userOrderList(query) {
  return request({
    url: '/UserOrder/GetUserOrders/',
    method: 'get',
    params :query
  })
}


export function getUserOrderReprot(data) {
  return request({
    url: '/UserOrder/GetUserOrderReprotByOrderId/' ,
    method: 'get',
    params :data
  })
}

export function getUserOrderById(id) {
  return request({
    url: '/UserOrder/GetUserOrderById/'+id   ,
    method: 'get',
  })
}

export function save(data) {
  return request({
    url: '/UserOrder/SaveReport',
    method: 'post',
    data: data
  })
}
export function saveSubmmit(data) {
  return request({
    url: '/UserOrder/SubmitReprot',
    method: 'post',
    data: data
  })
}

export function deleteAttachment(data) {
  return request({
    url: '/UserOrder/DeleteAttachment',
    method: 'post',
    data: data
  })
}

export function approveStatus(data) {
  return request({
    url: '/UserOrder/GetApproveStatus',
    method: 'post',
    data: data
  })
}


 
 