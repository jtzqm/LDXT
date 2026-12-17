<template>
    <div class="app-container">
      <el-row :gutter="20">
        <el-col :span="24" :xs="24">
          <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch" label-width="68px">
            <el-form-item label="提交时间" prop="orderNameOrNo">
              <el-date-picker  v-model="queryParams.start"  type="date"  value-format="yyyy-MM-dd"  placeholder="选择开始日期时间"></el-date-picker>
              至
              <el-date-picker  v-model="queryParams.end"  type="date"  value-format="yyyy-MM-dd"  placeholder="选择结束日期时间"></el-date-picker>
          </el-form-item>
            <el-form-item label="订单名称" prop="orderName">
              <el-input
                v-model="queryParams.orderName"
                placeholder="请输入订单名称"
                clearable
                style="width: 240px"
                @keyup.enter.native="handleQuery"
              />
            </el-form-item>
            
            <el-form-item label="状态" prop="status">
              <el-select size="small" v-model="queryParams.status" placeholder="状态" clearable  >
                 <el-option    label="待审批" value="0" />
                 <el-option    label="已通过" value="1" />
                 <el-option    label="已拒绝" value="2" />
              </el-select>
            </el-form-item>

            <el-form-item label="审批人" prop="userId"   v-hasPermi="['901']">
              <el-select     clearable  filterable     v-model="queryParams.userId"  placeholder="请选择">
               <el-option-group    v-for="group in deptUsersOptions"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
            </el-form-item>

            <el-form-item label="提交人" prop="submitUserId" >
              <el-select     clearable  filterable     v-model="queryParams.submitUserId"  placeholder="请选择">
               <el-option-group    v-for="group in deptUsersOptions"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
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
                icon="el-icon-document-checked"
                size="small"
                @click="approveOneKeyHandler"
              >一键审批</el-button>
            </el-col>
   
            <!-- <el-col :span="1.5">
              <el-button
                type="danger"
                plain
                icon="el-icon-delete"
                size="small"
                :disabled="multiple"
                @click="handleDeleteMany"
                v-hasPermi="['703']"
              >删除</el-button>
            </el-col> -->
            <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"  ></right-toolbar>
          </el-row>
  
          <el-table v-loading="loading"  size="small"  show-summary   :summary-method="getSummaries" stripe highlight-current-row border :data="userOrders" @selection-change="handleSelectionChange">
            <el-table-column type="selection" width="50" align="center" prop="id" label="id"   />
            <el-table-column label="订单名称" align="center" key="orderName" prop="orderName"  fixed   />
            <el-table-column label="填报人" align="center" prop="reportUserName"  width="100"  fixed > </el-table-column>
            <el-table-column label="完成部分" align="center" key="completeWork" prop="completeWork"    />
            <el-table-column label="订单业绩" align="center" key="totalAmount" prop="totalAmount"    />
            <el-table-column label="个人业绩" align="center" key="charges" prop="charges"    />
            <el-table-column label="个人提成" align="center" key="actualCharges" prop="actualCharges"    />
            <el-table-column label="游戏战绩" align="center" key="gameScore" prop="gameScore"    />
            <el-table-column label="开始时间" align="center" key="startTime" prop="startTime"  width="136"    />
            <el-table-column label="结束时间" align="center" key="endTime" prop="endTime"   width="136"   />
            <el-table-column label="提交时间" align="center" key="submitTime" prop="submitTime"   width="136"     />
            <el-table-column label="提交备注" align="center" key="remarks" prop="remarks"    />
            <el-table-column label="处理人" align="center" key="approveUserName" prop="approveUserName"    width="100"    />
            <el-table-column label="处理状态" align="center" key="approveStatus" prop="approveStatus"    width="100"  >  
              <!--  :formatter="approveStatusFormatter"    -->
              <template slot-scope="scope">
                  <span v-if="scope.row.approveStatus ==0 ">
                    <el-tag    type="warning"  effect="light">     <i class="el-icon-alarm-clock"></i>  待审批 </el-tag>
                  </span>
                 <span v-else>  
                    {{ approveStatusFormatter(scope.row) }}
                 </span>
               </template>
            </el-table-column>
            <el-table-column label="是否完成" align="center" key="finished" prop="finished"    >
             <template  slot-scope="scope">
                {{scope.row.finished ? "已处理":"未处理"}}
              </template>
            </el-table-column>
            <el-table-column label="处理时间" align="center" key="finishedTime" prop="finishedTime"  width="140"     />
            <el-table-column label="系统备注" align="center" key="sysRemarks" prop="sysRemarks"   width="240"   />
            <el-table-column  
              label="操作"
              align="center"
              width="160"
              class-name="small-padding fixed-width"
              fixed="right"
            >
            <!-- <template slot-scope="scope" v-if="scope.row.userId !== 1"> -->
              <template slot-scope="scope" >
                <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-edit"
                  @click="handleUpdate(scope.row)"
                >审批</el-button>
                <!-- <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-delete"
                  @click="handleDelete(scope.row)"
                  v-hasPermi="['703']"
               >删除</el-button> -->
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
  
      <!-- 添加配置对话框 -->
      <el-dialog title="审批" :visible.sync="open" :close-on-click-modal="false"  width="700px" append-to-body>
        <el-form ref="form" :model="form" :rules="rules" label-width="160px" >

          <el-form-item  label="客户名称" prop="customerName"   >
            <el-input   size="small" v-model="form.customerName" placeholder="客户名称"   :disabled="true" />
          </el-form-item>
          <el-form-item  label="订单名称" prop="orderName"   >
            <el-input   size="small" v-model="form.orderName" placeholder="订单名称"   :disabled="true" />
          </el-form-item>

          <!-- <el-form-item  label="订单总业绩" prop="orderTotalAmount"   >
            <el-input   size="small" v-model="form.orderTotalAmount" placeholder="订单总业绩"   :disabled="true" />
          </el-form-item> -->

          <el-form-item  label="游戏战绩" prop="gameScore"   >
            <el-input   size="small" v-model="form.gameScore" placeholder="游戏战绩"   :disabled="true" />
          </el-form-item>

          <el-form-item  label="填报人" prop="reportUserName"  >
            <el-input   size="small" v-model="form.reportUserName" placeholder="填报人"  :disabled="true"  />
          </el-form-item>
          <el-form-item  label="完成部分" prop="completeWork"  >
            <el-input   size="small" v-model="form.completeWork" placeholder="完成部分"  :disabled="true"  />
          </el-form-item>
          <el-form-item  label="个人业绩" prop="charges">
            <el-input   size="small" v-model="form.charges" placeholder="个人业绩"  :disabled="true"  />
          </el-form-item>
          <el-form-item  label="个人提成" prop="actualCharges">
            <el-input   size="small" v-model="form.actualCharges" placeholder="个人提成"   :disabled="true" />
          </el-form-item>
          <el-form-item  label="附件清单" prop="attachments">
            <ul class="infinite-list"  style="overflow:auto">
               <li style="cursor:pointer" :key="item.id" v-for="item in form.attachments" @click="previewAttachment(item)">{{  item.fileName}}</li>
            </ul>
          </el-form-item>
          <el-form-item  label="审批说明" prop="suggestion">
            <el-input   size="large" v-model="form.suggestion" placeholder="说明"     />
          </el-form-item>
          <el-form-item  label="是否通过:" prop="approveStatus" >
            <el-select    clearable        style="width: 100%" v-model="form.approveStatus"  placeholder="请选择">
                 <el-option   key="1" label="通过" value="1"></el-option>
                 <el-option   key="2" label="拒绝" value="2"></el-option>
            </el-select>
          </el-form-item>
    
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="submitApprove">完 成</el-button>
          <el-button type="warning" plain @click="cancelApprove"  v-hasPermi="['902']">撤 销</el-button>
          <el-button @click="cancel">取 消</el-button>
        </div>
      </el-dialog>


    

    <!-- 一件对话框 -->
    <el-dialog title="审批" :visible.sync="oneKeyopen" :close-on-click-modal="false"  width="700px" append-to-body>
        <el-form ref="oneKeyform" :model="form" :rules="rules" label-width="160px" >
          <el-form-item  label="审批说明" prop="suggestion">
            <el-input   size="large" v-model="oneKeyform.suggestion" placeholder="说明"     />
          </el-form-item>
          <el-form-item  label="是否通过:" prop="approveStatus" >
            <el-select    clearable        style="width: 100%" v-model="oneKeyform.approveStatus"  placeholder="请选择">
                 <el-option   key="1" label="通过" value="1"></el-option>
                 <el-option   key="2" label="拒绝" value="2"></el-option>
            </el-select>
          </el-form-item>
    
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="oneKeyApproveSubmit">完 成</el-button>
          <el-button @click="()=>{this.oneKeyopen=false;}">取 消</el-button>
        </div>
      </el-dialog>

    
    </div>
  </template>
  
  <script>
  import { orderApproveList,saveApprove,orderApproveItem,cancelApproveItem,oneKeyApprove} from "@/api/orders/orderApprove";
  import { getToken } from "@/utils/auth";
