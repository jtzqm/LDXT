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
          <el-form-item label="创建人员"  prop="userId">
              <el-select   clearable  filterable     style="width: 100%" v-model="queryParams.userId"  placeholder="请选择">
               <el-option-group    v-for="group in deptUsersOptions"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
            </el-form-item>
          <el-form-item label="订单状态"     prop="orderStatus" >
            <el-select size="small" v-model="queryParams.orderStatus" placeholder="状态" clearable  multiple   >
              <el-option  label="未完成" value="0" />
              <el-option  label="已完成" value="1" />
            </el-select>
          </el-form-item>

          <!-- <el-form-item label="客户名称"   prop="customerId">
            <el-select size="small" filterable  v-model="queryParams.customerId" placeholder="客户名称" clearable >
              <el-option v-for="cus in allCustomers" :key="cus.id" :label="cus.customerName" :value="cus.id" />
            </el-select>
          </el-form-item> -->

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

        <el-table v-show="!this.showview" v-loading="loading"     :summary-method="getSummaries" show-summary size="mini"  stripe highlight-current-row border :data="orderList">
          <el-table-column label="序号" align="center" key="seq" prop="seq" width="80" />
          <el-table-column label="订单号" align="center" key="orderNo" prop="orderNo"    />
          <el-table-column label="订单名称" align="center" key="orderName" prop="orderName"    />
          <el-table-column label="订单创建人" align="center" key="createUserName" prop="createUserName"    />
          <el-table-column label="订单创建时间" align="center" key="createTime" prop="createTime"    />
          <el-table-column label="总业绩" align="center" prop="totalAmount"   /> 
          <el-table-column label="发放提成" align="center" prop="payAmount"   /> 
          <el-table-column label="状态" align="center" key="orderStatus" prop="orderStatus"  :formatter="orderStatusFormatter" > </el-table-column>
        </el-table>
      </el-col>
    </el-row>

    <el-row v-show="this.showview">
      <el-col  :span="24" :xs="24">
        <div style="width: 100%; background-color: #271768; height: 20px;"></div>
        <div id="maincharts" style="width: 90vw;height:70vh"></div>
      </el-col>
    </el-row>

    <!-- 添加配置对话框 -->
    <el-dialog title="导出设置" :close-on-click-modal="false"  :visible.sync="open" width="700px" append-to-body>
      <el-transfer
        :titles="['数据项', '导出项']"
        v-model="columnsValue"
        :data="columns"
      
      ></el-transfer>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm"  >确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>



  </div>
</template>

<script>
import { userOwnOrders,userOwnOrdersReportExport} from "@/api/statistics/deptStatistics";
import { getToken } from "@/utils/auth";
import { deptUsers,allDepts } from "@/api/system/dept";

