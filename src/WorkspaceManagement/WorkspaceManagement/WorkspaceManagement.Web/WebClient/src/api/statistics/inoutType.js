import request from '@/utils/request'
import { parseStrEmpty } from "@/utils/ruoyi";



export function getall() {
  return request({
    url: '/InOutType/GetAll/',
    method: 'get',
  })
}

