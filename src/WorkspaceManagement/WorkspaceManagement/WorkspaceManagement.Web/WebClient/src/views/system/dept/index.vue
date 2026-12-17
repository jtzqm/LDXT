<template>
  <div class="app-container">
    <el-row :gutter="20">
      <el-col :span="24" :xs="24">

        <el-row :gutter="10" class="mb8">

          <el-col :span="1.5">
            <el-button
              type="primary"
              plain
              icon="el-icon-search"
              size="mini"
              @click="handleQuery"
            >刷新</el-button>
          </el-col>

          <el-col :span="1.5">
            <el-button
              type="primary"
              plain
              icon="el-icon-plus"
              size="mini"
              @click="handleAdd"
              v-hasPermi="['401']"
            >新增</el-button>
          </el-col>
 
          <!-- <el-col :span="1.5">
            <el-button
              type="danger"
              plain
              icon="el-icon-delete"
              size="mini"
              :disabled="multiple"
              @click="handleDeleteMany"
              v-hasPermi="['303']"
            >删除</el-button>
          </el-col> -->

        

          <right-toolbar :showSearch.sync="showSearch" @queryTable="getDeptsList" ></right-toolbar>
        </el-row>

        <el-table v-loading="loading"  size="mini"  stripe highlight-current-row border :data="deptList" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
          <el-table-column label="公司名称" align="center" key="companyName" prop="companyName" />
          <el-table-column label="部门名称" align="center" key="departmentName" prop="departmentName" />
          <el-table-column label="主管人" align="center" key="mangerUserName" prop="mangerUserName" :show-overflow-tooltip="true"   />
          <el-table-column label="备注信息" align="center" prop="remarks" >
          </el-table-column>
          <el-table-column
            label="操作"
            align="center"
            width="160"
            class-name="small-padding fixed-width"
          >
          <!-- <template slot-scope="scope" v-if="scope.row.userId !== 1"> -->
            <template slot-scope="scope" >
              <el-button
                size="mini"
                type="text"
                icon="el-icon-edit"
                @click="handleUpdate(scope.row)"
                v-hasPermi="['402']"
              >修改</el-button>
              <el-button
                size="mini"
                type="text"
                icon="el-icon-delete"
                @click="handleDelete(scope.row)"
                v-hasPermi="['403']"
             >删除</el-button>
            </template>
          </el-table-column>
        </el-table>

        <pagination
          v-show="total>0"
          :total="total"
          :page.sync="queryParams.pageNum"
          :limit.sync="queryParams.pageSize"
          @pagination="getDeptsList"
        />
      </el-col>
    </el-row>

    <!-- 添加或修改配置对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="700px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="80px" >

        <el-form-item label="公司名称" prop="companyId" >
          <el-select v-model="form.companyId"   @change="companyChange"  clearable  filterable placeholder="请选择所属公司">
            <el-option
             v-for="item in allCompanys"
              :key="item.companyName"
              :label="item.companyName"
              :value="item.id"
             >
            </el-option>
          </el-select>
        </el-form-item>

        <el-form-item  label="部门名称" prop="departmentName">
          <el-input   required size="large" v-model="form.departmentName" placeholder="请输入部门名称" maxlength="25" />
        </el-form-item>
        <el-form-item label="主管人" prop="mangerUserId" >
          <el-select v-model="form.mangerUserId" clearable  filterable placeholder="请选择主管人">
            <el-option
             v-for="item in userRestaurants"
              :key="item.value"
              :label="item.label"
              :value="item.value">
            </el-option>
          </el-select>
        </el-form-item>
        
        <el-form-item  label="备注信息" prop="remarks">
          <el-input   size="large" v-model="form.remarks" placeholder="备注" maxlength="25" />
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm">确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 用户导入对话框 -->
    <el-dialog :title="upload.title" :visible.sync="upload.open" width="400px" append-to-body>
      <el-upload
        ref="upload"
        :limit="1"
        accept=".xlsx, .xls"
        :headers="upload.headers"
        :action="upload.url + '?updateSupport=' + upload.updateSupport"
        :disabled="upload.isUploading"
        :on-progress="handleFileUploadProgress"
        :on-success="handleFileSuccess"
        :auto-upload="false"
        drag
      >
        <i class="el-icon-upload"></i>
        <div class="el-upload__text">将文件拖到此处，或<em>点击上传</em></div>
        <div class="el-upload__tip text-center" slot="tip">
          <div class="el-upload__tip" slot="tip">
            <el-checkbox v-model="upload.updateSupport" /> 是否更新已经存在的用户数据
          </div>
          <span>仅允许导入xls、xlsx格式文件。</span>
          <el-link type="primary" :underline="false" style="font-size:12px;vertical-align: baseline;" @click="importTemplate">下载模板</el-link>
        </div>
      </el-upload>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitFileForm">确 定</el-button>
        <el-button @click="upload.open = false">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { allUsers,companyUsers } from "@/api/system/user";
