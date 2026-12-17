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
                icon="el-icon-plus"
                size="mini"
                @click="handleInStorageOne"
              >入库</el-button>
          </el-form-item>
        </el-form>
        <right-toolbar :showSearch.sync="showSearch" @queryTable="getList" :columns="columns"></right-toolbar>
        <el-table v-loading="loading"  size="small"  highlight-current-row border :data="dataList">
          <el-table-column width="250" label="主键" align="center" key="id" prop="id" />
          <el-table-column label="类型" align="center" key="typeId" prop="typeId">
            <template slot-scope="scope">
                <span>{{ typeOptions.find(t=>t.id == scope.row.typeId).warehouseType }}</span>
            </template>
          </el-table-column>
          <el-table-column label="名称" align="center" key="name" prop="name" />
          <el-table-column label="单位" align="center" key="unit" prop="unit" />
          <el-table-column label="规格" align="center" key="specifications" prop="specifications" />
          <el-table-column label="数量" align="center" key="number" prop="number" />
          <el-table-column label="单价" align="center" key="unitPrice" prop="unitPrice" />
          <el-table-column label="总价" align="center" key="allPrice" prop="allPrice" >
          <template slot-scope="scope">
              <span>{{ scope.row.number * scope.row.unitPrice}}</span>
          </template>
          </el-table-column>
          <el-table-column label="日期" align="center" key="operationDate" prop="operationDate">
            <template slot-scope="scope">
              <span>{{ scope.row.operationDate.substring(0,10)}}</span>
          </template>
          </el-table-column>
          <el-table-column label="备注" align="center" key="remark" prop="remark" />
          <!-- <el-table-column label="创建时间" align="center" prop="createTime" width="160"/> -->
          <el-table-column
            label="操作"
            align="center"
            width="200"
            class-name="small-padding fixed-width"
          >
            <template slot-scope="scope" >
              <el-button
                size="mini"
                type="text"
                icon="el-icon-plus"
                @click="handleInStorageTwo(scope.row)"
             >入库</el-button>
              <el-button
                size="mini"
                type="text"
                icon="el-icon-minus"
                @click="handleOutStorage(scope.row)"
             >出库</el-button>
             <el-button
                size="mini"
                type="text"
                icon="el-icon-edit"
                @click="handleUpdate(scope.row)"
             >编辑</el-button>
             <el-button
                size="mini"
                type="text"
                icon="el-icon-delete"
                @click="handleDelete(scope.row)"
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

    <!-- 入库对话框 -->
    <el-dialog title="入库" :visible.sync="inStorageDialog" width="700px" append-to-body :before-close="cancelInStorage">
      <el-form ref="inStorageform" :model="inStorageform" :rules="inStorageRules" label-width="80px" >
        <el-form-item  label="类型" prop="typeId">
          <el-select style="width:150px" v-model="inStorageform.typeId" placeholder="类型" clearable>
            <el-option v-for="item in typeOptions"
                        :key="item.id"
                        :label="item.warehouseType"
                        :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input   size="large" v-model="inStorageform.name" placeholder="请输入名称" maxlength="25" />
        </el-form-item>
        <el-form-item label="单位" prop="unit">
          <el-input   size="large" v-model="inStorageform.unit" placeholder="请输入单位" maxlength="25" />
        </el-form-item>
        <el-form-item label="规格" prop="specifications">
          <el-input   size="large" v-model="inStorageform.specifications" placeholder="请输入规格" maxlength="25" />
        </el-form-item>
        <el-form-item label="数量" prop="number">
          <el-input-number size="large" v-model="inStorageform.number" :min="1" :max="2147483647" step-strictly @change="calcAmount"></el-input-number>
        </el-form-item>
        <el-form-item label="单价" prop="unitPrice">
          <el-input-number size="large" v-model="inStorageform.unitPrice" :step="0.1" :min="0" :max="2147483647" @change="calcAmount"></el-input-number>
        </el-form-item>
        <el-form-item label="总价" prop="allPrice">
          <el-input size="large" v-model="inStorageform.allPrice" :disabled="true"></el-input>
        </el-form-item>
        <el-form-item label="日期" prop="operationDate">
          <el-date-picker size="large" v-model="inStorageform.operationDate"
                          type="date"
                          value-format="yyyy-MM-dd"
                          placeholder="选择入库时间">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input   size="large" v-model="inStorageform.remark" placeholder="请输入备注信息" maxlength="50" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitInStorage">确 定</el-button>
        <el-button @click="cancelInStorage">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 出库对话框 -->
    <el-dialog title="出库" :visible.sync="outStorageDialog" width="700px" append-to-body :before-close="cancelOutStorage">
      <el-form ref="outStorageform" :model="outStorageform" :rules="outStorageRules" label-width="80px" >
        <el-form-item  label="类型名称" prop="typeId">
          <el-select style="width:150px" v-model="outStorageform.typeId" placeholder="类型" clearable :disabled="true">
            <el-option v-for="item in typeOptions"
                        :key="item.id"
                        :label="item.warehouseType"
                        :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input   size="large" v-model="outStorageform.name" placeholder="请输入名称" maxlength="25" :disabled="true"/>
        </el-form-item>
        <el-form-item label="单位" prop="unit">
          <el-input   size="large" v-model="outStorageform.unit" placeholder="请输入单位" maxlength="25" :disabled="true"/>
        </el-form-item>
        <el-form-item label="规格" prop="specifications">
          <el-input   size="large" v-model="outStorageform.specifications" placeholder="请输入规格" maxlength="25" :disabled="true"/>
        </el-form-item>
        <el-form-item label="总数" prop="number">
          <el-input-number size="large" v-model="outStorageform.number" :min="1" :max="2147483647" step-strictly :disabled="true"></el-input-number>
        </el-form-item>
        <el-form-item label="单价" prop="unitPrice">
          <el-input-number size="large" v-model="outStorageform.unitPrice" :step="0.1" :min="0" :max="2147483647" :disabled="true"></el-input-number>
        </el-form-item>
        <el-form-item label="入库日期" prop="operationDate">
          <el-date-picker size="large" v-model="outStorageform.operationDate"
                          type="date"
                          value-format="yyyy-MM-dd"
                          placeholder="选择入库时间"
                          :disabled="true">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="出库数量" prop="outStorageNumber">
          <el-input-number size="large" v-model="outStorageform.outStorageNumber" :min="1" :max="2147483647" step-strictly></el-input-number>
        </el-form-item>
        <el-form-item label="出库日期" prop="outStorageDate">
          <el-date-picker size="large" v-model="outStorageform.outStorageDate"
                          type="date"
                          value-format="yyyy-MM-dd"
                          placeholder="选择入库时间">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="部门" prop="departmentId">
          <el-select style="width:150px" v-model="outStorageform.departmentId" placeholder="部门" clearable>
            <el-option v-for="item in departmentOptions"
                        :key="item.id"
                        :label="item.warehouseDepartment"
                        :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input   size="large" v-model="outStorageform.remark" placeholder="请输入备注信息" maxlength="50" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitOutStorage">确 定</el-button>
        <el-button @click="cancelOutStorage">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 编辑对话框 -->
    <el-dialog title="编辑" :visible.sync="openEditDialog" width="700px" append-to-body :before-close="cancelInStorage">
      <el-form ref="form" :model="form" :rules="rules" label-width="80px" >
        <el-form-item  label="类型" prop="typeId">
          <el-select style="width:150px" v-model="form.typeId" placeholder="类型" clearable>
            <el-option v-for="item in typeOptions"
                        :key="item.id"
                        :label="item.warehouseType"
                        :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input   size="large" v-model="form.name" placeholder="请输入名称" maxlength="25" />
        </el-form-item>
        <el-form-item label="单位" prop="unit">
          <el-input   size="large" v-model="form.unit" placeholder="请输入单位" maxlength="25" />
        </el-form-item>
        <el-form-item label="规格" prop="specifications">
          <el-input   size="large" v-model="form.specifications" placeholder="请输入规格" maxlength="25" />
        </el-form-item>
        <el-form-item label="数量" prop="number">
          <el-input-number size="large" v-model="form.number" :min="1" :max="2147483647" step-strictly @change="calcAmount"></el-input-number>
        </el-form-item>
        <el-form-item label="单价" prop="unitPrice">
          <el-input-number size="large" v-model="form.unitPrice" :step="0.1" :min="0" :max="2147483647" @change="calcAmount"></el-input-number>
        </el-form-item>
        <el-form-item label="总价" prop="allPrice">
          <el-input size="large" v-model="form.allPrice" :disabled="true"></el-input>
        </el-form-item>
        <el-form-item label="日期" prop="operationDate">
          <el-date-picker size="large" v-model="form.operationDate"
                          type="date"
                          value-format="yyyy-MM-dd"
                          placeholder="选择入库时间">
          </el-date-picker>
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input   size="large" v-model="form.remark" placeholder="请输入备注信息" maxlength="50" />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitEdit">确 定</el-button>
        <el-button @click="cancelEdit">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getList, findById, getTypeList, getDepartmentList, inStorage, outStorage, update, del} from "@/api/warehouse/product";

