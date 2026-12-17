<template>
    <div class="app-container">
      <el-row :gutter="20">
        <el-col :span="24" :xs="24">
          <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch" label-width="68px">
            <el-form-item label="时间范围" prop="orderNameOrNo">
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
            <el-form-item label="分配人员"    v-hasPermi="['801']" prop="userId">
              <el-select   clearable  filterable     style="width: 100%" v-model="queryParams.userId"  placeholder="请选择">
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
            <!-- <el-col :span="1.5">
              <el-button
                type="primary"
                plain
                icon="el-icon-plus"
                size="small"
                @click="handleAdd"
                v-hasPermi="['701']"
              >新增</el-button>
            </el-col>
   
            <el-col :span="1.5">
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
  
          <el-table v-loading="loading"  size="small"  stripe highlight-current-row border :data="userOrders" @selection-change="handleSelectionChange">
            <!-- <el-table-column type="selection" width="50" align="center" prop="orderId" label="orderId"   /> -->
            <el-table-column label="订单名称" align="center" key="orderName" prop="orderName"    />
            <el-table-column label="客户名称" align="center" key="customerName" prop="customerName"    />
            <el-table-column label="订单创建时间" align="center" prop="createTime"  width="160"  > </el-table-column>
            <el-table-column label="订单备注" align="center" key="remarks" prop="remarks"    />
            <el-table-column label="订单分配人员" align="center" key="userName" prop="userName"    />
            <el-table-column label="个人业绩" align="center" key="charges" prop="charges"    />
            <el-table-column label="个人提成" align="center" key="actualCharges" prop="actualCharges"    />
            <el-table-column label="报工状态" align="center" key="userOrderStatus" prop="userOrderStatus"  :formatter="statusFormatter"  >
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
                  icon="el-icon-s-promotion"
                  @click="handleUpdate(scope.row)"
                >报单</el-button>
                <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-document-checked"
                  @click="viewApproveStatus(scope.row)"
               >审批状态</el-button>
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
  
      <!-- 报单对话框 -->
      <el-dialog title="工单报工" :visible.sync="open"  :close-on-click-modal="false"  width="700px" append-to-body>
        <el-form ref="form" :model="form" :rules="rules" label-width="160px" >

          <el-form-item  label="订单名称" prop="orderName"   >
            <el-input   size="large" v-model="form.orderName" placeholder="订单名称"   :disabled="true" />
          </el-form-item>
          <el-form-item  label="个人业绩" prop="charges">
            <el-input-number controls-position="right"    :disabled="true"  style="width:100%" size="medium" v-model="form.charges" placeholder="个人业绩"   />
          </el-form-item>
          <el-form-item  label="开始时间" prop="startTime"  >
            <el-date-picker v-model="form.startTime"   type="datetime" value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择日期时间"  style="width:100%">  </el-date-picker>
          </el-form-item>
          <el-form-item  label="结束时间" prop="endTime"  >
            <el-date-picker v-model="form.endTime"   type="datetime"  value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择日期时间" style="width:100%" >  </el-date-picker>
          </el-form-item>

          <el-form-item  label="完成部分" prop="completeWork"  >
            <el-input v-model="form.completeWork" placeholder="完成部分"  />
          </el-form-item>

          <el-form-item  label="游戏战绩" prop="gameScore"  >
            <el-input v-model="form.gameScore" placeholder="游戏战绩"  />
          </el-form-item>
         
        
          <el-form-item  label="提交给:" prop="submitUserIds"  >
            <el-select multiple   clearable  filterable     style="width: 100%" v-model="form.submitUserIds"  placeholder="请选择">
               <el-option-group    v-for="group in deptManagers"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
          </el-form-item>
          <el-form-item  label="备注信息" prop="remarks">
            <el-input   size="large" v-model="form.remarks" placeholder="备注" maxlength="25" />
          </el-form-item>

          <el-form-item label="附件">
          <el-row>
            <el-col :span="24">
              <el-upload class="upload-demo" ref="fileUpload" 
                 :action="fileUploadUrl"  multiple
                :headers="headers" :on-success="resourcehandleSucccess"  
                 accept=".gif,.png,.jpg,.jpeg,.doc,.docx,.ppt,.pptx,.pdf,.xlsx,.xls,.mp3,.mp4"
                :on-remove="resourcehandleRemove" 
                :before-remove="resourcebeforeRemove" 
                :on-exceed="resourcehandleExceed" 
                :before-upload="resourcehandleBeforeUpload"
                :on-preview="previewFile"
                :file-list="attachments">
                <el-button size="small" type="primary">点击上传</el-button>
                <div slot="tip" class="el-upload__tip">上传的文件不超过50MB</div>
              </el-upload>
            </el-col>
          </el-row>
       </el-form-item>

          <el-form-item  label="当前状态" prop="reportStatusName">
            <el-input   size="large" v-model="form.reportStatusName" placeholder="状态" :disabled="true"   />
          </el-form-item>
          <!-- <el-form-item  v-if="false"   label="etag" prop="lastModifyTag">
            <el-input   size="large" v-model="form.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
          </el-form-item> -->
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="submitForm">保 存 </el-button>
          <el-button type="primary" @click="saveSubmmitReport">保存并提交</el-button>
          <el-button @click="cancel">取 消</el-button>
        </div>
      </el-dialog>

       <!-- 审批过程 -->
       <el-drawer title="审批过程" :visible.sync="detailVisiable" size="40%">
       <el-row>
        <el-timeline >
        <el-timeline-item
        v-for="(activity, index) in activities"
        :key="index"
        :timestamp="activity.createTime">
         {{activity.content}}
        </el-timeline-item>
       </el-timeline>
      </el-row>

    </el-drawer>

    
    
    </div>
  </template>
  
  <script>
  import { buildFileUrl } from "@/utils/file";
