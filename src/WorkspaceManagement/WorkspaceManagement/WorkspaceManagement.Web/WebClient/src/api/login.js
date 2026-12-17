import request from '@/utils/request'

// 登录方法
export function login(username, password) {
  const data = {
    username,
    password,
  }
  return request({
    url: '/Access/UserLogin',
    headers: {
      isToken: false
    },
    method: 'post',
    data: data,
    timeout: 20000
  })
}

// 注册方法
export function register(data) {
  return request({
    url: '/register',
    headers: {
      isToken: false
    },
    method: 'post',
    data: data
  })
}

// 获取用户详细信息
export function getInfo() {
  return request({
    url: '/sysuser/GetCurrentUserInfo',
    method: 'get'
  })
}

// 退出方法
export function logout() {
  return request({
    url: '/access/logout',
    method: 'post'
  })
}

// 获取验证码
export function getCodeImg() {
  return request({
    url: '/login/GetVerifyCode',
    headers: {
      isToken: false
    },
    method: 'get',
    timeout: 20000
  })
}