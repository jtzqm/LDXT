import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";

 
export function allPartners( ) {
  return request({
    url: '/Partner/GetAll',
    method: 'get',
  })
}


export function getPartnerList(query) {
  return request({
    url: '/Partner/GetPartners',
    method: 'get',
    params :query
  })
}

 
export function getById(id) {
  return request({
    url: '/Partner/GetById/' + id,
    method: 'get'
  })
}

 

// 修改 
export function update(data) {
  return request({
    url: '/Partner/Update',
    method: 'post',
    data: data
  })
}


// 添加
export function create(data) {
  return request({
    url: '/Partner/Add',
    method: 'post',
    data: data
  })
}

export function deletepartner (ids) {
  return request({
    url: '/Partner/delete',
    method: 'post',
    data:ids
  })
}
 
 