import { userOrderList,getUserOrderReprot,save,saveSubmmit,deleteAttachment} from "@/api/orders/userOrder";
  import { approveStatusList} from "@/api/orders/orderApprove";
  import { deletefile} from "@/api/files/workspacefile";
  import { getToken } from "@/utils/auth";
  import { deptUsers,deptManagerUsers } from "@/api/system/dept";
  
  export default {
    name: "UserOrders",
    data() {
      return {
        //文件上传的接口
        fileUploadUrl: process.env.VUE_APP_BASE_API+'/'+'files/UpoldFile',   
        headers: {
           Authorization: ''
        },
       //附件文件
       attachments:[],

        //部门用户列表
        deptUsersOptions:[],
      
        //部门管理员
        deptManagers:[],

        //所有客户
        allCustomers:[],

        detailVisiable:false,
        activities:[],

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
          gameScore:[  { required: true, message: "游戏战绩不能为空", trigger: "blur" }],
          orderName: [
            { required: true, message: "订单名称不能为空", trigger: "blur" }
          ],
          submitUserIds:[
          { required: true, message: "审批人不能为空", trigger: "blur" }
          ],
          startTime:[
            { required: true, message: "开始时间不能为空", trigger: "blur" }
          ],
          endTime:[
            { required: true, message: "结束时间不能为空", trigger: "blur" }
          ],
          totalCharges:[
            { required: true, message: "应收业绩不能为空", trigger: "blur" }
          ],
          completeWork:[
            { required: true, message: "完成部分不能为空", trigger: "blur" }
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
      const now = new Date(); // 获取当前时间
      const sevenDaysAgo = new Date(now); // 创建一个新的 Date 对象，避免影响原始对象
      sevenDaysAgo.setDate(now.getDate() - 7); // 设置为前7天
      this.queryParams.start =this.formatDate(sevenDaysAgo)
      this.queryParams.end =this.formatDate(now)

      this.headers.Authorization="Bearer "+getToken();
      this.getList();
      this.getDeptUsers();
      this.getDeptManagers();
    },
    methods: {
      /** 查询列表 */
      getList() {
        this.loading = true;
        userOrderList(this.queryParams).then(response => {
            this.userOrders = response.data.data;
            this.total = response.data.dataTotal;
            this.loading = false;
          }
        ).catch((error)=>{
          this.loading = false;
          this.$modal.msgError("获取数据失败");
        });
      },

      formatDate(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0'); // 注意月份是从0开始的
        const day = String(date.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
      } ,
      //文件上传回调
      resourcehandleSucccess(response, file, fileList){
         this.form.attachments.push(response.data[0]);
      },
      resourcebeforeRemove(file, fileList) {
        return this.$confirm(`确定移除 ${ file.name }？`);
      },

      resourcehandleExceed(files, fileList) {
        this.$message.warning(`当前限制选择 1 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
      resourcehandleRemove(file, fileList) {
          let fileId=file.response.data[0].id;
          deleteAttachment({orderReportId:this.form.id,FileId:fileId,userId:this.form.userId}).then((rst)=>{
              if(rst.code==200){
                this.form.attachments = this.form.attachments.filter(item => item.id != fileId);
              }
          }).catch(e=>{
            console.log(e)
            this.open=false;
          });
        
      },
      resourcehandleSucccess(response, file, fileList){
         this.form.attachments.push(response.data[0]);
      },
      resourcehandleBeforeUpload(file){
        return new Promise((resolve, reject) => {
         var acceptList=[  ".gif",".png",".jpg",".jpeg",".doc",".docx",".ppt",".pptx",".pdf",".xlsx",".xls",".mp3",".mp4"]
         let extName=  file.name.substring(file.name.lastIndexOf("."));
         const suffix =   acceptList.indexOf(extName)>-1;
       // const suffix = file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/jpeg'
        const isLt1M = file.size>1024*1024*50;
        if (!suffix) {
          this.$message.error('文件格式错误！')
          return reject(false);
        }
        if (isLt1M) {
          this.$message.error('上传文件大小不能超过50MB!')
          return reject(false);
        }
        resolve(true);
      })
      },
      /* 上传完文件的预览 */
    previewFile(file){
      if (!file.url){
        const path = file.response && file.response.data && file.response.data[0] && file.response.data[0].filePath
        if (!path) return
        file.url = buildFileUrl(path)
      }
      window.open(file.url, '_blank');
    },
     
      deleteReportAttachment(){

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
          userId: "",
          orderId: "",
          charges: undefined,
          completeWork: undefined,
          remarks: undefined,
          reportStatus:undefined,
          submitUserIds:undefined,
          orderName:undefined,
          startTime:undefined,
          endTime:undefined,
          reportStatus:'0',
          reportStatusName:'编辑中',
          attachments:[],
          gameScore:undefined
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
        this.attachments=[];
        this.form.orderName=row.orderName;
        this.form.orderId=row.orderId;
        this.form.userId=row.userId;
        this.form.charges=row.charges;
        let queryItem={
          orderId:row.orderId,
          userId:row.userId
        }
        console.log("this.form.",  this.form)
        getUserOrderReprot(queryItem).then(response => {
            if (response.code==200 ){
              if ( response.data!=null){
                this.form=response.data;
                this.form.orderName=row.orderName;
                this.form.userId=row.userId;
                if( response.data.attachments!=null){
                    response.data.attachments.forEach( (item,i)=>{
                     this.attachments.push({name:item.fileName,url:buildFileUrl(item.filePath),response:{data:[item]}});
                    });
                }
                else{
                  this.form.attachments=[]
                }
                if(this.form.reportStatus==0){
                  this.form.reportStatusName='编辑中'
                }
                else if(this.form.reportStatus==1){
                  this.form.reportStatusName='已提交'
                }
                else if(this.form.reportStatus==2){
                  this.form.reportStatusName='已同意'
                }
                else if(this.form.reportStatus==3){
                  this.form.reportStatusName='已拒绝'
                }
                else if(this.form.reportStatus==4){
                  this.form.reportStatusName='审批中'
                }
                else{
                  this.form.reportStatusName='未知'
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

            if(this.form.submitUserIds.length>1){
              this.$modal.msgError("审批人只能选择一个");
              return;
            }
            const loadingInstance  = this.$loading({
                lock: true,
                text: 'Loading',
                spinner: 'el-icon-loading',
                background: 'rgba(0, 0, 0, 0.7)'
              });
              console.log("submit form",this.form)

              save(this.form).then(rst=>{
                   if(rst.code==200){
                    this.$modal.msgSuccess("数据保存成功");
                    this.open=false;
                    loadingInstance.close() 
                    this.getList();
                   }
              }).catch(e=>{
                    this.open=false;
                    loadingInstance.close() 
                    this.getList();
              })
          }
        });
      },
      saveSubmmitReport(){

        this.$refs["form"].validate(valid => {
          if (valid) {
            if(this.form.submitUserIds.length>1){
              this.$modal.msgError("审批人只能选择一个");
              return;
            }
           const loadingInstance  = this.$loading({
                lock: true,
                text: 'Loading',
                spinner: 'el-icon-loading',
                background: 'rgba(0, 0, 0, 0.7)'
              });
            saveSubmmit(this.form).then(rst=>{
           if(rst.code==200){
            this.$modal.msgSuccess("订单提交成功");
            this.open=false;
            loadingInstance.close()
            this.getList();
          }else{
            this.$modal.msgError("订单提交失败");
            this.open=false;
            loadingInstance.close()
            this.getList();
          }
        }).catch(e=>{
          this.open=false;
          loadingInstance.close()
          this.getList();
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

      
      getDeptManagers(){
        deptManagerUsers().then(rsp=>{
          if(rsp.code==200){
            this.deptManagers=rsp.data;
          }
        });
      },

      viewApproveStatus(row){
        let queryItem={
          orderId:row.orderId,
          userId:row.userId
        }
        approveStatusList(queryItem).then(rst=>{
           this.activities=rst.data;
           this.detailVisiable=true;
        })
      },

      statusFormatter(row, column, cellValue){
        if (cellValue === 0) {
         return '编辑中';
       } else if (cellValue === 1) {
          return '已提交';
        }else if (cellValue === 2) {
          return '已同意';
        }else if (cellValue === 3) {
          return '已拒绝';
        }else if (cellValue === 4) {
          return '审批中';
        }
         else {
        return '-';
        }
      }
    }
  };
  </script>