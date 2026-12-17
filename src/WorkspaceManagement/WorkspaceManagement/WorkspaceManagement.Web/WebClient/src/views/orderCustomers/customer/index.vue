<template>
    <div class="app-container">
      <el-row :gutter="20">
        <el-col :span="24" :xs="24">
          <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch" label-width="68px">
            <el-form-item label="客户名称" prop="customerName">
              <el-input
                v-model="queryParams.customerName"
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
                v-hasPermi="['601']"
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
                v-hasPermi="['603']"
              >删除</el-button>
            </el-col>
  
      <!--  :columns="columns" -->
            <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
          </el-row>
  
          <el-table v-loading="loading"  size="mini"  stripe highlight-current-row border :data="customerList" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
            <el-table-column label="Id" align="center" key="Id" prop="id" width="244"  v-if="false"  />
            <el-table-column label="客户名称" align="center" key="customerName" prop="customerName"  :show-overflow-tooltip="true" />
            <el-table-column label="合作商" align="center" key="partnerName" prop="partnerName"     />
            <el-table-column label="所属公司" align="center" key="companyName" prop="companyName"     />
            <el-table-column label="所属项目" align="center" key="projectName" prop="projectName"      />
            <el-table-column label="备注" align="center" key="remarks" prop="remarks"  > </el-table-column>
            <el-table-column label="等级评定" align="center" key="score" prop="score"  > </el-table-column>
          
            <!-- <el-table-column label="是否读取二维码等级" align="center" key="readLevel" prop="readLevel"  v-if="columns[6].visible" >
              <template  slot-scope="scope">
                {{scope.row.readLevel ? "读取":"不读取"}}
              </template>
            </el-table-column> -->
          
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
                  v-hasPermi="['602']"
                >修改</el-button>
                <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-delete"
                  @click="handleDelete(scope.row)"
                  v-hasPermi="['603']"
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
  
      <!-- 添加或修改用户配置对话框 -->
      <el-dialog  :close-on-click-modal="false"  :title="title" :visible.sync="open" width="700px" append-to-body>
        <el-form ref="form" :model="form" :rules="rules" label-width="160px" >
  
          <el-form-item  label="客户名称" prop="customerName" required>
            <el-input   size="large" v-model="form.customerName" placeholder="请输入客户名称" maxlength="50" />
          </el-form-item>

          <el-form-item  label="合作商" prop="partnerId" >
            <el-select   clearable  filterable     style="width: 100%" v-model="form.partnerId"  placeholder="请选择">
                 <el-option v-for="item in allpartners" :key="item.id" :label="item.name" :value="item.id">
                </el-option>
            </el-select>
         
          </el-form-item>

          <el-form-item  label="所属项目" prop="projectName" >
            <el-input   size="large" v-model="form.projectName" placeholder="请输入所属项目" maxlength="50" />
          </el-form-item>

          <el-form-item  label="备注" prop="remarks" >
            <el-input   size="large" v-model="form.remarks" placeholder="请输入客户名称" maxlength="50" />
          </el-form-item>

          <el-form-item  label="等级评定" prop="score" >
            <el-input   size="large" v-model="form.score" placeholder="请输入评分等级" type="number"   />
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
  
    
    </div>
  </template>
  
  <script>
  import { customerList, getById, update, create, delCustomers } from "@/api/customers/customer";
  import { getToken } from "@/utils/auth";
  import { allPartners } from "@/api/partner/partner";
  // import Treeselect from "@riophae/vue-treeselect";
  // import "@riophae/vue-treeselect/dist/vue-treeselect.css";
  
  export default {
    name: "Customer",
   // dicts: ['sys_normal_disable', 'sys_user_sex'],

    data() {
      return {
      
  
        currentUser:null,
  
        //所有角色
        allRoles:[],
  
        allPartners:[],
  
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
          customerName: undefined,
        },
       
        // 表单校验
        rules: {
          customerName: [
            { required: true, message: "客户名称不能为空", trigger: "blur" },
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
          ]
        }
      };
    },
    watch: {
    
    },
    created() {
      this.getList();
      this.getAllPartnets();
    },
    methods: {
      getAllPartnets(){
      allPartners().then(rst => {
        this.allpartners = rst.data; 
      }) 
    },


      /** 查询列表 */
      getList() {
        this.loading = true;
        customerList(this.queryParams).then(response => {
            this.customerList = response.data.data;
            this.total = response.data.dataTotal;
            this.loading = false;
          }
        ).catch((error)=>{
          this.loading = false;
          this.$modal.msgError("获取数据失败");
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
          return delCustomers(delIds);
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
        this.$modal.confirm('确定要删除客户吗？').then(function () {
          return delCustomers(delIds);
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