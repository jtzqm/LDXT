import request from '@/utils/request'

// 获取服务信息
export function getInstanceInfo() {
  return request({
    url: '/cloudServer/getinstanceinfo',
    method: 'get'
  })
}


// 获取流量信息
export function getInstanceTraffic(query) {
  return request({
    url: '/cloudServer/getinstancetraffic/',
    method: 'get',
    params:query
  })
}

export function getCupUsage(instanceId){
  return request({
    url: '/cloudServer/GetCpuUsage/?instanceId='+instanceId,
    method: 'get',
  })
}

export function getCupAndRamUsage(){
  return request({
    url: '/cloudServer/GetCupAndRamUsage',
    method: 'get',
  })
}

export function GetDiskUsed(){
  return request({
    url: '/cloudServer/GetDiskUsed',
    method: 'get',
  })
}
