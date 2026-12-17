<template>
  <div class="app-container">
   
    <el-row :gutter="10" class="mb8">
      <el-col :span="1.5">
        <el-button
          type="primary"
          plain
          icon="el-icon-plus"
          size="mini"
          @click="handleAdd"
          v-hasPermi="['901']"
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
      :data="categoryList"
      row-key="id"
      :default-expand-all="isExpandAll"
      :tree-props="{children: 'children', hasChildren: 'hasChildren'}"
      v-if="refreshTable"
    >
    <!-- 分类的表格 -->
      <el-table-column prop="categoryName" label="资源分类" :show-overflow-tooltip="true" width="280"></el-table-column>
      <el-table-column label="创建时间" align="center" prop="createTime">
        <template slot-scope="scope">
          <span>{{ parseTime(scope.row.createTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column label="操作" align="center" class-name="small-padding fixed-width">
        <template slot-scope="scope">
      <!-- <template slot-scope="scope" v-if="!scope.row.isNavigationBar"> -->
          <el-button 
            size="mini"
            type="text"
            icon="el-icon-edit"
            @click="handleUpdate(scope.row)"
            v-hasPermi="['902']"
          >修改</el-button>
          <!-- v-hasPermi="['system:menu:edit']" -->
          <el-button
            size="mini"
            type="text"
            icon="el-icon-delete"
            @click="handleDelete(scope.row)"
            v-hasPermi="['903']"
          >删除</el-button>
          <!-- v-hasPermi="['system:menu:remove']" -->
        </template>
      </el-table-column>
    </el-table>




    <!-- 添加或修改菜单对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="680px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="100px">
    
        <el-form-item label="分类等级" prop="treeLevel">
          <el-select v-model="form.treeLevel" placeholder="请选择">
            <el-option key="一级分类1" label="一级分类" value="1"> </el-option>
            <el-option key="二级分类2" label="二级分类" value="2"> </el-option>
            <el-option key="三级分类3" label="三级分类" value="3"> </el-option>
          </el-select>
        </el-form-item>

        <el-form-item label="上级分类"  v-show="form.treeLevel==3">
          <el-cascader  v-model="form.fullPath" :options="category2Level" :props="{label:'categoryName',value:'id'}" clearable @change="handleCascaderChange"></el-cascader>
        </el-form-item>
        <el-form-item label="上级分类"  v-show="form.treeLevel==2">
          <el-select v-model="form.parentId" placeholder="请选择" clearable >
            <el-option v-for="item in levelOne" :key="item.id" :label="item.categoryName" :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>
    
        <el-form-item label="名称" prop="categoryName">
          <el-input v-model="form.categoryName" placeholder="请输入名称" />
        </el-form-item>

        <el-form-item label="描述" prop="categoryDescription">
          <el-input v-model="form.categoryDescription" placeholder="请输入描述" />
        </el-form-item>
    
        <!-- v-show="form.treeLevel==1" -->
        <el-form-item label="icon" prop="previewUrl" v-show="form.treeLevel==1||form.treeLevel==3">
          <el-row>
            <el-col :span="16">
              <el-image style="width: 100px; height: 100px" :src="form.previewUrl" :preview-src-list="[form.previewUrl]">
              </el-image>
            </el-col>
            <el-col :span="8">
              <el-upload class="upload-demo" ref="fileUpload"  :action="fileUploadUrl" :on-preview="handlePreview"  :disabled="form.treeLevel!=1&&form.treeLevel!=3"
                :headers="headers" :on-success="handleSucccess"  accept="image/jpeg,image/jpeg,image/png"
                :on-remove="handleRemove" :before-remove="beforeRemove" :limit="1" :on-exceed="handleExceed"  :before-upload="handleBeforeUpload"
                :file-list="fileList">
                <el-button size="small" type="primary" :disabled="form.treeLevel!=1 &&form.treeLevel!=3">点击上传</el-button>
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
import { listCategory, findById ,addCategory,updateCategory,delCategory,get2LevelCategory,getOneLevel} from "@/api/miniProgram/category";

import {deleteDocument}  from '@/api/documents'
import { getToken } from '@/utils/auth'

export default {
  name: "category",
 // components: { Treeselect, IconSelect },
  data() {
    return {
      cascaderValue:[],
      category2Level:[],
      // 遮罩层
      loading: false,
      // 显示搜索条件
      showSearch: true,
      // 分类的表格树数据
      categoryList: [],
      // 弹出层标题
      title: "",
      // 是否显示弹出层
      open: false,
      // 是否展开，默认全部折叠
      isExpandAll: false,
      // 重新渲染表格状态
      refreshTable: true,

      //
      levelOne:[],

      // 表单参数
      form: {
        id:undefined,
        treeLevel:undefined,
        parentId:undefined,
        categoryName:undefined,
        categoryDescription:undefined,
        createTime:undefined,
        previewUrl:'',
        IconDoc:null,
        fullPath:[]
      },

    


      //parentId:undefined,


      // 表单校验
      rules: {
        parentId: [
          { required: true, message: "上级是必选项", trigger: "blur" }
        ],
      
        categoryName: [
          { required: true, message: "名称是必填项", trigger: "blur" }
        ],
        treeLevel:[
        { required: true, message: "分类等级是必填项", trigger: "blur" }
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
    this.headers.Authorization="Bearer "+getToken();
    this.getList();
    this.getCategory2Level();
    this.geCatetOneLevel();
  },
  methods: {
    getCategory2Level() {
      get2LevelCategory().then(response => {
        if (response.code == 200) {
          this.category2Level = response.data;
        }
      }
      )
    },
    geCatetOneLevel() {
      getOneLevel().then(response => {
        this.levelOne = response.data;
      })
    },

    /** 查询菜单列表 */
    getList() {
      this.loading = true;
      listCategory(null).then(response => {
        if(response.code  =200){
          this.categoryList =  response.data;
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
        id:undefined,
        treeLevel:undefined,
        parentId:undefined,
        categoryName:undefined,
        categoryDescription:undefined,
        createTime:undefined,
        previewUrl:'',
        IconDoc:null,
        fullPath:[]
      };
      this.fileList=[];
      this.resetForm("form");
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
      
      this.title = "添加";
      this.cascaderValue=[];
      this.resetForm("form");
      this.fileList=[];
      this.open = true;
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


        this.form.id=response.data.category.id;
        this.form.treeLevel=response.data.category.treeLevel;
        this.form.parentId=response.data.category.parentId;
        this.form.categoryName=response.data.category.categoryName;
        this.form.categoryDescription=response.data.category.categoryDescription;
        this.form.createTime=response.data.category.createTime;
        let host = process.env.VUE_APP_BASE_API + "/";
        let url= host +  response.data.category.icon;
        this.form.previewUrl=  url;
        this.form.IconDoc={ documentId:response.data.category.documentId,filePath :response.data.category.icon}
 
        if(  response.data.category.fullPath){
          let idArray=[];
          response.data.category.fullPath.split(',').map((item,index)=>{idArray.push(parseInt(item))});
          this.form.fullPath=idArray;
        }
        if(response.data.icon){
          this.fileList=[{name:response.data.icon.documentName , url:  this.form.previewUrl},
         ]
        }
 
       // this.form=response.data;

       console.log("--------------");
        console.log(this.form);
        this.open=true;
        this.title = "修改分类";
      }).catch(error => {
        console.log("error")
      });

    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            updateCategory(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
              this.geCatetOneLevel();
              this.getCategory2Level();
            });
          } else {
            debugger;
            console.log(this.form);
            addCategory(this.form).then(response => {
              this.$modal.msgSuccess("新增成功");
              this.open = false;
              this.getList();
              this.geCatetOneLevel();
              this.getCategory2Level();
            });
          }
         
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      this.$modal.confirm('是否确认删除名称为"' + row.categoryName + '"的数据项？').then(function() {
       return delCategory(row.id)
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch((error ) => { console.log(error)});
    },

    handleCascaderChange(value){
      if(value){
        this.form.parentId=value[value.length-1]
        this.form.fullPath=value;
      }
     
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
          deleteDocument(this.form.IconDoc.documentId).then((response)=>{
              if(response.code==200){
                this.form.IconDoc=null;
                this.form.previewUrl=''
              }
          }).catch(e=>{console.log(e)});
        
      },
      handleSucccess(response, file, fileList){
    
          this.form.IconDoc=response.data[0];
        //  this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
          // let url= process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
          // console.log(url);
          this.$nextTick(()=>{
            debugger;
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
      },
      
  }
};
</script>
