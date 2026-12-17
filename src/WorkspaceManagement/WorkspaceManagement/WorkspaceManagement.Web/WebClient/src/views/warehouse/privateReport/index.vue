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

        <el-table v-loading="loading"  size="small"  highlight-current-row border :data="dataList">
          <el-table-column label="年月" align="center" key="operationDate" prop="operationDate" />
          <el-table-column label="类型" align="center" key="typeId" prop="typeId">
            <template slot-scope="scope">
                <span>{{ typeOptions.find(t=>t.id == scope.row.typeId).warehouseType }}</span>
            </template>
          </el-table-column>
          <el-table-column label="名称" align="center" key="name" prop="name" />
          <el-table-column label="单位" align="center" key="unit" prop="unit" />
          <el-table-column label="规格" align="center" key="specifications" prop="specifications" />
          <el-table-column label="单价" align="center" key="unitPrice" prop="unitPrice" />
          <el-table-column label="入库数量" align="center" key="inStorageNumber" prop="inStorageNumber" />
          <el-table-column label="入库总额" align="center" key="inStorageAllPrice" prop="inStorageAllPrice" />
          <el-table-column label="出库数量" align="center" key="outStorageNumber" prop="outStorageNumber" />
          <el-table-column label="出库总额" align="center" key="outStorageAllPrice" prop="outStorageAllPrice" />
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
import { getList, getTypeList, exportList} from "@/api/warehouse/privateReport";

export default {
  data() {
    return {
      dataList:[],
      // 查询参数
      queryParams: {
        typeId:undefined,
        name:undefined,
        yearMonth:new Date().getFullYear()+"-"+new Date().getMonth()+1,
        pageNum: 1,
        pageSize: 10,
      },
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
  }
};
</script>