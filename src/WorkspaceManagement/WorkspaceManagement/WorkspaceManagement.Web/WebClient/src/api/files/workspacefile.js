import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";




export function deletefile(id) {
  return request({
    url: '/files/delete',
    method: 'post',
    data:id
  })
}
 
 