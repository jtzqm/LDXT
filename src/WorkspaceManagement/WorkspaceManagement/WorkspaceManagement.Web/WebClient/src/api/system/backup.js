import request from '@/utils/request'

// 查询备份状态与配置
export function getBackupStatus() {
  return request({
    url: '/Backup/GetStatus',
    method: 'get'
  })
}

// 查询备份文件列表
export function listBackups() {
  return request({
    url: '/Backup/GetList',
    method: 'get'
  })
}

// 立即创建备份
export function createBackup() {
  return request({
    url: '/Backup/Create',
    method: 'post'
  })
}

// 删除备份
export function deleteBackup(fileName) {
  return request({
    url: '/Backup/Delete',
    method: 'post',
    data: { fileName: fileName }
  })
}

// 恢复备份（需二次确认）
export function restoreBackup(fileName, confirmText) {
  return request({
    url: '/Backup/Restore',
    method: 'post',
    data: { fileName: fileName, confirmText: confirmText }
  })
}

// 下载备份（blob 方式，携带 JWT）
export function downloadBackup(fileName) {
  return request({
    url: '/Backup/Download/' + encodeURIComponent(fileName),
    method: 'get',
    responseType: 'blob'
  })
}
