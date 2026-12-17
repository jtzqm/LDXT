import { getToken } from '@/utils/auth'

/**
 * 构造附件访问地址。
 *
 * 后端 /uploadFiles 已要求登录后才能访问；但浏览器直接打开附件（window.open / img）
 * 无法携带 Authorization 请求头，因此把 JWT 作为 access_token 查询参数附在 URL 上。
 * 后端只对 /uploadFiles 路径接受该查询参数（见 JwtBearerEventsExtend.MessageReceived）。
 */
export function buildFileUrl(filePath) {
  if (!filePath) return ''
  const host = (process.env.VUE_APP_BASE_HOST || '') + '/'
  const normalized = String(filePath).replace(/\\/g, '/').replace(/^\/+/, '')
  const url = host + normalized
  const token = getToken()
  if (!token) return url
  return url + (url.indexOf('?') >= 0 ? '&' : '?') + 'access_token=' + encodeURIComponent(token)
}

export default { buildFileUrl }
