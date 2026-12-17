<template>
  <div class="app-container">
    <el-row :gutter="10">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch">
          <el-form-item label="支出时间范围" prop="orderNameOrNo">
              <el-date-picker  v-model="queryParams.expensesBeginTime"  type="datetime"  value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择开始日期时间"></el-date-picker>
              至
              <el-date-picker  v-model="queryParams.expensesEndTime"  type="datetime"  value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择结束日期时间"></el-date-picker>
          </el-form-item>
          <el-form-item label="公司" prop="companyIds">
          <el-select size="large" v-model="queryParams.companyIds" placeholder="公司" multiple clearable  >
            <el-option v-for="dept in allCompanys" :key="dept.companyName" :label="dept.companyName" :value="dept.id" />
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
                icon="el-icon-plus"
                size="mini"
                @click="handleAdd"
                v-hasPermi="['1701']"
              >新增</el-button>
            </el-col>
   

  
      <!--  :columns="columns" -->
            <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
          </el-row>

        <!-- <el-row :gutter="10" class="mb8">
          <el-col :span="1.5">
            <el-button
              type="primary"
              plain
              size="small"
              @click="handleAdd"
            >导出</el-button>
          </el-col>
          <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"  ></right-toolbar>
        </el-row> -->

        <el-table v-loading="loading"     :summary-method="getSummaries" show-summary size="mini"  stripe highlight-current-row border :data="expenses">
          <el-table-column label="支出原因" align="center" key="expensesReason" prop="expensesReason"    />
          <el-table-column label="支出类型" align="center" key="ioName" prop="ioName"  :show-overflow-tooltip="true" />
          <el-table-column label="支出金额" align="center" key="expensesAmount" prop="expensesAmount"    />
          <el-table-column label="支出人" align="center" key="expensesUserName" prop="expensesUserName"    />
          <el-table-column label="支出时间" align="center" key="expensesTime" prop="expensesTime"    />
          <el-table-column label="款项接收人" align="center" key="incomePeople" prop="incomePeople"    />
          <el-table-column label="支出事由" align="center" key="expensesMatter" prop="expensesMatter"    />
          <el-table-column label="创建时间" align="center" prop="createTime"  width="160"  > </el-table-column>
          <el-table-column label="创建人员" align="center" prop="createUserName"   /> 
          <el-table-column label="备注" align="center" key="remarks" prop="remarks"    />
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
                  v-hasPermi="['1702']"
                >修改</el-button>
                <el-button
                  size="mini"
                  type="text"
                  icon="el-icon-delete"
                  @click="handleDelete(scope.row)"
                  v-hasPermi="['1703']"
               >删除</el-button>
              </template>
            </el-table-column>
        </el-table>
      </el-col>
    </el-row>
      
      <!-- 添加或修改对话框 -->
      <el-dialog  :close-on-click-modal="false"  :title="title" :visible.sync="open" width="700px" append-to-body>
        <el-form ref="form" :model="form" :rules="rules" label-width="160px" >
  
        <el-form-item label="公司" prop="companyId">
          <el-select size="large" v-model="form.companyId" placeholder="公司"  clearable  >
            <el-option v-for="dept in allCompanys" :key="dept.companyName" :label="dept.companyName" :value="dept.id" />
          </el-select>
        </el-form-item>

          <el-form-item  label="支出原因" prop="expensesReason" required>
            <!-- <el-input   size="large" v-model="form.expensesReason" placeholder="请输入支出原因" maxlength="50" /> -->

            <el-select v-model="form.expensesReason" clearable  filterable placeholder="支出原因">
              <el-option key="业务" label="业务"  value="业务"></el-option>
              <el-option key="售后" label="售后"  value="售后"></el-option>
              <el-option key="采购" label="采购"  value="采购"></el-option>
              <el-option key="其他" label="其他"  value="其他"></el-option>
          </el-select>
          </el-form-item>

          <el-form-item  label="支出渠道" prop="inOutTypeId" >
            <el-select v-model="form.inOutTypeId" clearable  filterable placeholder="支出渠道">
            <el-option
             v-for="item in inoutTypes"
              :key="item.id"
              :label="item.ioName"
              :value="item.id">
            </el-option>
          </el-select>
          </el-form-item>

          <el-form-item  label="支出人" prop="expensesUserId" >
            <el-select v-model="form.expensesUserId" clearable  filterable placeholder="支出人">
            <el-option
             v-for="item in allUsers"
              :key="item.id"
              :label="item.userName"
              :value="item.id">
            </el-option>
          </el-select>
          </el-form-item>

          <el-form-item  label="支出事由" prop="expensesMatter "  >
            <el-input   size="large" v-model="form.expensesMatter" placeholder="" maxlength="150" />
          </el-form-item>

          <el-form-item  label="支出时间" prop="expensesTime"  >
            <el-date-picker v-model="form.expensesTime"   type="datetime" value-format="yyyy-MM-dd HH:mm:ss"  placeholder="选择日期时间"  style="width:100%">  </el-date-picker>
          </el-form-item>
       
          <el-form-item  label="支出金额" prop="expensesAmount" >
            <el-input type="number"   size="large" v-model="form.expensesAmount" placeholder="请输入支出金额" maxlength="50" />
          </el-form-item>

          <el-form-item  label="款项接收人" prop="incomePeople" >
            <el-input   size="large" v-model="form.incomePeople" placeholder="请输入款项接收人" maxlength="50" />
          </el-form-item>

          <el-form-item  label="备注信息" prop="remarks" >
            <el-input   size="large" v-model="form.remarks" placeholder="" maxlength="50" />
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="submitForm">确 定</el-button>
          <el-button @click="cancel">取 消</el-button>
        </div>
      </el-dialog>
  

  </div>
