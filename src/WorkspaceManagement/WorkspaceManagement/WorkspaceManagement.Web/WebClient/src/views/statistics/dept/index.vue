<template>
  <div class="app-container">
    <el-row :gutter="10">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch">
          <el-form-item label="时间范围" prop="orderNameOrNo">
              <el-date-picker  v-model="queryParams.start"  type="datetime"  value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择开始日期时间"></el-date-picker>
              至
              <el-date-picker  v-model="queryParams.end"  type="datetime"  value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择结束日期时间"></el-date-picker>
          </el-form-item>
          <el-form-item label="所属部门"  prop="departmentId">
            <el-select size="small" v-model="queryParams.departmentId" placeholder="所属部门"  >
              <el-option v-for="cus in allDepartments" :key="cus.id" :label="cus.departmentName" :value="cus.id" />
            </el-select>
          </el-form-item>

          <el-form-item label="订单状态"     prop="orderStatus" >
            <el-select size="small" v-model="queryParams.orderStatus" placeholder="订单状态" clearable   >
              <el-option  label="未完成" value="0" />
              <el-option  label="已完成" value="1" />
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
              size="small"
              @click="handleAdd"
            >导出</el-button>
          </el-col>
          <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"  ></right-toolbar>
        </el-row>

        <el-table v-loading="loading"     :summary-method="getSummaries" show-summary size="mini"  stripe highlight-current-row border :data="orderList">
          <el-table-column label="序号" align="center" key="seq" prop="seq" width="80" />
          <el-table-column label="订单号" align="center" key="orderNo" prop="orderNo"    />
          <el-table-column label="客户名称" align="center" key="customerName" prop="customerName"  :show-overflow-tooltip="true" />
          <el-table-column label="订单名称" align="center" key="orderName" prop="orderName"    />
          <el-table-column label="所属部门" align="center" key="departmentName" prop="departmentName"    />
          <el-table-column label="客户来源" align="center" key="partnerName" prop="partnerName"    />
          <el-table-column label="创建时间" align="center" prop="createTime"  width="160"  > </el-table-column>
          <el-table-column label="创建人员" align="center" prop="createUserName"   /> 
          <el-table-column label="总业绩" align="center" prop="totalAmount"   /> 
          <el-table-column label="发放提成" align="center" prop="payAmount"   /> 
          <el-table-column label="备注" align="center" key="remarks" prop="remarks"    />
          <el-table-column label="订单状态" align="center" key="orderStatus" prop="orderStatus"  :formatter="orderStatusFormatter" > </el-table-column>
        </el-table>
      </el-col>
    </el-row>

    <!-- 添加配置对话框 -->
    <el-dialog title="导出设置" :close-on-click-modal="false"  :visible.sync="open" width="700px" append-to-body>
      <el-transfer
        :titles="['数据项', '导出项']"
        v-model="columnsValue"
        :data="columns"
        @change="dataChange"
      ></el-transfer>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm"  >确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>



  </div>
</template>

