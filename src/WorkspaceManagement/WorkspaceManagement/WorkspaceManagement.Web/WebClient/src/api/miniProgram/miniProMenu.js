import request from '@/utils/request'

 
// 查询小程序导航菜单
export function getNavMenusByBarId(query) {
  return request({
    url: '/menus/getNavMenusByBarId',
    method: 'get',
    params: query
  })
}


// 通过Id查询
export function findById(menuid) {
  return request({
    url: '/menus/findById/'+menuid,
    method: 'get',
 
  })
}

// 删除小程序的菜单
export function deleteMiniMenu(menuid) {
  return request({
    url: '/menus/DeleteMenu/'+menuid,
    method: 'delete',
  })
}

//创建导航
export function addMenu(menu){
  return request({
    url: '/menus/createMenu',
    method: 'post',
    data:menu
  })
}

//更新导航
export function updateMenu(menu){
  return request({
    url: '/menus/UpdateMenu',
    method: 'post',
    data:menu
  })
}


//获取导航-菜单 联动
export function getNavMenusCascader(){
  return request({
    url: '/menus/GetNavMenusCascader',
    method: 'get',
  })
}