import { getToken } from "@/utils/auth";
import Treeselect from "@riophae/vue-treeselect";
import "@riophae/vue-treeselect/dist/vue-treeselect.css";
import { getDepts,getDept,  delDept, addDept, updateDept, listDeptExcludeChild } from "@/api/system/dept";
import { getall } from "@/api/system/company";

export default {
  name: "User",
  components: { Treeselect },
  data() {
    return {
      allCompanys:[],
      currentUser:null,
      //所有角色
      allRoles:[],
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
      deptList: null,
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
      form: {
        companyId: undefined,
        departmentName: undefined,
        mangerUserId: undefined,
        remarks: undefined,
      },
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
      },
      // 列信息
      columns: [
        { key: 0, label: `用户账号`, visible: true },
        { key: 1, label: `用户名称`, visible: true },
        { key: 2, label: `角色`, visible: true },
        { key: 3, label: `手机号码`, visible: true },
        { key: 4, label: `创建时间`, visible: true },
        { key: 5, label: `备注信息`, visible: true }
      ],
      // 表单校验
      rules: {
        companyId:[
         { required: true, message: "公司不能为空", trigger: "blur" },
        ],
        departmentName: [
          { required: true, message: "部门名称不能为空", trigger: "blur" },
          { min: 2, max: 20, message: '部门名称长度必须介于 2 和 20 之间', trigger: 'blur' }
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
      },
      userRestaurants:[],
    };
  },
  watch: {
    // 根据名称筛选部门树
    deptName(val) {
      this.$refs.tree.filter(val);
    }
  },
  created() {
    this.getAllUser();
    this.getDeptsList();
    this.getallCompanys();
    // this.getDeptTree();
    //this.getConfigKey("sys.user.initPassword").then(response => {
    //  this.initPassword = response.msg;
   // });
  },
  methods: {
    companyChange(value){
      this.userRestaurants=[];
      this.form.mangerUserId=undefined;
      companyUsers(value).then(response=>{
        this.userRestaurants=response.data.map(function(o){
            return {
              label: o.userName,
              value: o.id,
            }
          });
      })
    },
    getallCompanys(){
      getall().then (response=>{
        if(response.code==200){
         this. allCompanys=response.data;
        }
      })
    },

     getAllUser(){
      allUsers().then(response=>{
          this.userRestaurants=response.data.map(function(o){
            return {
              label: o.userName,
              value: o.id,
            }
          });
          console.log(" userRestaurants", this.userRestaurants)
      }).catch((error)=>{
        this.$modal.msgError("获取用户失败");
      })
     },


    /** 查询部门列表 */
    getDeptsList() {
      this.loading = true;
      getDepts(this.queryParams).then(response => {
          this.deptList = response.data.data;
          this.total = response.data.dataTotal;
          this.loading = false;
        }
      ).catch((error)=>{
        this.loading = false;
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
      this.$modal.confirm('确认要"' + text + '""' + row.userName + '"用户吗？').then(function() {
        return changeUserStatus(row.userId, row.status);
      }).then(() => {
        this.$modal.msgSuccess(text + "成功");
      }).catch(function() {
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
      this.getDeptsList();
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
        case "handleAuthRole":
          this.handleAuthRole(row);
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
      getDept(row.id ).then(response => {
        this.form = response.data;
        // this.postOptions = response.posts;
        // this.roleOptions = response.roles;
        // this.$set(this.form, "postIds", response.postIds);
        // this.$set(this.form, "roleIds", response.roleIds);
        this.open = true;
        this.title = "修改";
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
        }).catch(() => {});
    },
    /** 分配角色操作 */
    handleAuthRole: function(row) {
      const userId = row.userId;
      this.$router.push("/system/user-auth/role/" + userId);
    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            updateDept(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getDeptsList();
            }).catch(e=>{
            });
          } else {
            addDept(this.form).then(response=>{
                  if(response.code==200){
                    this.$modal.msgSuccess("添加成功");
                    this.open = false;
                    this.getDeptsList();
                  }
                 }
                 )
          }
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      // const deptIds =[];
      // deptIds.push(row.id);
      this.$modal.confirm('确定要删除改部门吗？').then(function() {
        return delDept(row.id);
      }).then(() => {
        this.$modal.msgSuccess("删除成功");
        this.getDeptsList();
      }).catch(() => {});
    },
    /** 删除按钮操作 */
    handleDeleteMany() {
      // if (this.ids == null || this.ids.length < 1) {
      //   this.$modal.msg("请选择要删除的数据!");
      //   return;
      // }
      // const deptIds = this.ids || [].push(row.id)
      // this.$modal.confirm('确定要删除用户吗？').then(function () {
      //   return delDept(deptIds);
      // }).then(() => {
      //   this.$modal.msgSuccess("删除成功");
      //   this.getDeptsList();
      // }).catch(() => { });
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
      this.getDeptsList();
    },
    // 提交上传文件
    submitFileForm() {
      this.$refs.upload.submit();
    }
  }
};
</script>