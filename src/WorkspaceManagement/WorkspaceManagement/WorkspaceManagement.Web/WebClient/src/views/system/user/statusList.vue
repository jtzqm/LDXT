<template>
  <div class="app-container">
    <el-row :gutter="20">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch" label-width="68px">
          <el-form-item label="用户名称" prop="userName">
            <el-input v-model="queryParams.userName" placeholder="请输入用户名称" clearable style="width: 240px"
              @keyup.enter.native="handleQuery" />
          </el-form-item>
          <el-form-item label="角色" prop="roleId">
            <el-select v-model="queryParams.roleId" placeholder="角色" clearable style="width: 240px">
              <el-option v-for="role in allRoles" :key="role.id" :label="role.roleName" :value="role.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="部门" prop="departmentId">
            <el-select  v-model="queryParams.departmentId" placeholder="部门" clearable>
              <el-option v-for="dept in allDepartments" :key="dept.id" :label="dept.departmentName" :value="dept.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="状态" prop="status">
            <el-select  v-model="queryParams.status" placeholder="状态" clearable>
              <el-option  label="在线" value="1" />
              <el-option  label="接单" value="2" />
              <el-option  label="离线" value="3" />
            </el-select>
          </el-form-item>
  
          <el-form-item>
            <el-button type="primary" icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
            <el-button icon="el-icon-refresh-left" size="mini" @click="resetQuery">重置</el-button>

          </el-form-item>
        </el-form>

        <el-table v-loading="loading" size="mini" stripe highlight-current-row border :data="userList"
          @selection-change="handleSelectionChange">
        
    
          <el-table-column label="用户名称" align="center" key="userName" prop="userName" 
            :show-overflow-tooltip="true" />
          <el-table-column label="角色" align="center" key="roleName" prop="roleName" />
          <el-table-column label="部门" align="center" key="departmentName" prop="departmentName"
            />
          <!-- <el-table-column label="用户昵称" align="center" key="nickName" prop="nickName" v-if="columns[2].visible" :show-overflow-tooltip="true" />
          <el-table-column label="部门" align="center" key="deptName" prop="dept.deptName" v-if="columns[3].visible" :show-overflow-tooltip="true" />
          <el-table-column label="手机号码" align="center" key="phonenumber" prop="phonenumber" v-if="columns[4].visible" width="120" /> -->
          <!-- <el-table-column label="状态" align="center" key="status" v-if="columns[5].visible">
            <template slot-scope="scope">
              <el-switch
                v-model="scope.row.status"
                active-value="0"
                inactive-value="1"
                @change="handleStatusChange(scope.row)"
              ></el-switch>
            </template>
          </el-table-column> -->
          <el-table-column label="创建时间" align="center" prop="createTime" >

            <!-- <template slot-scope="scope">
              <span>{{ parseTime(scope.row.createTime) }}</span>
            </template> -->
          </el-table-column>


          <el-table-column label="用户状态" align="center" prop="userStatus" > </el-table-column>
        </el-table>

        <pagination v-show="total > 0" :total="total" :page.sync="queryParams.pageNum" :limit.sync="queryParams.pageSize"
          @pagination="getList" />
      </el-col>
    </el-row>

    <!-- 添加或修改用户配置对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="700px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="80px">

        <el-form-item label="用户名称" prop="userName">
          <el-input size="large" v-model="form.userName" placeholder="请输入用户名称" maxlength="25" />
        </el-form-item>

        <el-form-item label="用户账号" prop="userCode" required>
          <el-input :disabled="form.id == undefined ? false : true" size="large" v-model="form.userCode"
            placeholder="请输入用户系统账号" maxlength="50" />
        </el-form-item>

        <el-form-item v-if="form.id == undefined" label="用户密码" prop="password">
          <el-input size="large" v-model="form.password" placeholder="请输入用户密码" type="password" maxlength="50"
            show-password />
        </el-form-item>

        <el-form-item label="角色" prop="roleId" required>
          <el-select size="large" v-model="form.roleId" placeholder="角色" clearable style="width: 100%">
            <el-option v-for="role in allRoles" :key="role.id" :label="role.roleName" :value="role.id" />
          </el-select>
        </el-form-item>

        <el-form-item label="部门" prop="departmentId">
          <el-select size="large" v-model="form.departmentId" placeholder="部门" clearable style="width: 100%">
            <el-option v-for="dept in allDepartments" :key="dept.id" :label="dept.departmentName" :value="dept.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注信息" prop="remarks">
          <el-input size="large" v-model="form.remarks" placeholder="备注" maxlength="25" />
        </el-form-item>

        <!-- <el-form-item  v-if="false"   label="etag" prop="lastModifyTag">
          <el-input   size="large" v-model="form.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
        </el-form-item> -->

        <!-- <el-form-item label="手机号码" prop="phoneNo">
              <el-input   size="large" v-model="form.phoneNo" placeholder="请输入手机号码" maxlength="11" />
            </el-form-item> -->

        <!-- <el-col :span="12">
            <el-form-item label="邮箱" prop="email">
              <el-input v-model="form.email" placeholder="请输入邮箱" maxlength="50" />
            </el-form-item>
          </el-col> -->
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm">确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 用户导入对话框 -->
    <el-dialog :title="upload.title" :visible.sync="upload.open" width="400px" append-to-body>
      <el-upload ref="upload" :limit="1" accept=".xlsx, .xls" :headers="upload.headers"
        :action="upload.url + '?updateSupport=' + upload.updateSupport" :disabled="upload.isUploading"
        :on-progress="handleFileUploadProgress" :on-success="handleFileSuccess" :auto-upload="false" drag>
        <i class="el-icon-upload"></i>
        <div class="el-upload__text">将文件拖到此处，或<em>点击上传</em></div>
        <div class="el-upload__tip text-center" slot="tip">
          <div class="el-upload__tip" slot="tip">
            <el-checkbox v-model="upload.updateSupport" /> 是否更新已经存在的用户数据
          </div>
          <span>仅允许导入xls、xlsx格式文件。</span>
          <el-link type="primary" :underline="false" style="font-size:12px;vertical-align: baseline;"
            @click="importTemplate">下载模板</el-link>
        </div>
      </el-upload>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitFileForm">确 定</el-button>
        <el-button @click="upload.open = false">取 消</el-button>
      </div>
    </el-dialog>


    <el-drawer title="员工信息详细" :visible.sync="detailVisiable" size="50%">
      <el-row>
        <el-form :model="empDetailInfo" :inline="true" label-width="120px" label-position="right" class="demo-form-inline"
          ref="empDetailInfo">
          <el-form-item label="姓名" prop="empName">
            <el-input v-model="empDetailInfo.empName" :disabled="true"></el-input>
          </el-form-item>
          <el-form-item label="性别" prop="sex">
            <el-input v-model="empDetailInfo.sex"></el-input>
          </el-form-item>
          <el-form-item label="工号" prop="staffNo">
            <el-input v-model="empDetailInfo.staffNo"></el-input>
          </el-form-item>
          <el-form-item label="手机号" prop="tel">
            <el-input v-model="empDetailInfo.tel"></el-input>
          </el-form-item>
          <el-form-item label="身份证号" prop="idCard">
            <el-input v-model="empDetailInfo.idCard"></el-input>
          </el-form-item>
          <el-form-item label="出生日期" prop="birthday">
            <el-date-picker v-model="empDetailInfo.birthday" type="date" value-format="yyyy-MM-dd" placeholder="选择时间">
            </el-date-picker>
          </el-form-item>

          <el-form-item label="家庭住址" prop="homeAddress">
            <el-input type="textarea" v-model="empDetailInfo.homeAddress"></el-input>
          </el-form-item>
          <!-- <el-form-item label="参加党派时间" prop="CanjiadangpaiTime">
                        <el-date-picker v-model="empDetailInfo.CanjiadangpaiTime"
                                        type="date"
                                        value-format="yyyy-MM-dd"
                                        placeholder="选择时间">
                        </el-date-picker>
                    </el-form-item>
                    <el-form-item label="参加工作时间" prop="CanjiagongzuoTime">
                        <el-date-picker v-model="empDetailInfo.CanjiagongzuoTime"
                                        type="date"
                                        value-format="yyyy-MM-dd"
                                        placeholder="选择时间">
                        </el-date-picker>
                    </el-form-item> -->
          <!-- <el-form-item label="民族" prop="Nationality">
                        <el-autocomplete class="inline-input"
                                         v-model="empDetailInfo.Nationality"
                                         :fetch-suggestions="querySearchNationality"
                                         placeholder="请输入民族"
                                         :trigger-on-focus="false"></el-autocomplete>
                    </el-form-item> -->
          <!-- <el-form-item label="婚姻" prop="HunyinStatus">
                        <el-input v-model="empDetailInfo.HunyinStatus"></el-input>
                    </el-form-item>
                    <el-form-item label="健康状况" prop="HealthStatus">
                        <el-input v-model="empDetailInfo.HealthStatus"></el-input>
                    </el-form-item>
                    <el-form-item label="岗位类别" prop="GangweiType">
                        <el-input v-model="empDetailInfo.GangweiType"></el-input>
                    </el-form-item>
                    <el-form-item label="岗位等级" prop="GangweiType">
                        <el-input v-model="empDetailInfo.GangweiLevel"></el-input>
                    </el-form-item> -->
        </el-form>
      </el-row>
      <el-row style="text-align:right">
        <el-button type="primary" size="small" @click="saveDetailInfo">保存</el-button>
        <el-button size="small" @click="detailVisiable = false">取消</el-button>
      </el-row>


    </el-drawer>

  </div>
