import request from '@/utils/request'

// 查询所有导航
export function list(query) {
  return request({
    url: '/NavigationBar/GetAllNavigationBars',
    method: 'get',
    params: query
  })
}

//创建导航
export function addNav(bar){
  return request({
    url: '/NavigationBar/CreateNavigationBars',
    method: 'post',
    data:bar
  })
}

// 删除导航
export function deleteBar(barId) {
  return request({
    url: '/NavigationBar/DeleteNavigationBars/'+barId,
    method: 'delete',
  })
}

// 查询导航
export function findById(barId) {
  return request({
    url: '/NavigationBar/GetById/'+barId,
    method: 'get',
  })
}


// 更新导航
export function updateBar(barData) {
  return request({
    url: '/NavigationBar/UpdateNavigationBars',
    method: 'post',
    data:barData
  })
}



// 删除导航icon
export function deleteBarIcon(barId) {
  return request({
    url: '/NavigationBar/DeleteNavBarIcon/'+barId,
    method: 'delete',
  })
}