</template>

<script>
import { add,getList,modify,deleteexp,getbyId} from "@/api/statistics/expenses";
import { getall} from "@/api/statistics/inoutType";
import { allUsers } from "@/api/system/user";
import { getToken } from "@/utils/auth";
import { myCompanys } from "@/api/system/company";
import axios from 'axios'
export default {
  name: "ExpensesStatistics",
  data() {
    return {
      allCompanys:[]  ,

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
      allUsers:[],
     
      //支出表
      expenses:[],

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
      inoutTypes:[],
      defaultProps: {
        children: "children",
        label: "label"
      },

      // 查询参数
      queryParams: {
        expensesBeginTime: undefined,
        expensesEndTime: undefined,
        companyIds:undefined,

    
      },
      deptExportQuery:{},
      title:"",
      form:{
          id: undefined,
          expensesReason: undefined,
          inOutTypeId: undefined,
          expensesUserId: undefined,
          expensesTime: undefined,
          expensesAmount: undefined,
          incomePeople: undefined,
          remarks: undefined,
          expensesMatter: undefined,
      },
       // 表单校验
       rules: {
        companyId:[
          { required: true, message: "公司不能为空", trigger: "blur" }
        ],
        expensesReason: [
            { required: true, message: "支出原因是必填项", trigger: "blur" },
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
    const now = new Date(); // 获取当前时间
    const sevenDaysAgo = new Date(now); // 创建一个新的 Date 对象，避免影响原始对象
    sevenDaysAgo.setDate(now.getDate() - 7); // 设置为前7天
    this.queryParams.expensesBeginTime = this.formatDate(sevenDaysAgo)
    this.queryParams.expensesEndTime = this.formatDate(now)
    this.getMyCompanys();
    this.getList();
    this.getAllusers();
    this.getAllTypes();
  },
  methods: {
    getMyCompanys(){
      myCompanys().then(rsp=>{
        if(rsp.code==200){
          this.allCompanys=rsp.data;
        }
      });
    },
    getAllTypes(){
      getall().then(rsp=>{
        if(rsp.code==200){
          this.inoutTypes=rsp.data;
        }
      });
    },
    formatDate(date) {
      // 确保是 Date 对象
      if (!(date instanceof Date)) {
        throw new TypeError('Expected a Date object');
      }

    // 获取年、月、日、时、分、秒
    const year = date.getFullYear();
    // 月份是从0开始计数的，所以需要加1；另外，如果月或者日是个位数，前面补0
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    const seconds = String(date.getSeconds()).padStart(2, '0');

    // 返回格式化后的日期时间字符串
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
        if (column.property === 'expensesAmount' ) {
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
    getAllusers(){
      allUsers().then(rsp=>{
        if(rsp.code==200){
          this.allUsers=rsp.data;
        }
      });
    },
    

    /** 查询列表 */
    getList() {
      this.loading = true;
      getList(this.queryParams).then(response => {
          this.expenses = response.data;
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
 
      // 表单重置
      reset() {
        this.form = {
          id: undefined,
          expensesReason: undefined,
          inOutTypeId: undefined,
          expensesUserId: undefined,
          expensesTime: undefined,
          expensesAmount: undefined,
          incomePeople: undefined,
          remarks: undefined,
          expensesMatter: undefined,
        };
        this.resetForm("form");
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
      this.reset();
      this.open = true;
    },

    /** 提交按钮 */
      submitForm() {
        this.$refs["form"].validate(valid => {
          if (valid) {
            if (this.form.id != undefined) {
              modify(this.form).then(response => {
                this.$modal.msgSuccess("修改成功");
                this.open = false;
                this.getList();
              }).catch(e=>{
              });
            } else {
              add(this.form).then(rsp=>{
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
      /** 修改按钮操作 */
      handleUpdate(row) {
        this.reset();
        const id = row.id ;
        getbyId(id).then(response => {
          this.form = response.data;
          this.open = true;
          this.title = "修改客户";
        });
      },

    /** 删除按钮操作 */
    handleDelete(row) {
      this.$modal.confirm('确定要删除吗？').then(function() {
        return deleteexp(row.id);
      }).then((rst) => {
        if(rst.code==200){
          this.$modal.msgSuccess("删除成功");
          this.getList();
        }else{
          this.$modal.msgSuccess("删除失败");
        }
     
      }).catch(() => {});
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