</template>

<script>
import { listUser, getUser, delUser, addUser, updateUser, resetUserPwd, getUserDetail, addUserDetail, updateUserDetail, changeUserStatus, deptTreeSelect,listUserStatus } from "@/api/system/user";
import { getToken } from "@/utils/auth";
import Treeselect from "@riophae/vue-treeselect";
import "@riophae/vue-treeselect/dist/vue-treeselect.css";

import { listRole } from "@/api/system/role";
import { allDepts } from "@/api/system/dept";

//import store from '@/store'
export default {
  name: "User",
  // dicts: ['sys_normal_disable', 'sys_user_sex'],
  components: { Treeselect },
  data() {
    return {
      //  userPermission:[],
      //sys_user_sex 字典
      user_sex: [{ lable: "男", value: "1" }, { lable: "女", value: "2" }],

      currentUser: null,

      //所有角色
      allRoles: [],

      //所有部门
      allDepartments:[],

      //用户详细开始
      detailVisiable: false,
      empDetailInfo: {
        id: 0,
        userId: "",
        empName: "",
        staffNo: "",
        idCard: "",
        homeAddress: "",
        tel: "",
        birthday: "",
        sex: "",
        deleted: false
      },
      //用户详细结束

      // 遮罩层
      loading: true,
      // 选中数组
      ids: [],
      // 非单个禁用
      single: true,
      // 非多个禁用
      multiple: true,
      // 显示搜索条件
      showSearch: true,
      // 总条数
      total: 0,
      // 用户表格数据
      userList: null,
      // 弹出层标题
      title: "",
      // 部门树选项
      deptOptions: undefined,
      // 是否显示弹出层
      open: false,
      // 部门名称
      deptName: undefined,
      // 默认密码
      initPassword: undefined,
      // 日期范围
      dateRange: [],
      // 岗位选项
      postOptions: [],
      // 角色选项
      roleOptions: [],
      // 表单参数
      form: {},
      defaultProps: {
        children: "children",
        label: "label"
      },
      // 用户导入参数
      upload: {
        // 是否显示弹出层（用户导入）
        open: false,
        // 弹出层标题（用户导入）
        title: "",
        // 是否禁用上传
        isUploading: false,
        // 是否更新已经存在的用户数据
        updateSupport: 0,
        // 设置上传的请求头部
        headers: { Authorization: "Bearer " + getToken() },
        // 上传的地址
        url: process.env.VUE_APP_BASE_API + "/system/user/importData"
      },
      // 查询参数
      queryParams: {
        pageNum: 1,
        pageSize: 10,
        userName: undefined,
        roleId: "",
        departmentId: "",
        status:'',

      },
      // 列信息
      columns: [
        { key: 0, label: `用户账号`, visible: true },
        { key: 1, label: `用户名称`, visible: true },
        { key: 2, label: `角色`, visible: true },
        { key: 3, label: `部门`, visible: true },
        { key: 4, label: `创建时间`, visible: true },
        { key: 5, label: `备注信息`, visible: true }
      ],
      // 表单校验
      rules: {
        userName: [
          { required: true, message: "用户名称不能为空", trigger: "blur" },
          { min: 2, max: 20, message: '用户名称长度必须介于 2 和 20 之间', trigger: 'blur' }
        ],
        userCode: [
          { required: true, message: "用户账号不能为空", trigger: "blur" }
        ],
        password: [
          { required: true, message: "用户密码不能为空", trigger: "blur" },
          { min: 5, max: 20, message: '用户密码长度必须介于 5 和 20 之间', trigger: 'blur' }
        ],
        roleId: [
          { required: true, message: "请选择角色", trigger: "blur" },
        ],
        email: [
          {
            type: "email",
            message: "请输入正确的邮箱地址",
            trigger: ["blur", "change"]
          }
        ],
        phoneNo: [
          {
            pattern: /^1[3|4|5|6|7|8|9][0-9]\d{8}$/,
            message: "请输入正确的手机号码",
            trigger: "blur"
          }
        ]
      }
    };
  },
  watch: {
    // 根据名称筛选部门树
    deptName(val) {
      this.$refs.tree.filter(val);
    }
  },
  created() {
    this.getList();
    this.getAllRoles();
    this.getAllDepts();
    //this.userPermission=store.getters.permissions;

    // this.getDeptTree();
    //this.getConfigKey("sys.user.initPassword").then(response => {
    //  this.initPassword = response.msg;
    // });
  },
  methods: {
    /** 保存用户详细 */
    saveDetailInfo() {
      console.log("save")
      if (this.empDetailInfo.id == 0 || this.empDetailInfo.id == null) {
        // add
        addUserDetail(this.empDetailInfo).then(rst => {
          this.$modal.msgSuccess("数据更新成功");
        }).catch(e => {
          this.$modal.msgError("更新用户详细数据失败");
        })

      }
      else {
        //update
        updateUserDetail(this.empDetailInfo).then(rst => {
          this.$modal.msgSuccess("数据更新成功");
        }).catch(e => {
          this.$modal.msgError("更新用户详细数据失败");
        })
      }
    },
    showDetail(row) {
      this.empDetailInfoReset();
      this.empDetailInfo.empName = row.userName;
      this.empDetailInfo.userId = row.id;
      getUserDetail(row.id).then(rst => {
        if (rst.data != null) {
          this.empDetailInfo = rst.data;
          this.empDetailInfo.empName = row.userName;
        }
        this.detailVisiable = true;
      }).catch(e => {
        console.log(e);
        this.$modal.msgError("获取用户详细数据失败");
      })
    },

    empDetailInfoReset() {
      this.empDetailInfo = {
        id: 0,
        userId: "",
        empName: "",
        staffNo: "",
        idCard: "",
        homeAddress: "",
        tel: "",
        birthday: "",
        sex: "",
        deleted: false
      }
    },

    /** 查询用户列表 */
    getList() {
      this.loading = true;
      listUserStatus(this.queryParams).then(response => {
        this.userList = response.data;
        this.total = response.dataTotal;
        this.loading = false;
      }
      ).catch((error) => {

        this.loading = false;
      });
    },
    /** 查询所有角色 */
    getAllRoles() {
      listRole().then(response => {
        if (response.code == 200 && response.data != null) {
          this.allRoles = response.data;
        }
      }).catch((error) => { console.log("查询角色失败") })
    },
    getAllDepts() {
      allDepts().then(rst=>{
        if (rst.code==200 && rst.data!=null){
          this.allDepartments=rst.data;
        }
      });
    },

    /** 查询部门下拉树结构 */
    getDeptTree() {
      deptTreeSelect().then(response => {
        this.deptOptions = response.data;
      });
    },
    // 筛选节点
    filterNode(value, data) {
      if (!value) return true;
      return data.label.indexOf(value) !== -1;
    },
    // 节点单击事件
    handleNodeClick(data) {
      this.queryParams.deptId = data.id;
      this.handleQuery();
    },
    // 用户状态修改
    handleStatusChange(row) {
      let text = row.status === "0" ? "启用" : "停用";
      this.$modal.confirm('确认要"' + text + '""' + row.userName + '"用户吗？').then(function () {
        return changeUserStatus(row.userId, row.status);
      }).then(() => {
        this.$modal.msgSuccess(text + "成功");
      }).catch(function () {
        row.status = row.status === "0" ? "1" : "0";
      });
    },
    // 取消按钮
    cancel() {
      this.open = false;
      this.reset();
    },
    // 表单重置
    reset() {
      this.form = {
        userId: undefined,
        roleId: "",
        userName: undefined,
        userCode: undefined,
        password: undefined,
        phoneNo: undefined,
        // email: undefined,
        // sex: undefined,
        // status: "0",
        // remark: undefined,
        // postIds: [],
        // roleIds: []
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum = 1;
      this.getList();
    },
    /** 重置按钮操作 */
    resetQuery() {
      this.dateRange = [];
      this.resetForm("queryForm");
      this.queryParams.deptId = undefined;
      this.$refs.tree.setCurrentKey(null);
      this.handleQuery();
    },
    // 多选框选中数据
    handleSelectionChange(selection) {
      this.ids = selection.map(item => item.id);
      this.single = selection.length != 1;
      this.multiple = !selection.length;
    },
    // 更多操作触发
    handleCommand(command, row) {
      switch (command) {
        case "handleResetPwd":
          this.handleResetPwd(row);
          break;
        case "showDetail":
          this.showDetail(row);
          break;
        default:
          break;
      }
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
      this.open = true;
      this.title = "添加用户";
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.reset();
      const usercode = row.userCode;
      getUser(usercode).then(response => {
        this.form = response.data;
        // this.postOptions = response.posts;
        // this.roleOptions = response.roles;
        // this.$set(this.form, "postIds", response.postIds);
        // this.$set(this.form, "roleIds", response.roleIds);
        this.open = true;
        this.title = "修改用户";
        //this.form.password = "";
      });
    },
    /** 重置密码按钮操作 */
    handleResetPwd(row) {
      this.$prompt('请输入"' + row.userName + '"的新密码', "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        closeOnClickModal: false,
        inputPattern: /^.{5,20}$/,
        inputErrorMessage: "用户密码长度必须介于 5 和 20 之间"
      }).then(({ value }) => {
        resetUserPwd(row.id, value).then(response => {
          this.$modal.msgSuccess("修改成功，新密码是：" + value);
        });
      }).catch(() => { });
    },
    /** 分配角色操作 */
    handleAuthRole: function (row) {
      const userId = row.userId;
      this.$router.push("/system/user-auth/role/" + userId);
    },
    /** 提交按钮 */
    submitForm: function () {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            updateUser(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
            }).catch(e => {
            });
          } else {
            getUser(this.form.userCode).then(res => {
              if (res.data == null) {
                console.log(this.form)
                addUser(this.form).then(response => {
                  if (response.code == 200) {
                    this.$modal.msgSuccess("用户添加成功");
                    this.open = false;
                    this.getList();
                  }
                }
                )
              }
              else {
                this.$modal.msgError("账号已经存在", true);
              }
            }).catch(error => { })

          }
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      const userIds = [];
      userIds.push(row.id);
      this.$modal.confirm('确定要删除用户吗？').then(function () {
        return delUser(userIds);
      }).then(() => {
        this.$modal.msgSuccess("删除成功");
        this.getList();
      }).catch(() => { });
    },
    /** 删除按钮操作 */
    handleDeleteMany() {
      if (this.ids == null || this.ids.length < 1) {
        this.$modal.msg("请选择要删除的数据!");
        return;
      }
      const userIds = this.ids || [].push(row.id)
      this.$modal.confirm('确定要删除用户吗？').then(function () {
        return delUser(userIds);
      }).then(() => {
        this.$modal.msgSuccess("删除成功");
        this.getList();
      }).catch(() => { });
    },
    /** 导出按钮操作 */
    handleExport() {
      this.download('system/user/export', {
        ...this.queryParams
      }, `user_${new Date().getTime()}.xlsx`)
    },
    /** 导入按钮操作 */
    handleImport() {
      this.upload.title = "用户导入";
      this.upload.open = true;
    },
    /** 下载模板操作 */
    importTemplate() {
      this.download('system/user/importTemplate', {
      }, `user_template_${new Date().getTime()}.xlsx`)
    },
    // 文件上传中处理
    handleFileUploadProgress(event, file, fileList) {
      this.upload.isUploading = true;
    },
    // 文件上传成功处理
    handleFileSuccess(response, file, fileList) {
      this.upload.open = false;
      this.upload.isUploading = false;
      this.$refs.upload.clearFiles();
      this.$alert("<div style='overflow: auto;overflow-x: hidden;max-height: 70vh;padding: 10px 20px 0;'>" + response.msg + "</div>", "导入结果", { dangerouslyUseHTMLString: true });
      this.getList();
    },
    // 提交上传文件
    submitFileForm() {
      this.$refs.upload.submit();
    }
  }
};
</script>