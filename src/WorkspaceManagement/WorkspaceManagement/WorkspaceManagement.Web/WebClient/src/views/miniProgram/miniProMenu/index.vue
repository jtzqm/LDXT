<template>
  <div class="app-container">
    <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch">
      <el-form-item label="菜单名称" prop="menuName">
        <el-input
          v-model="queryParams.menuName"
          placeholder="请输入菜单名称"
          clearable
          @keyup.enter.native="handleQuery"
        />
      </el-form-item>
      <el-form-item label="导航" prop="barId">
        <el-select v-model="queryParams.barId" placeholder="导航名称" clearable>
          <el-option
            v-for="nav in  navigations"
            :key="nav.navigationBarId"
            :label="nav.barName"
            :value="nav.navigationBarId"
          />
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
        <el-button icon="el-icon-refresh" size="mini" @click="resetQuery">重置</el-button>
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
          v-hasPermi="['801']"
        >新增</el-button>
        <!-- v-hasPermi="['system:menu:add']" -->
      </el-col>
      <el-col :span="1.5">
        <el-button
          type="info"
          plain
          icon="el-icon-sort"
          size="mini"
          @click="toggleExpandAll"
        >展开/折叠</el-button>
      </el-col>
      <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
    </el-row>

    <el-table
     
      v-loading="loading"
      :data="menuList"
      row-key="id"
      :default-expand-all="isExpandAll"
      :tree-props="{children: 'children', hasChildren: 'hasChildren'}"
      v-if="refreshTable"
    >
    <!-- -->
      <el-table-column prop="name" label="菜单名称" :show-overflow-tooltip="true" width="180"></el-table-column>
      <el-table-column prop="icon" label="图标" align="center" width="180">
        <!-- <template slot-scope="scope">
          <svg-icon :icon-class="scope.row.icon" />
        </template> -->
        <template slot-scope="scope">
          <img :src="scope.row.icon" min-width="50" height="50" />
        </template>
      </el-table-column>
      <el-table-column prop="seq" label="排序" width="100"></el-table-column>
 
      <el-table-column label="创建时间" align="center" prop="createTime">
        <template slot-scope="scope">
          <span>{{ parseTime(scope.row.createTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column label="操作" align="center" class-name="small-padding fixed-width">
        <!-- <template slot-scope="scope"> -->
      <template slot-scope="scope" v-if="!scope.row.isNavigationBar">
          <el-button 
            size="mini"
            type="text"
            icon="el-icon-edit"
            @click="handleUpdate(scope.row)"
            v-hasPermi="['802']"
          >修改</el-button>
          <!-- v-hasPermi="['system:menu:edit']" -->

          <el-button
            size="mini"
            type="text"
            icon="el-icon-delete"
            @click="handleDelete(scope.row)"
            v-hasPermi="['803']"
          >删除</el-button>
          <!-- v-hasPermi="['system:menu:remove']" -->
        </template>
      </el-table-column>
    </el-table>




    <!-- 添加或修改菜单对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="680px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="100px">
    
        <el-form-item label="上级导航" prop="navigationBarId">
          <el-select v-model="form.navigationBarId" placeholder="导航名称" clearable style="width:100%">
            <el-option v-for="nav in  navigations" :key="nav.navigationBarId+nav.barName" :label="nav.barName"
              :value="nav.navigationBarId" />
          </el-select>
        </el-form-item>
    
        <el-form-item label="菜单名称" prop="menuName">
          <el-input v-model="form.menuName" placeholder="请输入菜单名称" />
        </el-form-item>
    
        <el-form-item label="显示排序" prop="seq">
          <el-input-number v-model="form.seq" controls-position="right" :min="0" />
        </el-form-item>
    
        <el-form-item label="icon" prop="previewUrl">
          <el-row>
            <el-col :span="16">
              <el-image style="width: 100px; height: 100px" :src="form.previewUrl" :preview-src-list="[form.previewUrl]">
              </el-image>
            </el-col>
            <el-col :span="8">
              <el-upload class="upload-demo" ref="fileUpload"  :action="fileUploadUrl" :on-preview="handlePreview" 
                :headers="headers" :on-success="handleSucccess"  accept="image/jpeg,image/jpeg,image/png"
                :on-remove="handleRemove" :before-remove="beforeRemove" :limit="1" :on-exceed="handleExceed"  :before-upload="handleBeforeUpload"
                :file-list="fileList">
                <el-button size="small" type="primary">点击上传</el-button>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，且不超过500kb</div>
              </el-upload>
            </el-col>
          </el-row>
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
import { getNavMenusByBarId, findById ,deleteMiniMenu,addMenu,updateMenu} from "@/api/miniProgram/miniProMenu";

import {list} from "@/api/miniProgram/navigationBar"

import {deleteDocument}  from '@/api/documents'
import { getToken } from '@/utils/auth'

export default {
  name: "miniProMenu",
 // components: { Treeselect, IconSelect },
  data() {
    return {
    
      //导航数据
      navigations:[],
      // 遮罩层
      loading: false,
      // 显示搜索条件
      showSearch: true,
      // 菜单表格树数据
      menuList: [],
      // 弹出层标题
      title: "",
      // 是否显示弹出层
      open: false,
      // 是否展开，默认全部折叠
      isExpandAll: false,
      // 重新渲染表格状态
      refreshTable: true,
      // 查询参数
      queryParams: {
        menuName: undefined,
        barId: undefined
      },
      // 表单参数
      form: {
        menuId:undefined,
        navigationBarId:undefined,
        seq:undefined,
        menuName:undefined,
        previewUrl:'',
        IconDoc:null
      },
      // 表单校验
      rules: {
        menuName: [
          { required: true, message: "菜单名称不能为空", trigger: "blur" }
        ],
      
        navigationBarId: [
          { required: true, message: "菜单对应的导航是必选项", trigger: "blur" }
        ]
      },
        //图标上传的接口
        fileUploadUrl: process.env.VUE_APP_BASE_API+'/'+'Document/UpoldFile',      
      fileList: [],
      headers: {
        Authorization: ''
      },
      
    };
  },
  created() {
    this.getList();
    list().then(response=>{this.navigations=response.data});
    this.headers.Authorization="Bearer "+getToken();
  },
  methods: {
    // 选择图标
    selected(name) {
      this.form.icon = name;
    },
    /** 查询菜单列表 */
    getList() {
      this.loading = true;
      getNavMenusByBarId(this.queryParams).then(response => {
        if(response.code  =200){
          let host = process.env.VUE_APP_BASE_API + "/"
          var tempData = response.data.map((item, index) => {
          item.icon = host + item.icon;
          if(item.children.length>0){
             item.children.map((c,i)=>{ c.icon=host+c.icon; return c  })
          }
          return item;
        })
          this.menuList =  response.data;
        }
        else {
          this.$modal.msg("获取数据失败,"+response.message);
        }
        this.loading = false;
      }).catch(e=>{
        this.loading = false;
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
        menuId:undefined,
        navigationBarId:undefined,
        seq:undefined,
        menuName:undefined,
        previewUrl:'',
        IconDoc:null
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.getList();
    },
    /** 重置按钮操作 */
    resetQuery() {
      this.resetForm("queryForm");
      this.handleQuery();
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
      this.open = true;
      this.title = "添加菜单";
      this.resetForm("form");
         this.fileList=[];
    },
    /** 展开/折叠操作 */
    toggleExpandAll() {
      this.refreshTable = false;
      this.isExpandAll = !this.isExpandAll;
      this.$nextTick(() => {
        this.refreshTable = true;
      });
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.reset();
      findById(row.id).then(response => {

        if (response.code != 200 || response.data == null) {
          
          this.$modal.msg("未获取到数据");
          return;
        }
         console.log(response)
        this.title="修改"
        let host = process.env.VUE_APP_BASE_API + "/"
        let url= host +  response.data.menu.icon;
        this.form.previewUrl=  url;
        this.form.menuId=response.data.menu.menuId;
        this.form.navigationBarId = response.data.menu.navigationBarId;
        this.form.menuName=response.data.menu.menuName;
        this.form.seq=response.data.menu.seq;
        this.form.IconDoc={ documentId:response.data.menu.documentId,filePath :response.data.menu.icon}
     
        if(response.data.icon){
          this.fileList=[{name:response.data.icon.documentName , url:  this.form.previewUrl},
         ]
        }
        console.log(this.form);
        this.open=true;
        this.title = "修改菜单";
      }).catch(error => {

      });

    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.menuId != undefined) {
            updateMenu(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
            });
          } else {
            addMenu(this.form).then(response => {
              this.$modal.msgSuccess("新增成功");
              this.open = false;
              this.getList();
            });
          }
          this.fileList=[];
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      this.$modal.confirm('是否确认删除名称为"' + row.name + '"的数据项？').then(function() {
        console.log(row);
       return deleteMiniMenu(row.id)
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch((error ) => { console.log(error)});
    },

    /* 文件上传相关 在下面 */
 
    handlePreview(data){
      console.log(data);
    },

      beforeRemove(file, fileList) {
        return this.$confirm(`确定移除 ${ file.name }？`);
      },

      handleExceed(files, fileList) {
        this.$message.warning(`当前限制选择 1 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
      handleRemove(file, fileList) {
        //console.log(file);
        
        //  deleteDocument(file.response.data[0].documentId).then((response)=>{
        //       if(response.code==200){
        //         this.form.IconDoc=null;
        //         this.form.previewUrl=''
        //       }
        //   }).catch(e=>{console.log(e)});

          deleteDocument(this.form.IconDoc.documentId).then((response)=>{
              if(response.code==200){
                this.form.IconDoc=null;
                this.form.previewUrl=''
              }
          }).catch(e=>{console.log(e)});
        
      },
      handleSucccess(response, file, fileList){
      
          this.form.IconDoc=response.data[0];
         // this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
        
          this.$nextTick(()=>{
            this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
                })         
      },
      handleBeforeUpload(file){
        return new Promise((resolve, reject) => {
        const suffix = file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/jpeg'
        const isLt1M = file.size>1024*500;
        if (!suffix) {
          this.$message.error('只能上传图片！')
          return reject(false);
        }
        if (isLt1M) {
          this.$message.error('上传图片大小不能超过500KB!')
          return reject(false);
        }
        resolve(true);
      })
      }
  }
};
</script>
