<template>
    <div class="app-container">
      <el-row :gutter="18">
        <el-col :span="24" :xs="24">
          <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch" label-width="98px">
            <el-form-item label="合作商名称" prop="name">
              <el-input
                v-model="queryParams.name"
                placeholder="请输入客户名称"
                clearable
                style="width: 240px"
                @keyup.enter.native="handleQuery"
              />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" icon="el-icon-search" size="small" @click="handleQuery">搜索</el-button>
            </el-form-item>
          </el-form>
  
          <el-row :gutter="10" class="mb8">
            <el-col :span="1.5">
              <el-button
                type="primary"
                plain
                icon="el-icon-plus"
                size="mini"
                @click="handleAdd"
                v-hasPermi="['1501']"
              >新增</el-button>
            </el-col>
   
            <el-col :span="1.5">
              <el-button
                type="danger"
                plain
                icon="el-icon-delete"
                size="mini"
                :disabled="multiple"
                @click="handleDeleteMany"
                v-hasPermi="['1503']"
              >删除</el-button>
            </el-col>
  
      <!--  :columns="columns" -->
            <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
          </el-row>
  
          <el-table v-loading="loading"  size="mini"  stripe highlight-current-row border :data="customerList" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
            <el-table-column label="Id"    align="center"  v-if="false" key="Id" prop="id" width="244"  />
            <el-table-column label="合作商名称" align="center" key="name" prop="name"  :show-overflow-tooltip="true" />
            <el-table-column label="所属公司" align="center" key="companyName" prop="companyName"  :show-overflow-tooltip="true" />
            <el-table-column label="管理人" align="center" key="partnerAdmin" prop="partnerAdmin"     />
            <el-table-column label="管理人电话" align="center" key="partnerAdminTel" prop="partnerAdminTel"      />
            <el-table-column label="对接人" align="center" key="partnerContact" prop="partnerContact"  > </el-table-column>
            <el-table-column label="对接人电话" align="center" key="partnerContactTel" prop="partnerContactTel"  > </el-table-column>
            <el-table-column label="我方负责人" align="center" key="managerUserName" prop="managerUserName"  > </el-table-column>
            <el-table-column label="备注" align="center" key="remarks" prop="remarks"  > </el-table-column>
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
                  v-hasPermi="['1502']"
                >修改</el-button>
                <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-delete"
                  @click="handleDelete(scope.row)"
                  v-hasPermi="['1503']"
               >删除</el-button>
              </template>
            </el-table-column>
          </el-table>
  
          <pagination
            v-show="total>0"
            :total="total"
            :page.sync="queryParams.pageNum"
            :limit.sync="queryParams.pageSize"
            @pagination="getList"
          />
        </el-col>
      </el-row>
  
      <!-- 添加或修改对话框 -->
      <el-dialog  :close-on-click-modal="false"  :title="title" :visible.sync="open" width="700px" append-to-body>
        <el-form ref="form" :model="form" :rules="rules" label-width="160px" >
  
          <el-form-item  label="合作商名称" prop="name" required>
            <el-input   size="large" v-model="form.name" placeholder="请输入合作商名称" maxlength="50" />
          </el-form-item>

          <el-form-item  label="所属公司" prop="companyId" required>
            <el-select size="large" v-model="form.companyId" placeholder="公司"  clearable style="width: 100%">
            <el-option v-for="dept in allCompanys" :key="dept.companyName" :label="dept.companyName" :value="dept.id" />
          </el-select>
          </el-form-item>

          <el-form-item  label="管理人" prop="partnerAdmin" >
            <el-input   size="large" v-model="form.partnerAdmin" placeholder="请输入管理人"    />
          </el-form-item>

          <el-form-item  label="管理人电话" prop="partnerAdminTel" >
            <el-input   size="large" v-model="form.partnerAdminTel" placeholder="请输入管理人电话" maxlength="50" />
          </el-form-item>

          <el-form-item  label="联系人" prop="partnerContact" >
            <el-input   size="large" v-model="form.partnerContact" placeholder="请输入管理人电话" maxlength="50" />
          </el-form-item>

          <el-form-item  label="联系人电话" prop="partnerContactTel" >
            <el-input   size="large" v-model="form.partnerContactTel" placeholder="请输入管理人电话" maxlength="50" />
          </el-form-item>

          <el-form-item  label="我方负责人" prop="partnerContactTel" >
            <el-select   clearable  filterable     style="width: 100%" v-model="form.managerUserId"  placeholder="请选择">
               <el-option-group    v-for="group in deptUsersOptions"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
          </el-form-item>

          <el-form-item  label="备注" prop="remarks" >
            <el-input   size="large" v-model="form.remarks" placeholder="请输入客户名称" maxlength="50" />
          </el-form-item>

         
          <!-- <el-form-item  label="是否读取二维码等级" prop="readLevel" required>
            <el-radio v-model="form.readLevel" :label="true">需要读取</el-radio>
            <el-radio v-model="form.readLevel" :label="false">不需读取</el-radio>
          </el-form-item> -->

          <!-- <el-form-item  v-if="form.id != undefined" label="程序集" prop="assemblyPath" >
            <el-input   :disabled="true"  size="large" v-model="form.assemblyPath" placeholder="" maxlength="25" />
          </el-form-item>
  -->


          <!-- <el-form-item  v-if="false"   label="etag" prop="lastModifyTag">
            <el-input   size="large" v-model="form.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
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
  
    
    </div>
  </template>
  
  <script>
  import { getPartnerList, getById, update, create, deletepartner } from "@/api/partner/partner";
  import { getToken } from "@/utils/auth";
  import { deptUsers } from "@/api/system/dept";
  import { getall as getCompanyAll } from "@/api/system/company";
  
  export default {
    name: "Partner",
   // dicts: ['sys_normal_disable', 'sys_user_sex'],

    data() {
      return {
        allCompanys: [],
      //部门用户列表
      deptUsersOptions:[],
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
        customerList: null,
        // 弹出层标题
        title: "",
       
        // 是否显示弹出层
        open: false,
        
        // 表单参数
        form: {},
        defaultProps: {
          children: "children",
          label: "label"
        },
 
        // 查询参数
        queryParams: {
          pageNum: 1,
          pageSize: 10,
          name: undefined,
        },
       
        // 表单校验
        rules: {
          name: [
            { required: true, message: "合作商名称不能为空", trigger: "blur" },
          ],
          seq: [
            { required: true, message: "排列号不能为空", trigger: "blur" }
          ],
          snLength: [
            { required: true, message: "流水号长度不能为空", trigger: "blur" },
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
          ],
          companyId:[
            { required: true, message: "请选择公司", trigger: "blur" }

          ]
        }
      };
    },
    watch: {
    
    },
    created() {
      this.getList();
      this.getDeptUsers();
      this.getallCompany();
    },
    methods: {
      getallCompany(){
      getCompanyAll().then(rst=>{
        if(rst.code==200){
          this.allCompanys=rst.data;
        }
      })
    },
      /** 查询用户列表 */
      getList() {
        this.loading = true;
        getPartnerList(this.queryParams).then(response => {
            this.customerList = response.data.data;
            this.total = response.data.dataTotal;
            this.loading = false;
          }
        ).catch((error)=>{
          this.loading = false;
          this.$modal.msgError("获取数据失败");
        });
      },
     
      getDeptUsers(){
        deptUsers().then(rsp=>{
          if(rsp.code==200){
            this.deptUsersOptions=rsp.data;
          }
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
     
      // 取消按钮
      cancel() {
        this.open = false;
        this.reset();
      },
      // 表单重置
      reset() {
        this.form = {
          id: undefined,
          customerName: "",
          remarkInfo: undefined,
          seq: undefined,
          snLength: undefined,
          readLevel: undefined,
          assemblyPath:undefined,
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
        const id = row.id ;
        console.log("row",row)
        getById(id).then(response => {
          this.form = response.data;
          this.open = true;
          this.title = "修改客户";
        });
      },
    

      /** 提交按钮 */
      submitForm: function() {
        this.$refs["form"].validate(valid => {
          if (valid) {
            if (this.form.id != undefined) {
              let webClientUpdate={
                id:this.form.id,
                customerName:this.form.customerName,
                remarkInfo:this.form.remarkInfo,
                seq:this.form.seq,
                snLength:this.form.snLength,
                readLevel:this.form.readLevel,
                lastModifyTag:this.form.lastModifyTag,
              }
              update(this.form).then(response => {
                this.$modal.msgSuccess("修改成功");
                this.open = false;
                this.getList();
              }).catch(e=>{
              });
            } else {
              create(this.form).then(rsp=>{
                if(rsp.code==200){
                      this.$modal.msgSuccess("添加成功");
                      this.open = false;
                      this.getList();
                    }
              }).catch(e=>{
                this.$modal.msgError("添加失败");
              })
            }
          }
        });
      },
      /** 删除按钮操作 */
      handleDelete(row) {
        const delIds =[];
        delIds.push(row.id);
        this.$modal.confirm('确定要删除改数据吗？').then(function() {
          return deletepartner(delIds);
        }).then(() => {
          this.$modal.msgSuccess("删除成功");
          this.getList();
        }).catch(() => {});
      },
      /** 删除按钮操作 */
      handleDeleteMany() {
        if (this.ids == null || this.ids.length < 1) {
          this.$modal.msg("请选择要删除的数据!");
          return;
        }
        const delIds = this.ids || [].push(row.id)
        this.$modal.confirm('确定要删除吗？').then(function () {
          return deletepartner(delIds);
        }).then(() => {
          this.$modal.msgSuccess("删除成功");
          this.getList();
        })
      },
      /** 导出按钮操作 */
      handleExport() {
        this.download('system/user/export', {
          ...this.queryParams
        }, `user_${new Date().getTime()}.xlsx`)
      },

  
      // 提交上传文件
      submitFileForm() {
        this.$refs.upload.submit();
      }
    }
  };
  </script>