import axios from 'axios'
export default {
  name: "ServiceReport",
  data() {
    return {
      //控制显示表格和图表
      showview:false,
      columnsValue:[],
        //导出列
       columns:[
        { key: 'seq', label: `序号` },
        { key: 'orderNo', label: `订单号`, visible: true },
        { key: 'orderName', label: `订单名称`, visible: true },
        { key: 'createUserName', label: `订单创建人`, visible: true },
        { key: 'createTime', label: `订单创建时间`, visible: true },
        { key: 'totalAmount', label: `总业绩`, visible: true },
        { key: 'payAmount', label: `发放提成`, visible: true },
        { key: 'orderStatus', label: `状态`, visible: true },
      ],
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
        userId:undefined,
        orderStatus:[],
      },
      personalExportQuery:{},
      //图表数据
      chartInstance:null,

      //charts options
      chartoption : {
        title: {
          text: '个人业绩图表'
        },
        tooltip: {
          trigger: 'axis'
        },
        legend: {
         // data: ['Email', 'Union Ads', 'Video Ads', 'Direct', 'Search Engine']
        },
        grid: {
          left: '3%',
          right: '4%',
          bottom: '3%',
          containLabel: true
        },
        toolbox: {
          feature: {
            saveAsImage: {}
          }
        },
        xAxis: {
          type: 'category',
          boundaryGap: false,
          data: ['2024-11-01', '2024-11-02', '2024-11-03', '2024-11-04', '2024-11-05', '2024-11-06', '2024-11-07']
        },
        yAxis: {
          type: 'value'
        },
        series: [
          {
            name: '张三',
            type: 'line',
            stack: 'Total',
            data: [120, 132, 101, 134, 90, 230, 210]
          },
          {
            name: '唐伯虎',
            type: 'line',
            stack: 'Total',
            data: [220, 182, 191, 234, 290, 330, 310]
          },
          {
            name: '黎明',
            type: 'line',
            stack: 'Total',
            data: [150, 232, 201, 154, 190, 330, 410]
          },
          {
            name: 'Direct',
            type: 'line',
            stack: 'Total',
            data: [320, 332, 301, 334, 390, 330, 320]
          },
          {
            name: 'Search Engine',
            type: 'line',
            stack: 'Total',
            data: [820, 932, 901, 934, 1290, 1330, 1320]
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

      this.queryParams.start =       this.formatTime(sevenDaysAgo)
    this.queryParams.end = this.formatTime(now)
    this.getList();
    this.getDeptUsers();
  
  },
  //******处理charts响应式 问题 开始***********
  mounted(){
    //this.handleWindowResize();
  },
  beforeDestroy() {
    // 清理事件监听器
    // window.removeEventListener('resize', this.resizeChart);
    // if (this.chartInstance) {
    //   this.chartInstance.dispose();
    // }
  },
 //******处理charts 响应式问题 结束***********
  methods: {
    orderStatusFormatter(row, column, cellValue){
        if (cellValue === 0) {
         return '未完成';
        } 
        else if (cellValue === 1) {
          return '已完成';
        }
         else {
        return '-';
        }
    },
 
   formatTime(date ) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0'); // 月份从0开始
  const day = String(date.getDate()).padStart(2, '0');
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  const seconds = String(date.getSeconds()).padStart(2, '0');

  return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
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
        if (column.property === 'payAmount' || column.property === 'totalAmount') {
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


    // handleWindowResize() {
    //   window.addEventListener('resize', this.resizeChart);
    // },
    // resizeChart() {
    //   if (this.chartInstance) {
    //     this.chartInstance.resize();
    //   }
    // },
    //初始化图表
    // initCharts(){
    //   var chartDom = document.getElementById('maincharts');
    //   this.chartInstance = echarts.init(chartDom);
    //   var option=this.chartoption

    //     option && this.chartInstance.setOption(option);
    // },

    /** 查询列表 */
    getList() {
      this.loading = true;
      userOwnOrders(this.queryParams).then(response => {
          this.orderList = response.data;
          this.loading=false;
        }
      ).catch((error)=>{
        this.loading = false;
        this.$modal.msgError("获取数据失败");
      });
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
      if (this.queryParams.start==null || this.queryParams.end==null){
        this.$modal.msgError("请选择开始时间、结束时间");
        return;
      }
      this.personalExportQuery.query=this.queryParams;
      this.personalExportQuery.exportColumns=this.columnsValue;
      const loadingInstance  = this.$loading({
          lock: true,
          text: 'Loading',
          spinner: 'el-icon-loading',
          background: 'rgba(0, 0, 0, 0.7)'
        });
       axios.post(process.env.VUE_APP_BASE_API+'/Performance/UserOwnOrderReportExport',   this.personalExportQuery, {
          responseType: 'blob', // 指定响应类型为 blob
          headers: { 'Authorization': 'Bearer ' + getToken() }
        }).then(rsp=>{
        const blob = new Blob([rsp.data], { type: 'application/voctet-stream' });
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
        }).catch((error)=>{;
          loadingInstance.close();
          this.$modal.msgError("导出失败");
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
    //切换表格视图和图表视图
    changeview(){
      this.showview= !this.showview;
      console.log("切换视图",this.showview);
      this.initCharts();
    }
  }
};
</script>