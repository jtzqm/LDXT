<template>
  <div class="app-container">
    <el-row :gutter="20">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" label-width="68px">
          <!-- <el-form-item>
            <el-button type="primary" icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
          </el-form-item> -->
        </el-form>

        <el-row :gutter="10" class="mb8">
          <el-col :span="1.5">
            <el-button
              type="primary"
              plain
              icon="el-icon-search"
              size="mini"
              @click="handleQuery"
            >搜索</el-button>
          </el-col>
          <el-col :span="1.5">
            <el-button
              type="primary"
              plain
              icon="el-icon-plus"
              size="mini"
              @click="handleAdd"
            >新增</el-button>
          </el-col>
          <!-- v-hasPermi="['system:user:add']" -->
          <!-- <el-col :span="1.5">
            <el-button
              type="success"
              plain
              icon="el-icon-edit"
              size="mini"
              :disabled="single"
              @click="handleUpdate"
              v-hasPermi="['system:user:edit']"
            >修改</el-button>
          </el-col> -->
          <!-- v-hasPermi="['system:user:edit']" -->
          <el-col :span="1.5">
            <el-button
              type="danger"
              plain
              icon="el-icon-delete"
              size="mini"
              :disabled="multiple"
              @click="handleDeleteMany"
            >删除</el-button>
          </el-col>
          <!-- v-hasPermi="['system:user:remove']" -->
          <right-toolbar :showSearch.sync="showSearch" @queryTable="getList" :columns="columns"></right-toolbar>
        </el-row>

        <el-table v-loading="loading"  size="small"  highlight-current-row border :data="dataList" @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
          <el-table-column label="类型名称" align="center" key="warehouseType" prop="warehouseType" />
          <el-table-column label="是否为固定资产" align="center" key="isFixed" prop="isFixed" width="200" sortable>
                <template slot-scope="scope">
                    <span v-if="scope.row.isFixed == true">是</span>
                    <span v-if="scope.row.isFixed == false">否</span>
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
          <!-- <template slot-scope="scope" v-if="scope.row.userId !== 1"> -->
            <template slot-scope="scope" >
              <el-button
                size="mini"
                type="text"
                icon="el-icon-edit"
                @click="handleUpdate(scope.row)"
              >修改</el-button>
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

    <!-- 添加或修改用户配置对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="700px" append-to-body :before-close="cancel">
      <el-form ref="form" :model="form" :rules="rules" label-width="80px" >

        <el-form-item  label="类型名称" prop="warehouseType">
          <el-input   size="large" v-model="form.warehouseType" placeholder="请输入类型名称" maxlength="25" />
        </el-form-item>
        <el-form-item label="固定资产" prop="isFixed">
            <el-select style="width:150px" v-model="form.isFixed" placeholder="是否为固定资产" clearable>
                <el-option v-for="item in options"
                            :key="item.value"
                            :label="item.label"
                            :value="item.value">
                </el-option>
            </el-select>
        </el-form-item>
        <el-form-item label="备注" prop="remark">
          <el-input   size="large" v-model="form.remark" placeholder="请输入备注信息" maxlength="50" />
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
import { getList, findById, add, update, del} from "@/api/warehouse/type";

export default {
  data() {
    return {
      dataList:[],
      form: {
        id:undefined,
        warehouseType:'',
        isFixed: '',
        remark:''
      },
      // 查询参数
      queryParams: {
        pageNum: 1,
        pageSize: 10,
      },
      // 表单校验
      rules: {
        warehouseType: [
          { required: true, message: "类型名称不能为空", trigger: "blur" },
          { min: 2, max: 20, message: '类型名称长度必须介于 2 和 25 之间', trigger: 'blur' }
        ],
        isFixed:[
          { required: true, message: '请输入类型名称', trigger: 'change' },
        ],
      },
      options: [{
                    value: false,
                    label: '否'
                }, {
                    value: true,
                    label: '是'
                }],
    };
  },
  created() {
    this.getList();
  },
  methods: {
    getList() {
      getList(this.queryParams).then(response => {
          this.dataList = response.data.data;
          debugger;
          this.total = response.data.dataTotal;
          this.loading = false;
        }
      ).catch((error)=>{

      });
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
        warehouseType: '',
        isFixed: '',
        remark: '',
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum = 1;
      this.getList();
    },
    // 多选框选中数据
    handleSelectionChange(selection) {
      this.ids = selection.map(item => item.id)
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
      this.open = true;
        this.title = "添加";
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.reset();
      const id = row.id ;
      findById(id).then(response => {
        this.form = response.data;
        this.open = true;
        this.title = "修改";
        //this.form.password = "";
      });
    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            update(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
            });
          } else {
            console.log(this.form);
            add(this.form).then(response => {
              this.$modal.msgSuccess("新增成功");
              this.open = false;
              this.getList();
            });
          }
        }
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
    /** 删除按钮操作 */
    handleDeleteMany() {
      if (this.ids == null || this.ids.length < 1) {
        this.$modal.msg("请选择要删除的数据!");
        return;
      }
      const ids = this.ids || [].push(row.id)
      this.$modal.confirm('确定要删除用户吗？').then(function () {
        return del(ids);
      }).then(() => {
        this.$modal.msgSuccess("删除成功");
        this.getList();
      }).catch(() => { });
    }
  }
};
</script>