import { buildFileUrl } from "@/utils/file";
  import { deptUsers } from "@/api/system/dept";
  
  export default {
    name: "OrderApprove",
    data() {
      return {
        oneKeyopen:false,                  
        //文件上传的接口
        fileUploadUrl: process.env.VUE_APP_BASE_API+'/'+'files/UpoldFile',   

        //部门用户列表
        deptUsersOptions:[],
      
        //所有客户
        allCustomers:[],

        // 遮罩层
        loading: false,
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
        userOrders: null,
        // 是否显示弹出层
        open: false,
  
        // 表单参数
        form: {},
        defaultProps: {
          children: "children",
          label: "label"
        },
        oneKeyform:{

        },
 
        // 查询参数
        queryParams: {
          pageNum: 1,
          pageSize: 10,
          orderName: undefined,
          userId:undefined,
          start:undefined,
          end:undefined
        },
       
        // 表单校验
        rules: {
          approveStatus: [
            { required: true, message: "请选择审批结果", trigger: "blur" }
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
    watch:  {},
    created() {
      const now = new Date(); // 获取当前时间
      const sevenDaysAgo = new Date(now); // 创建一个新的 Date 对象，避免影响原始对象
      sevenDaysAgo.setDate(now.getDate() - 7); // 设置为前7天
      this.queryParams.start =this.formatDate(sevenDaysAgo)
      this.queryParams.end =this.formatDate(now)
      this.getList();
      this.getDeptUsers();
    },
    methods: {
      oneKeyApproveSubmit(){
        if (this.ids == null || this.ids.length < 1) {
          this.$modal.msg("请选择要审批的数据!");
          return;
        }
        if  (this.oneKeyform.approveStatus==null||this.oneKeyform.approveStatus==""||this.oneKeyform.approveStatus==0){
          this.$modal.msg("请选择审批结果!");
          return;
        }
         this.$confirm('确定要一键审批这些订单吗？',"提示",{
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning'
         }).then(() =>{
              this.oneKeyform.ids=this.ids 
              return oneKeyApprove(this.oneKeyform);
            }).then(() => {
              this.$modal.msgSuccess("操作成功");
              this.oneKeyopen=false;
               this.getList();
          }).catch(() => {
           

           });
      },
      approveOneKeyHandler(){
      if (this.ids == null || this.ids.length < 1) {
          this.$modal.msg("请选择要审批的数据!");
          return;
      }
      this.oneKeyopen=true;
      

      },
      formatDate(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0'); // 注意月份是从0开始的
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
      } ,
      /** 查询列表 */
      getList() {
        this.loading = true;
        orderApproveList(this.queryParams).then(response => {
            this.userOrders = response.data.data;
            this.total = response.data.dataTotal;
            this.loading = false;
          }
        ).catch((error)=>{
          this.loading = false;
          this.$modal.msgError("获取数据失败");
        });
      },
        //表格求和
    getSummaries(param) {
      console.log(param)
      if(param.data==null)
      {
        return [];
      }
      const { columns, data } = param;
      const sums = [];
      columns.forEach((column, index) => {
        if (index === 0) {
          sums[index] = '合计';
          return;
        }
        if (column.property === 'totalAmount' ||column.property === 'charges' ||column.property === 'actualCharges' ) {
          const values = data.map(item => Number(item[column.property]));
          if (!values.every(value => isNaN(value))) {
            sums[index] = values.reduce((prev, curr) => {
              const value = Number(curr);
              if (!isNaN(value)) {
                return prev + curr;
              } else {
                return prev;
              }
            }, 0);
            sums[index] += ' 元';
          } else {
            sums[index] = 'N/A';
          }
        } else {
          sums[index] = 'N/A';
        }
      });

      return sums;
    },

      approveStatusFormatter(row,index){
     
        if(row.approveStatus==0){
           return "待审批"
        }
        else if(row.approveStatus==1){
          return "已通过"
        }
        else if(row.approveStatus==2){
          return "已拒绝"
        }
        else if(row.approveStatus==3){
          return "已撤销"
        }
      },

      previewAttachment(item){
        if (!item || !item.filePath) {
          return;
        }
        window.open(buildFileUrl(item.filePath), '_blank');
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
          orderReportId: "",
          suggestion: undefined,
          approveUserId: undefined,
          approveStatus:undefined,
          finishedTime:undefined,
          finished: undefined,
          approveUserName:undefined,
          reportUserId:undefined,
          reportUserName:undefined,
          completeWork:undefined,
          actualCharges:undefined,
          totalCharges:undefined,
          reportRemarks:undefined,
          attachmentFileIds:undefined,
          orderName:undefined,
          submitTime:undefined,
          attachments:[],
          orderTotalAmount:undefined,
          customerName:undefined,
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
          case "showDetail":
            this.showDetail(row);
            break;
          default:
            break;
        }
      },
 
      /** 修改按钮操作 */
      handleUpdate(row) {
        this.reset();
        orderApproveItem(row.id).then(response => {
            if (response.code==200 ){
              if ( response.data!=null){
                this.form=response.data;
                this.form.orderName=row.orderName;
                this.form.userId=row.userId;
                if(this.form.approveStatus==0){
                  this.form.approveStatus=null;
                }
                else{
                  this.form.approveStatus= this.form.approveStatus.toString()
                }
              }
              this.open=true;
            }
            else{
              this.$modal.msgError("获取报工数据失败");
            }
        });
      },
    

      /** 提交按钮 */
      submitForm: function() {
        this.$refs["form"].validate(valid => {
          if (valid) {
              save(this.form).then(rst=>{
                   if(rst.code==200){
                    this.$modal.msgSuccess("数据保存成功");
                   }
              })
          }
        });
      },
      submitApprove(){
        this.$refs["form"].validate(valid => {
          if (valid) {
            let data={
                id:this.form.id,
                suggestion:this.form.suggestion,
                approveStatus:this.form.approveStatus,
                approveUserId:this.form.approveUserId
              }
          saveApprove(data).then(rst=>{
           if(rst.code==200){
              this.$modal.msgSuccess("提交成功");
              this.open=false;
              this.getList();
            }
            else{
               this.$modal.msgError("提交失败");
            }
            }).catch(e=>{
            });
          }
        });

       

        
      },

      /** 删除按钮操作 */
      handleDelete(row) {
        const delIds =[];
        delIds.push(row.id);
        this.$modal.confirm('确定要删除吗？').then(function() {
          return delOrders(delIds);
        }).then((rst) => {
          if(rst.code==200){
            this.$modal.msgSuccess("删除成功");
            this.getList();
          }else{
            this.$modal.msgSuccess("删除失败");
          }
       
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
          return delCustomers(delIds);
        }).then((rst) => {
          if(rst.code==200){
            this.$modal.msgSuccess("删除成功");
          this.getList();
          }
        }).catch((e) => { 
          this.$modal.msgError("删除失败");
        });
      },

      getDeptUsers(){
        deptUsers().then(rsp=>{
          if(rsp.code==200){
            this.deptUsersOptions=rsp.data;
          }
        });
      },

      cancelApprove(){
        if(this.form.id==null|| this.form.id==undefined){
          this.$modal.msgError("请先选择一条数据");
          return; 
        }
          cancelApproveItem(this.form.id).then(rst=>{
           if(rst.code==200){
             this.$modal.msgSuccess("撤销成功");
             this.open=false;
             this.getList();
            }
           })
      }

    }
  };
  </script>