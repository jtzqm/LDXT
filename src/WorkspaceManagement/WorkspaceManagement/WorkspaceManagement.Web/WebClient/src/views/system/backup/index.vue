<template>
  <div class="app-container">
    <!-- 状态说明 -->
    <el-alert
      title="备份管理说明"
      type="info"
      :closable="false"
      show-icon
      style="margin-bottom: 15px;"
    >
      <div slot="description">
        备份文件保存在服务器的备份目录中，可下载留存。恢复操作会覆盖当前全部数据，执行前系统会自动生成一份安全快照。
        定时备份通过后端的环境变量配置，修改后需重启后端服务生效。
      </div>
    </el-alert>

    <!-- 状态卡片 -->
    <el-row :gutter="20" style="margin-bottom: 15px;">
      <el-col :span="6">
        <el-card shadow="never">
          <div class="stat-label">数据库</div>
          <div class="stat-value">{{ status.databaseName || '-' }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never">
          <div class="stat-label">备份文件数</div>
          <div class="stat-value">{{ status.fileCount || 0 }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never">
          <div class="stat-label">最近备份时间</div>
          <div class="stat-value stat-time">{{ status.lastBackupTime || '暂无' }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never">
          <div class="stat-label">定时备份</div>
          <div class="stat-value">
            <el-tag :type="status.schedulerEnabled ? 'success' : 'info'" size="small">
              {{ status.schedulerEnabled ? '已开启' : '未开启' }}
            </el-tag>
          </div>
          <div class="stat-hint">{{ status.message }}</div>
        </el-card>
      </el-col>
    </el-row>

    <!-- 操作按钮 -->
    <el-row :gutter="10" class="mb8">
      <el-col :span="1.5">
        <el-button type="primary" icon="el-icon-plus" size="mini" :loading="creating" @click="handleCreate">立即备份</el-button>
      </el-col>
      <el-col :span="1.5">
        <el-button icon="el-icon-refresh" size="mini" @click="loadData">刷新</el-button>
      </el-col>
    </el-row>

    <!-- 备份列表 -->
    <el-table v-loading="loading" :data="backupList" border size="small">
      <el-table-column label="文件名" prop="name" min-width="280" show-overflow-tooltip />
      <el-table-column label="类型" width="110" align="center">
        <template slot-scope="scope">
          <el-tag :type="scope.row.kind === 'safety' ? 'warning' : (scope.row.kind === 'auto' ? 'success' : '')" size="mini">
            {{ scope.row.kindText }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column label="大小" prop="sizeText" width="100" align="center" />
      <el-table-column label="备份时间" prop="createdAt" width="170" align="center" />
      <el-table-column label="操作" width="220" align="center" fixed="right">
        <template slot-scope="scope">
          <el-button type="text" icon="el-icon-download" size="mini" @click="handleDownload(scope.row)">下载</el-button>
          <el-button type="text" icon="el-icon-upload2" size="mini" style="color:#E6A23C" @click="handleRestore(scope.row)">恢复</el-button>
          <el-button type="text" icon="el-icon-delete" size="mini" style="color:#F56C6C" @click="handleDelete(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 恢复对话框：二次确认 -->
    <el-dialog title="危险操作：恢复数据库备份" :visible.sync="restoreOpen" width="520px" :close-on-click-modal="false">
      <el-alert
        title="此操作会覆盖当前数据库中的全部数据，且不可撤销！"
        type="error"
        :closable="false"
        show-icon
      />
      <div style="margin-top: 15px; line-height: 1.8;">
        <p>即将恢复的备份文件：<strong>{{ restoring.name }}</strong></p>
        <p>备份时间：{{ restoring.createdAt }}</p>
        <p>系统会先自动生成一份恢复前安全快照，再进行恢复。恢复完成后所有在线用户需重新登录。</p>
      </div>
      <div style="margin-top: 15px;">
        <label>请输入 <strong style="color:#F56C6C">RESTORE</strong> 以确认操作：</label>
        <el-input v-model="confirmText" placeholder="请输入 RESTORE" style="margin-top: 8px;" />
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="restoreOpen = false">取消</el-button>
        <el-button type="danger" :loading="restoring2" :disabled="confirmText.trim().toUpperCase() !== 'RESTORE'" @click="doRestore">确认恢复</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getBackupStatus,
  listBackups,
  createBackup,
  deleteBackup,
  restoreBackup,
  downloadBackup
} from '@/api/system/backup'

export default {
  name: 'Backup',
  data() {
    return {
      loading: false,
      creating: false,
      backupList: [],
      status: {},
      restoreOpen: false,
      restoring: {},
      confirmText: '',
      restoring2: false
    }
  },
  created() {
    this.loadData()
  },
  methods: {
    loadData() {
      this.loading = true
      Promise.all([getBackupStatus(), listBackups()])
        .then(([statusRes, listRes]) => {
          this.status = statusRes.data || {}
          this.backupList = listRes.data || []
        })
        .finally(() => {
          this.loading = false
        })
    },
    handleCreate() {
      this.$modal.confirm('确定要立即创建一份数据库备份吗？').then(() => {
        this.creating = true
        createBackup()
          .then(res => {
            this.$modal.msgSuccess('备份创建成功')
            this.loadData()
          })
          .finally(() => {
            this.creating = false
          })
      }).catch(() => {})
    },
    handleDownload(row) {
      this.$modal.loading('正在下载...')
      downloadBackup(row.name)
        .then(res => {
          const blob = new Blob([res])
          const url = window.URL.createObjectURL(blob)
          const a = document.createElement('a')
          a.href = url
          a.download = row.name
          a.click()
          window.URL.revokeObjectURL(url)
          this.$modal.closeLoading()
        })
        .catch(() => {
          this.$modal.closeLoading()
          this.$modal.msgError('下载失败')
        })
    },
    handleDelete(row) {
      this.$modal.confirm('确定要删除备份 "' + row.name + '" 吗？删除后不可恢复。').then(() => {
        deleteBackup(row.name).then(() => {
          this.$modal.msgSuccess('删除成功')
          this.loadData()
        })
      }).catch(() => {})
    },
    handleRestore(row) {
      this.restoring = row
      this.confirmText = ''
      this.restoreOpen = true
    },
    doRestore() {
      if (this.confirmText.trim().toUpperCase() !== 'RESTORE') {
        this.$modal.msgError('请输入 RESTORE 确认操作')
        return
      }
      this.restoring2 = true
      restoreBackup(this.restoring.name, this.confirmText.trim())
        .then(() => {
          this.$modal.msgSuccess('数据库恢复成功，请重新登录')
          this.restoreOpen = false
          // 恢复后会话中的连接已失效，提示重新登录
          setTimeout(() => {
            this.$store.dispatch('LogOut').then(() => {
              location.reload()
            })
          }, 1500)
        })
        .finally(() => {
          this.restoring2 = false
        })
    }
  }
}
</script>

<style scoped>
.stat-label {
  font-size: 13px;
  color: #909399;
  margin-bottom: 8px;
}
.stat-value {
  font-size: 18px;
  font-weight: bold;
  color: #303133;
  word-break: break-all;
}
.stat-time {
  font-size: 14px;
}
.stat-hint {
  font-size: 12px;
  color: #909399;
  margin-top: 5px;
  line-height: 1.4;
}
</style>
