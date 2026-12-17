import request from '@/utils/request'

 
// 查询内容列表
export function getContents(query) {
  return request({
    url: '/Content/GetContents',
    method: 'get',
    params: query
  })
}


// 通过Id查询
export function findById(menuid) {
  return request({
    url: '/Content/findById/'+menuid,
    method: 'get',
 
  })
}

// 删除
export function delContent(contentId) {
  return request({
    url: '/Content/DeleteContent/'+contentId,
    method: 'delete',
  })
}

//创建
export function addContent(content){
  return request({
    url: '/Content/Create',
    method: 'post',
    data:content
  })
}

//更新
export function updateContent(content){
  return request({
    url: '/Content/UpdateContent',
    method: 'post',
    data:content
  })
}

//获取内容下的id
export function getContentDocs(contentId){
  return request({
    url: '/Content/GetContentsDocs/'+contentId,
    method: 'get',
 
  })
}

// 删除
export function delContentDoc(deleteVm) {
  return request({
    url: '/Content/DeleteContentDoc',
    method: 'post',
    data:deleteVm
  })
}
