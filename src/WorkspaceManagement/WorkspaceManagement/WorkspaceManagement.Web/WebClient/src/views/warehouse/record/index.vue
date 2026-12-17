<template>
  <div class="app-container">
    <el-row :gutter="20">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" label-width="68px">
          <el-form-item label="年月" prop="yearMonth">
            <el-date-picker style="width:150px" v-model="queryParams.yearMonth" type="month" value-format="yyyy-MM" placeholder="选择月" maxlength="25"></el-date-picker>
          </el-form-item>
          <el-form-item label="类型" prop="typeId">
            <el-select style="width:150px" v-model="queryParams.typeId" placeholder="类型" clearable>
                <el-option v-for="item in typeOptions"
                            :key="item.id"
                            :label="item.warehouseType"
                            :value="item.id">
                </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="操作类型" prop="typeId">
            <el-select style="width:150px" v-model="queryParams.operationType" placeholder="操作类型" clearable>
                <el-option v-for="item in operationTypeOptions"
                            :key="item.value"
                            :label="item.label"
                            :value="item.value">
                </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="商品主键" prop="productId">
            <el-input style="width:300px" v-model="queryParams.productId" placeholder="商品主键" />
          </el-form-item>
          <el-form-item label="名称" prop="name">
            <el-input v-model="queryParams.name" placeholder="名称" maxlength="25" />
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
          </el-form-item>
          <el-form-item>
            <el-button
                type="primary"
                plain
                icon="el-icon-top-right"
                size="mini"
                @click="handleExport"
              >导出</el-button>
          </el-form-item>
        </el-form>
        <right-toolbar :showSearch.sync="showSearch" @queryTable="getList" :columns="columns"></right-toolbar>
        <el-table v-loading="loading"  size="small"  highlight-current-row border :data="dataList" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
          <el-table-column label="类型" align="center" key="warehouseType" prop="warehouseType" />
          <el-table-column label="操作类型" align="center" key="operationType" prop="operationType" >
          <template slot-scope="scope">
                <span>{{ operationTypeOptions.find(t=>t.value == scope.row.operationType).label }}</span>
            </template>
          </el-table-column>
          <el-table-column label="物品名称" align="center" key="name" prop="name" />
          <el-table-column label="单位" align="center" key="unit" prop="unit" />
          <el-table-column label="规格" align="center" key="specifications" prop="specifications" />
          <el-table-column label="数量" align="center" key="number" prop="number" />
          <el-table-column label="单价" align="center" key="unitPrice" prop="unitPrice" />
          <el-table-column label="接收部门" align="center" key="warehouseDepartment" prop="warehouseDepartment" />
          <el-table-column label="总价" align="center" key="allPrice" prop="allPrice" />
          <el-table-column label="操作人" align="center" key="operationUserName" prop="operationUserName" />
          <el-table-column label="操作日期" align="center" key="operationDate" prop="operationDate" >
          <template slot-scope="scope">
              <span>{{ scope.row.operationDate.substring(0,10)}}</span>
          </template>
          </el-table-column>
          <el-table-column label="备注" align="center" key="remark" prop="remark" />
          <!-- <el-table-column label="创建时间" align="center" prop="createTime" width="160"/> -->
          <el-table-column
            label="操作"
            align="center"
            width="160"
            class-name="small-padding fixed-width"
          >
            <template slot-scope="scope" >
              <el-button
                size="small"
                type="danger"
                icon="el-icon-edit"
                :disabled="scope.row.operationType == 1"
                @click="handleRevoke(scope.row)"
              >撤销</el-button>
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
  </div>
</template>

<script>
import { getTypeList , getList, exportList, revoke} from "@/api/warehouse/record";

export default {
  data() {
    return {
      dataList:[],
      // 查询参数
      queryParams: {
        yearMonth:new Date().getFullYear()+"-"+new Date().getMonth()+1,
        typeId:'',
        operationType:'',
        name:'',
        productId:'',
        pageNum: 1,
        pageSize: 10,
      },
      operationTypeOptions: [{
            value: 1,
            label: '入库'
        }, {
            value: 2,
            label: '出库'
        }],
      typeOptions:[],
    };
  },
  created() {
    this.getTypeList();
    this.getList();
  },
  methods: {
    getList() {
      getList(this.queryParams).then(response => {
          this.dataList = response.data.data;
          this.total = response.data.dataTotal;
          this.loading = false;
        }
      ).catch((error)=>{

      });
    },
    getTypeList(){
      getTypeList().then(response => {
          this.typeOptions = response.data;
          this.loading = false;
        }
      ).catch((error)=>{

      });
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum = 1;
      this.getList();
    },
    handleExport(){
      exportList(this.queryParams).then(response => {
          window.open(process.env.VUE_APP_BASE_API + '/' + response.data);
        }
      ).catch((error)=>{

      });
    },
    handleRevoke(row) {
      const ids =[];
      ids.push(row.id);
      this.$modal.confirm('确定要撤销吗？').then(function() {
        return revoke(ids);
      }).then(() => {
        this.$modal.msgSuccess("撤销成功");
        this.getList();
      }).catch(() => {});
    },
  }
};
</script>