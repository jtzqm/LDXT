<template>
  <div class="app-container">
    <el-row :gutter="20">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" label-width="68px">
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
          <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
          <el-table-column label="类型" align="center" key="typeId" prop="typeId">
            <template slot-scope="scope">
                <span>{{ typeOptions.find(t=>t.id == scope.row.typeId).warehouseType }}</span>
            </template>
          </el-table-column>
          <el-table-column label="名称" align="center" key="name" prop="name" />
          <el-table-column label="单位" align="center" key="unit" prop="unit" />
          <el-table-column label="规格" align="center" key="specifications" prop="specifications" />
          <el-table-column label="数量" align="center" key="allCount" prop="allCount" />
          <el-table-column label="总价" align="center" key="allPrice" prop="allPrice" />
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
import { getList, getTypeList, exportList} from "@/api/warehouse/privateResidue";

export default {
  data() {
    return {
      dataList:[],
      typeOptions:[],
      // 查询参数
      queryParams: {
        typeId:'',
        name:'',
        pageNum: 1,
        pageSize: 10,
      },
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
    /** 新增按钮操作 */
    handleExport() {
      exportList().then(response => {
          // var alink = document.createElement("a");
          // alink.href = process.env.VUE_APP_BASE_API + '/' + response.data;
          // alink.target='_blank';
          // alink.download = '报表'
          // alink.click();
          window.open(process.env.VUE_APP_BASE_API + '/' + response.data);
        }
      ).catch((error)=>{

      });
    }
  }
};
</script>