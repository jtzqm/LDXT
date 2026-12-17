import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

export function orderApproveList(query) {
  return request({
    url: '/OrderApprove/GetUserApproveList/',
    method: 'get',
    params :query
  })
}


export function orderApproveListByOrderId(orderId) {
  return request({
    url: '/OrderApprove/GetOrderApproveList/'+  parseStrEmpty(orderId),
    method: 'get',
  })
}


export function orderApproveItem(id) {
  return request({
    url: '/OrderApprove/GetOrderApprove/' +id,
    method: 'get'
  })
}

export function saveApprove(data) {
  return request({
    url: '/OrderApprove/SubmitApprove',
    method: 'post',
    data: data
  })
}


export function approveStatusList(query) {
  return request({
    url: '/OrderApprove/GetApproveStatus',
    method: 'get',
    params :query
  })
}

export function cancelApproveItem(id) {
  return request({
    url: '/OrderApprove/CancelApprove/' +id,
    method: 'get'
  })
}

 
 
export function oneKeyApprove(data) {
  return request({
    url: '/OrderApprove/oneKeySubmitApprove',
    method: 'post',
    data: data
  })
}