export default {
  data() {
    return {
      dataList:[],
      typeOptions:[],
      departmentOptions:[],
      inStorageform: {
        id:undefined,
        typeId:undefined,
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        allPrice:undefined,
        operationDate:undefined,
        remark:'',
      },
      outStorageform: {
        id:undefined,
        typeId:undefined,
        typeName: '',
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        operationDate:undefined,
        outStorageNumber:undefined,
        outStorageDate:undefined,
        departmentId:undefined,
        remark:'',
      },
      form: {
        id:undefined,
        typeId:undefined,
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        allPrice:undefined,
        operationDate:undefined,
        remark:'',
      },
      // 查询参数
      queryParams: {
        typeId:'',
        name:'',
        pageNum: 1,
        pageSize: 10,
      },
      // 入库表单校验
      inStorageRules: {
        typeId:[
          { required: true, message: '请选择类型', trigger: 'change' },
        ],
        name:[
          { required: true, message: '请输入物品名称', trigger: 'blur' },
        ],
        unit:[
          { required: true, message: '请输入单位', trigger: 'change' },
        ],
        number:[
          { required: true, message: '请输入数量', trigger: 'change' },
        ],
        unitPrice:[
          { required: true, message: '请输入单价', trigger: 'change' },
        ],
        operationDate:[
          { required: true, message: '请选择入库日期', trigger: 'change' },
        ],
      },
      // 出库表单校验
      outStorageRules: {
        outStorageNumber: [
          { required: true, message: '请输入出库数量', trigger: 'change' }
        ],
        outStorageDate:[
          { required: true, message: '请选择出库日期', trigger: 'change' },
        ],
        departmentId:[
          { required: true, message: '请选择部门', trigger: 'change' },
        ],
      },
      // 编辑表单校验
      rules: {
        typeId:[
          { required: true, message: '请选择类型', trigger: 'change' },
        ],
        name:[
          { required: true, message: '请输入物品名称', trigger: 'blur' },
        ],
        unit:[
          { required: true, message: '请输入单位', trigger: 'change' },
        ],
        number:[
          { required: true, message: '请输入数量', trigger: 'change' },
        ],
        unitPrice:[
          { required: true, message: '请输入单价', trigger: 'change' },
        ],
        operationDate:[
          { required: true, message: '请选择入库日期', trigger: 'change' },
        ],
      },
    };
  },
  created() {
    this.getTypeList();
    this.getDepartmentList();
    this.getList();
  },
  methods: {
    // dateFormat(row, column) {
    //   debugger;
    //   const date = new Date(row.operationDate);
    //   const year = date.getFullYear();
    //   const month = date.getMonth() + 1;
    //   const day = date.getDate();
    //   return year + '-' + month + '-' + day;
    // },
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
    getDepartmentList(){
      getDepartmentList().then(response => {
          this.departmentOptions = response.data;
          this.loading = false;
        }
      ).catch((error)=>{

      });
    },
    // 取消入库按钮
    cancelInStorage() {
      this.inStorageDialog = false;
      this.resetInStorage();
    },
    // 取消出库按钮
    cancelOutStorage() {
      this.outStorageDialog = false;
      this.resetOutStorage();
    },
    // 取消编辑按钮
    cancelEdit() {
      this.openEditDialog = false;
      this.resetEdit();
    },
    // 入库表单重置
    resetInStorage() {
      this.inStorageform = {
        id:undefined,
        typeId:undefined,
        typeName: '',
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        allPrice:undefined,
        operationDate:undefined,
        remark:'',
      };
      this.resetForm("inStorageform");
    },
    // 出库表单重置
    resetOutStorage() {
      this.outStorageform = {
        id:undefined,
        typeId:undefined,
        typeName: '',
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        operationDate:undefined,
        outStorageNumber:undefined,
        outStorageDate:undefined,
        departmentId:undefined,
        remark:'',
      };
      this.resetForm("outStorageform");
    },
    resetEdit(){
      this.form = {
        id:undefined,
        typeId:undefined,
        typeName: '',
        name:'',
        unit:undefined,
        specifications:'',
        number:undefined,
        unitPrice:undefined,
        allPrice:undefined,
        operationDate:undefined,
        remark:'',
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum = 1;
      this.getList();
    },
    // // 多选框选中数据
    // handleSelectionChange(selection) {
    //   this.ids = selection.map(item => item.id)
    // },
    /** 入库按钮操作 */
    handleInStorageOne() {
      this.resetInStorage();
      this.inStorageDialog = true;
    },
    /** 入库按钮操作 */
    handleInStorageTwo(row) {
      this.resetInStorage();
      const id = row.id ;
      findById(id).then(response => {
        this.inStorageform = response.data;
        this.inStorageDialog = true;
      });
    },
    /** 出库按钮操作 */
    handleOutStorage(row) {
      this.resetOutStorage();
      const id = row.id ;
      findById(id).then(response => {
        this.outStorageform = response.data;
        this.outStorageDialog = true;
      });
    },
    calcAmount() {
        this.inStorageform.allPrice = (this.inStorageform.number * this.inStorageform.unitPrice).toFixed(2);
        this.form.allPrice = (this.form.number * this.form.unitPrice).toFixed(2);
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.resetEdit();
      const id = row.id ;
      findById(id).then(response => {
        this.form = response.data;
        this.openEditDialog = true;
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      const ids =[];
      ids.push(row.id);
      this.$modal.confirm('确定要删除吗？').then(function() {
        return del(ids);
      }).then(() => {
        this.$modal.msgSuccess("删除成功");
        this.getList();
      }).catch(() => {});
    },
    /** 入库提交按钮 */
    submitInStorage: function() {
      this.$refs["inStorageform"].validate(valid => {
        if (valid) {
          inStorage(this.inStorageform).then(response => {
              this.$modal.msgSuccess("入库成功");
              this.inStorageDialog = false;
              this.getList();
            });
        }
      });
    },
    /** 出库提交按钮 */
    submitOutStorage: function() {
      this.$refs["outStorageform"].validate(valid => {
        if (valid) {
          if (this.outStorageform.id != undefined) {
            outStorage(this.outStorageform).then(response => {
              this.$modal.msgSuccess("出库成功");
              this.outStorageDialog = false;
              this.getList();
            });
          }
        }
      });
    },
    /** 编辑提交按钮 */
    submitEdit:function(){
      this.$refs["form"].validate(valid => {
        debugger;
        if (valid) {
          if (this.form.id != undefined) {
            update(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.openEditDialog = false;
              this.getList();
            });
          }
        }
      });
    },
  }
};
</script>