<script>
import { getDeptOrders,deptReportExport} from "@/api/statistics/deptStatistics";
import { customerAll} from "@/api/customers/customer";
import { getToken } from "@/utils/auth";
import { deptUsers,allDepts } from "@/api/system/dept";
import axios from 'axios'
export default {
  name: "DeptStatistics",
  data() {
    return {
      columnsValue:[],
        //导出列
       columns:[
        { key: 'seq', label: `序号` },
        { key: 'orderNo', label: `订单号`, visible: true },
        { key: 'customerName', label: `客户名称`, visible: true },
        { key: 'orderName', label: `订单名称`, visible: true },
        { key: 'departmentName', label: `所属部门`, visible: true },
        { key: 'partnerName', label: `客户来源`, visible: true },
        { key: 'createTime', label: `创建时间`, visible: true },
        { key: 'createUserName', label: `创建人员`, visible: true },
        { key: 'totalAmount', label: `总业绩`, visible: true },
        { key: 'payAmount', label: `发放提成`, visible: true },
        { key: 'remarks', label: `备注`, visible: true },
        { key: 'orderStatus', label: `订单状态`, visible: true },
      ],
      //部门用户列表
      deptUsersOptions:[],
    
      //所有客户
      allCustomers:[],

      //所有部门
      allDepartments:[],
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
      orderList: null,
      // 是否显示弹出层
      open: false,

      defaultProps: {
        children: "children",
        label: "label"
      },

      // 查询参数
      queryParams: {
        start: undefined,
        end: undefined,
        departmentId:undefined,
        orderStatus:undefined,
      },
      deptExportQuery:{},
    };
  },
  watch: {
  
  },
  created() {
 
    this.getList();
    this.getDeptUsers();
    this.getAllDepts();
  },
  methods: {
    orderStatusFormatter(row, column, cellValue){
      if(row.orderStatus==0){
         return "未完成"
      }
      else if(row.orderStatus==1){
        return "已完成"
      }
      else{
        return "-"
      }
    },
 
    //表格求和
    getSummaries(param) {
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
        if (column.property === 'totalAmount' || column.property === 'payAmount') {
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

    getAllDepts(){
      allDepts().then(rst=>{
        this.allDepartments=rst.data;
      })
    },

    /** 查询列表 */
    getList() {
      this.loading = true;
      getDeptOrders(this.queryParams).then(response => {
          this.orderList = response.data;
          this.loading=false;
        }
      ).catch((error)=>{
        this.loading = false;
        this.$modal.msgError("获取数据失败");
      });
    },

   getCustomerList(){
    customerAll().then(rst=>{
      if (rst.code==200){
        this.allCustomers=rst.data;
      }
    }).catch(e=>{
      console.log("获取所有客户失败")
    })
   },
   
    // 取消按钮
    cancel() {
      this.open = false;
    },
 

    /** 搜索按钮操作 */
    handleQuery() {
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
 
    /** 新增按钮操作 */
    handleAdd() {
      this.columnsValue=[];
      this.open = true;
    },

    /** 提交按钮 */
      submitForm() {
      if (this.columnsValue.length<1){
        this.$modal.msgError("请选择导出项");
        return;
      }
      if (this.queryParams.departmentId==null || this.queryParams.start==null || this.queryParams.end==null){
        this.$modal.msgError("请选择部门、开始时间、结束时间");
        return;
      }
      const loadingInstance  = this.$loading({
          lock: true,
          text: 'Loading',
          spinner: 'el-icon-loading',
          background: 'rgba(0, 0, 0, 0.7)'
        });

 
      this. deptExportQuery.query=this.queryParams;
      this.deptExportQuery.exportColumns=this.columnsValue;
       axios.post(process.env.VUE_APP_BASE_API+'/Performance/DeptReportExport',   this.deptExportQuery, {
          responseType: 'blob', // 指定响应类型为 blob
          headers: { 'Authorization': 'Bearer ' + getToken() }
        }).then(rsp=>{
          console.log('axios rsp:',rsp);
        // 创建一个 Blob 对象
        const blob = new Blob([rsp.data], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
       
        let fileName  = window.decodeURI(rsp.headers['content-disposition'].split('=')[1], 'UTF-8')
        // 创建一个临时的 URL 对象
        const url = window.URL.createObjectURL(blob);

        // 创建一个隐藏的 <a> 元素
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName; // 设置下载的文件名
        link.style.display = 'none';
        document.body.appendChild(link);

        // 触发点击事件
         link.click();
      
        

        // 清理
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);
   
        loadingInstance.close();
        }).catch(e=>{  
          loadingInstance.close();
          this.$modal.msgError("导出失败");
        });

  




      // deptReportExport(this.deptExportQuery).then(rsp=>{
      //     //const blob = new Blob([rsp], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      //     // this.$download.saveAs(blob, "hello world.xlsx");
          
      //     const blob = new Blob([rsp], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
      //     // 创建一个临时的 URL 对象
      //      const url = window.URL.createObjectURL(blob);
      //       // 创建一个隐藏的 <a> 元素
      //       const link = document.createElement('a');
      //       link.href = url;
      //       link.download = 'example.xlsx'; // 设置下载的文件名
      //       link.style.display = 'none';
      //       document.body.appendChild(link);

      //       // 触发点击事件
      //       link.click();

      //       // 清理
      //       document.body.removeChild(link);
      //       window.URL.revokeObjectURL(url);
      // }).catch(e=>{
      //   this.$modal.msgError("导出失败");
      // });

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
        return delOrders(delIds);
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
    dataChange(data,data2){

    }
  }
};
</script>