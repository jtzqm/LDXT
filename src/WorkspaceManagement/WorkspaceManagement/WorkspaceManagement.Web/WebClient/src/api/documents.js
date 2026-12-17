import request from '@/utils/request'
// 删除文档方法
export function deleteDocument(docid) {
    return request({
      url: '/Document/DeleteDoc/'+docid,
      method: 'delete',
     // data: data
    })
  }