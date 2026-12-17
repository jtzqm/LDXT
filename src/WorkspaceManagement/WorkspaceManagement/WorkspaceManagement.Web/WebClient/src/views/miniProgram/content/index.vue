<template>
  <div class="app-container">
    <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch">
      <el-form-item label="年级" prop="title">
      <el-select v-model="queryParams.gradeId" placeholder="请选择">
        <el-option
          key="0"
          label="全部"
          value="0">
        </el-option>
        <el-option
          key="1"
          label="小班"
          value="1">
        </el-option>
        <el-option
          key="2"
          label="中班"
          value="2">
        </el-option>
        <el-option
          key="3"
          label="大班"
          value="3">
        </el-option>
      </el-select>
      </el-form-item>
      <el-form-item label="标题" prop="title">
        <el-input
          v-model="queryParams.title"
          placeholder="请输入标题"
          clearable
          @keyup.enter.native="handleQuery"
        />
      </el-form-item>
      <el-form-item label="关键字" prop="keyword">
        <el-input
          style="width:80%"
          v-model="queryParams.keyword"
          placeholder="请输入关键字"
          clearable
          @keyup.enter.native="handleQuery"
        />
      </el-form-item>
      <el-form-item label="导航" >
        <el-cascader v-model="navCascaderValue" :options="navigationsMenusCascader" :props="{label:'name',value:'id'}" clearable @change="handleNavmenuQueryChange"></el-cascader>
      </el-form-item>

      <el-form-item label="分类" >
        <el-cascader v-model="categoryCascaderValue" :options="categoryCascader" :props="{label:'categoryName',value:'id'}" clearable @change="handleCategoryQueryChange"></el-cascader>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
        <el-button icon="el-icon-refresh" size="mini" @click="resetQuery">重置</el-button>
        <el-button
          type="primary"
          plain
          icon="el-icon-plus"
          size="mini"
          @click="handleAdd"
          v-hasPermi="['1001']"
        >新增</el-button>
        <!-- v-hasPermi="['system:menu:add']" -->
      </el-form-item>
    </el-form>

    <el-row :gutter="10" class="mb8">
      <el-col :span="1.5">
        <!-- <el-button
          type="primary"
          plain
          icon="el-icon-plus"
          size="mini"
          @click="handleAdd"
        
        >新增</el-button> -->
        <!-- v-hasPermi="['system:menu:add']" -->
      </el-col>
 
      <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
    </el-row>
    <!--内容 表格 -->
    <el-table
     
      v-loading="loading"
      :data="contentList"
      row-key="contentId"
      highlight-current-row border 
      v-if="refreshTable"
      size="mini"
    >
    <!--       :default-expand-all="isExpandAll"
      :tree-props="{children: 'children', hasChildren: 'hasChildren'}" -->
      <el-table-column label="序号" type="index" align="center">
        <template slot-scope="scope">
          <span>{{ (queryParams.pageNum - 1) * queryParams.pageSize + scope.$index + 1 }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="gradeId" label="年级" :show-overflow-tooltip="true"  width="50" :formatter="gradeTypeFormat" ></el-table-column>
      <el-table-column prop="barName" label="导航名称" :show-overflow-tooltip="true"  width="100" ></el-table-column>
      <el-table-column prop="menuName" label="菜单名称" :show-overflow-tooltip="true"  align="center"    width="100"></el-table-column>
      <el-table-column prop="categories" label="分类标签"  align="center"    width="200">
        <template slot-scope="scope">
          <el-tag v-for="(item ,i) in scope.row.categories" :key="i" size="mini"  style="margin:0 5px">{{item.categoryName}}</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="contentType" label="类型"  align="center" width="200" :formatter="contentTypeFormat" >
      </el-table-column>
      <el-table-column prop="title" label="标题名称" :show-overflow-tooltip="true"  align="center"   width="140"></el-table-column>
      <el-table-column prop="introduction" label="简介" :show-overflow-tooltip="true" width="420"></el-table-column>
      <el-table-column prop="icon" label="图标" align="center" width="120">
        <!-- <template slot-scope="scope">
          <svg-icon :icon-class="scope.row.icon" />
        </template> -->
        <template slot-scope="scope">
          <img :src="scope.row.icon" min-width="65" height="65" />
        </template>
      </el-table-column>
      <el-table-column prop="seq" label="排序" width="60" sort></el-table-column>
      <el-table-column prop="readQty" label="浏览量" width="70"></el-table-column>
      
      <el-table-column label="创建时间" align="center" prop="createTime" width="200">
        <template slot-scope="scope">
          <span>{{ parseTime(scope.row.createTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column label="操作" align="center" fixed="right" width="200" class-name="small-padding fixed-width">
        <!-- <template slot-scope="scope"> -->
      <template slot-scope="scope" v-if="!scope.row.isNavigationBar">
          <el-button 
            size="mini"
            type="text"
            icon="el-icon-edit"
            @click="handleUpdate(scope.row)"
            v-hasPermi="['1002']"
          >修改</el-button>
          <!-- v-hasPermi="['system:menu:edit']" -->

          <el-button
            size="mini"
            type="text"
            icon="el-icon-delete"
            @click="handleDelete(scope.row)"
            v-hasPermi="['1003']"
          >删除</el-button>
          <!-- v-hasPermi="['system:menu:remove']" -->

          <el-dropdown size="mini" @command="(command) => handleCommand(command, scope.row)">
            <!--  v-hasPermi="['system:role:edit']" -->
            <el-button size="mini" type="text" icon="el-icon-d-arrow-right">更多</el-button>
            <el-dropdown-menu slot="dropdown">
              <el-dropdown-item command="handleDocs" icon="el-icon-folder">资源列表</el-dropdown-item>
           <!--      v-hasPermi="['system:role:edit']" -->
              <el-dropdown-item command="handleAuthUser" icon="el-icon-view"
               >预览</el-dropdown-item>
            </el-dropdown-menu>
          </el-dropdown>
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


    <!-- 添加或修改菜单对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="680px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="100px">
 
        <el-form-item label="年级" prop="gradeId"  :rules="{ required: true, message: '请选择年级', trigger: 'blur' }" >
          <el-select v-model="form.gradeId" placeholder="请选择" clearable @change="gradeTypeFormat">
            <el-option
              key="1"
              label="小班"
              value="1">
            </el-option>
            <el-option
              key="2"
              label="中班"
              value="2">
            </el-option>
            <el-option
              key="3"
              label="大班"
              value="3">
            </el-option>
          </el-select>
        </el-form-item>
       
        <el-form-item label="资源菜单" :rules="{ required: true, message: '请选择文档对应的菜单', trigger: 'blur' }" prop="navCascaderCreateValue">
              <el-cascader v-model="form.navCascaderCreateValue" :options="navigationsMenusCascader" :props="{label:'name',value:'id'}"
                clearable @change="handleNavmenuCreateChange"></el-cascader>
            </el-form-item>

                   
        <el-form-item label="资源分类" prop="categoryIdsCascader"  :rules="{ required: true, message: '请选择文档对应的分类', trigger: 'blur' }" >
          <el-cascader style="width:100%" :options="categoryCascader"    v-model="form.categoryIdsCascader" 
            :props="{label:'categoryName',value:'id', multiple: true }" clearable @change="handleCategoryCreateChange"></el-cascader>
            </el-form-item>
        <el-form-item label="类型" prop="contentType"  :rules="{ required: true, message: '请选择文档对应的类型', trigger: 'blur' }" >
            <el-select v-model="form.contentType" placeholder="请选择" clearable @change="contentTypeFormat">
              <el-option
                key='1'
                label="常规文档"
                value='1'>
              </el-option>
              <el-option
                key='2'
                label="优秀文档"
                value='2'>
              </el-option>
            </el-select>
          </el-form-item>
        <el-form-item label="资源标题" prop="title"  :rules="{ required: true, message: '请输入标题', trigger: 'blur' }" >
          <el-input v-model="form.title" placeholder="请输入资源标题" />
        </el-form-item>

        <el-form-item label="资源简介" prop="introduction"   :rules="{ required: true, message: '请输入简介', trigger: 'blur' }">
          <el-input v-model="form.introduction" type="textarea" placeholder="请输入内容"></el-input>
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
              <el-upload class="upload-demo" ref="fileUpload"  :action="fileUploadUrl"  
                :headers="headers" :on-success="handleSucccess"  accept=".png,.jpg,.jpeg"
                :on-remove="handleRemove" :before-remove="beforeRemove" :limit="1" :on-exceed="handleExceed"  :before-upload="handleBeforeUpload"
                :file-list="fileList">
                <el-button size="small" type="primary">点击上传</el-button>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，且不超过2MB</div>
                <!-- accept="image/jpeg,image/jpeg,image/png" -->
              </el-upload>
            </el-col>
          </el-row>
       </el-form-item>


       <el-form-item label="预览内容">
          <el-row>
            <el-col :span="24">
              <!--  list-type="picture-card" -->
              <el-upload class="upload-demo" ref="fileUpload"  
                 :action="fileUploadUrl" 
                :on-preview="previewFile"  
                :headers="headers" :on-success="previewhandleSucccess"  accept=".gif,.png,.jpg,.jpeg,.mp4"
                :on-remove="previewhandleRemove" 
                :before-remove="previewbeforeRemove" 
                 :on-exceed="previewhandleExceed" 
                  :before-upload="previewhandleBeforeUpload"
                :file-list="previewFileList">
                <el-button size="small" type="primary">点击上传</el-button>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png/mp4文件，且不超过50MB</div>
              </el-upload>
            </el-col>
          </el-row>
       </el-form-item>

       <el-form-item label="资源">
          <el-row>
            <el-col :span="24">
              <el-upload class="upload-demo" ref="fileUpload" 
                 :action="fileUploadUrl"  multiple
                :headers="headers" :on-success="resourcehandleSucccess"  
                 accept=".gif,.png,.jpg,.jpeg,.doc,.docx,.ppt,.pptx,.pdf,.xlsx,.xls,.mp3,.mp4"
                :on-remove="resourcehandleRemove" 
                :before-remove="resourcebeforeRemove" 
                :on-exceed="resourcehandleExceed" 
                :before-upload="resourcehandleBeforeUpload"
                :on-preview="previewFile"
                :file-list="resourceFileList">
                <el-button size="small" type="primary">点击上传</el-button>
                <div slot="tip" class="el-upload__tip">上传的文件不超过50MB</div>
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
  
  
  <!-- 文件(资源列表) -->
  <el-dialog title="资源列表" :visible.sync="docsListOpen">
    <el-table :data="documentList" border size="mini" style="width: 100%">
      <el-table-column prop="documentName" label="文档名称" width="180">
      </el-table-column>
      <el-table-column prop="documentType" label="类型" width="180">
      </el-table-column>
      <el-table-column label="创建时间" align="center" prop="createTime">
        <template slot-scope="scope">
          <span>{{ parseTime(scope.row.createTime) }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="address" label="操作">
          <template slot-scope="scope" v-if="!scope.row.isNavigationBar">
          <el-button size="mini" type="text" icon="el-icon-edit" @click="handleDocPreview(scope.row)">预览</el-button>
          <el-button size="mini" type="text" icon="el-icon-download" @click="handleDocDownload(scope.row)">下载</el-button>
        </template>
      </el-table-column>
    </el-table>
  </el-dialog>
  
  <el-dialog title="预览"  :visible.sync="previewDialog" @close="closePreviewDialogHanddle">
    <el-image v-if="preResourceItem.fileType =='png' || preResourceItem.fileType =='jpg'" :src="preResourceItem.filePath"></el-image>
    <video ref="videoRef" style="width:100%" controls v-if="preResourceItem.fileType =='mp4'" :src="preResourceItem.filePath"> </video>
  </el-dialog>
  
  </div>
</template>

<script>
//import {getNavMenusCascader , getNavMenusByBarId, findById ,deleteMiniMenu,addMenu,updateMenu} from "@/api/miniProgram/miniProMenu";

 import {getContents, findById ,delContent,addContent,updateContent,getContentDocs,delContentDoc} from "@/api/miniProgram/contents";

 import {getNavMenusCascader } from "@/api/miniProgram/miniProMenu";

import { listCategory} from "@/api/miniProgram/category";



 

import {deleteDocument}  from '@/api/documents'
import { getToken } from '@/utils/auth'

export default {
  name: "miniProMenu",
 // components: { Treeselect, IconSelect },
  data() {
    return {
      props: { multiple: true },
      // 查询 分类选择的
      categoryCascaderValue:[],
      //查询选择的导航-菜单
      navCascaderValue:[],
      //导航数据
       
      navigationsMenusCascader:[],
      //分类数据
      categoryCascader:[],

      //创建内容时，对应的导航菜单
      navCascaderCreateValue:[],

      total:0,


      // 遮罩层
      loading: false,
      // 显示搜索条件
      showSearch: true,
      // 内容表格
      contentList: [],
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
        title: undefined,
        keyword: undefined,
        menuId:undefined,
        categoryId:undefined,
        gradeId:"0",
        pageNum:1,
        pageSize: 10,
      },
      // 表单参数
      form: {
        contentId:undefined,
        menuId:undefined,
        seq:undefined,
        title:'',
        introduction:undefined,
        iconDoc:null,
        previewUrl:'',
        previewDocs:[],
        resourceDocs:[],
        categoryIds:[],
        categoryIdsCascader:[],
        navCascaderCreateValue:[],
        contentType:-1,
        gradeId:undefined
      },
      // 表单校验
      rules: {
       
      },
        //图标上传的接口
     fileUploadUrl: process.env.VUE_APP_BASE_API+'/'+'Document/UpoldFile',      
      fileList: [],
      headers: {
        Authorization: ''
      },
      //预览图片
      previewFileList:[],

      //资源文件
      resourceFileList:[],
      

      //文档列表
      documentList:[],
      docsListOpen:false,


      previewDialog:false,
      preResourceItem:{fileType:null,filePath:''},
    };
  },
  created() {
    this.getList();
    //list().then(response=>{this.navigations=response.data});
    this.headers.Authorization="Bearer "+getToken();
    this.getCategoryCascader();
    this.getNavMenusCascader();
  },
  methods: {
    contentTypeFormat(row){
      switch(row.contentType){
        case 1:
          return '常规文档';
        case 2:
          return '优秀文档'
      }

    },
    gradeTypeFormat(row){
      switch(row.gradeId){
        case 0:
          return '全部';
        case 1:
          return '小班'
        case 2:
          return '中班'
        case 3:
          return '大班'
      }
    },
    // 选择图标
    selected(name) {
      this.form.icon = name;
    },
    /** 查询菜单列表 */
    getList() {
      this.loading = true;
      this.contentList=[];
 
      getContents(this.queryParams).then(response => {
        if(response.code  =200){
          let host = process.env.VUE_APP_BASE_API + "/"
          var tempData = response.data.data.map((item, index) => {item.icon = host + item.icon; return item;})
          this.contentList=[];
          this.contentList =  response.data.data;
          this.total=response.data.dataTotal;
        }
        else {
          this.$modal.msg("获取数据失败,"+response.message);
        }
        this.loading = false;
      }).catch(e=>{
        this.loading = false;
      });
    },
    getCategoryCascader(){
      listCategory().then(response=>{
        this.categoryCascader=response.data;
      })
    },
    getNavMenusCascader(){
      getNavMenusCascader().then(response=>{
        this.navigationsMenusCascader=response.data;
      })
    },

    // 取消按钮
    cancel() {
      this.open = false;
      this.reset();
    },
    // 表单重置
    reset() {
      this.form = {
        contentId:undefined,
        menuId:undefined,
        navCascaderCreateValue:[],
        seq:undefined,
        menuName:undefined,
        categoryIds:[],
        categoryIdsCascader:[],
        previewUrl:'',
        iconDoc:null,
        previewDocs:[],
        resourceDocs:[]
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum=1;
      this.getList();
    },
    /** 重置按钮操作 */
    resetQuery() {
      this.resetForm("queryForm");
      this.handleQuery();
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.$nextTick(()=>{
        this.reset();
        this.open = true;
      })   
      this.navCascaderCreateValue=[],
      
      this.title = "添加菜单";
      this.resetForm("form");
      this.fileList=[];
      this.previewFileList=[];
      this.resourceFileList=[];

    },
 
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.reset();
      findById(row.contentId).then(response => {

        if (response.code != 200 || response.data == null) {
          
          this.$modal.msg("未获取到数据");
          return;
        }
        this.form=response.data;
        //踩坑教学：页面渲染类型为string，后台返回int。select无法正常显示
        this.form.contentType = String(response.data.contentType);
        this.form.gradeId = String(response.data.gradeId);
        debugger;
        let host = process.env.VUE_APP_BASE_API + "/"
       
        //  this.form.categoryIdsCascader=response.data.categoryIdsCascader;
        //  this.form.navCascaderCreateValue=response.data.navCascaderCreateValue;
      
        //预览图片
       // this.previewFileList=response.data.previewDocs;

        //资源文件
        this.resourceFileList=response.data.resourceDocs;
     
        if(response.data.iconDoc!=null){
          let previewUrl= host +  response.data.iconDoc.filePath.replace("\\","/");
          this.form.previewUrl=  previewUrl;
          this.fileList=[{name:response.data.iconDoc.documentName , url:  host+response.data.iconDoc.filePath},
         ]
        }
        this.previewFileList=[]
        if(response.data.previewDocs){
          response.data.previewDocs.forEach( (item,i)=>{
            this.previewFileList.push({name:item.documentName,url:host+item.filePath.replace("\\","/"),response:{data:[item]}});
          });
        } 
        this.resourceFileList=[];
        if(response.data.resourceDocs){
          response.data.resourceDocs.forEach( (item,i)=>{
            this.resourceFileList.push({name:item.documentName,url:host+item.filePath.replace("\\","/"),response:{data:[item]}});
          });
        } 
        this.open=true;
        this.title = "修改发布内容";
      }).catch(error => {
          console.log("发生错误"+error)
      });

    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.contentId != undefined) {
            updateContent(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
            });
          } else {
            addContent(this.form).then(response => {
              this.$modal.msgSuccess("新增成功");
              this.open = false;
              this.getList();
            });
          }
          this.fileList=[];
          this.previewFileList=[];
          this.resourceFileList=[];
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      console.log(row)
      this.$modal.confirm('是否确认删除名称为"' + row.title + '"的数据项？').then(function() {
        console.log(row);
       return delContent(row.contentId)
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch((error ) => { console.log(error)});
    },

  // 更多操作触发
  handleCommand(command, row) {
      switch (command) {
        case "handleDocs":
          this.handleShowdocs(row);
          break;
        case "handleAuthUser":
          this.handleAuthUser(row);
          break;
        default:
          break;
      }
    },
    handleShowdocs(row){
      getContentDocs(row.contentId).then(response=>{
         this.documentList=response.data;
         this.docsListOpen=true;
      })
    },
    //资源列表下载
    handleDocDownload(row) {
      let url = row.filePath;
      let filename=row.documentName;
      var alink = document.createElement("a");
      alink.href = process.env.VUE_APP_BASE_API + '/' + url;
      alink.target='_blank';
      alink.download = filename
      alink.click();
    },


    /* icon文件上传相关 在下面 */
 

      beforeRemove(file, fileList) {
        console.log(file);
        return this.$confirm(`确定移除 ${ file.name }？`);
      },

      handleExceed(files, fileList) {
        this.$message.warning(`当前限制选择 1 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
      handleRemove(file, fileList) {
        delContentDoc({contentId:this.form.contentId,documentId:this.form.iconDoc.documentId,docType:3}).then((response)=>{
              if(response.code==200){
                this.form.iconDoc=null;
                this.form.previewUrl=''
              }
          }).catch(e=>{console.log(e)});

          // deleteDocument(this.form.iconDoc.documentId).then((response)=>{
          //     if(response.code==200){
          //       this.form.iconDoc=null;
          //       this.form.previewUrl=''
          //     }
          // }).catch(e=>{console.log(e)});
        
      },
      handleSucccess(response, file, fileList){
      
          this.form.iconDoc=response.data[0];
         // this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
        
          this.$nextTick(()=>{
            this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath.replace("\\","/");
                })         
      },
      handleBeforeUpload(file){
        return new Promise((resolve, reject) => {
        const suffix = file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/jpeg'
        const isLt1M = file.size>1024*1024*2;
        if (!suffix) {
          this.$message.error('只能上传图片！')
          return reject(false);
        }
        if (isLt1M) {
          this.$message.error('上传图片大小不能超过2MB!')
          return reject(false);
        }
        resolve(true);
      })
      },


    /* 预览文件上传相关 */
    handlePreview(data){
      console.log('预览')
      console.log(data);
    },

    previewbeforeRemove(file, fileList) {
        return this.$confirm(`确定移除 ${ file.name }？`);
      },

      previewhandleExceed(files, fileList) {
        this.$message.warning(`当前限制选择 1 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
      previewhandleRemove(file, fileList) {
          let docId=file.response.data[0].documentId;
          // deleteDocument(docId).then((response)=>{
          //     if(response.code==200){
          //       this.form.previewDocs=this.form.previewDocs.filter(item=>item.documentId!=docId);
          //       console.log( '预览列表')
          //        console.log(  this.form.previewDocs)
          //     }
          // }).catch(e=>{console.log(e)});

          delContentDoc({contentId:this.form.contentId,documentId:docId,docType:1}).then((response)=>{
              if(response.code==200){
                this.form.previewDocs = this.form.previewDocs.filter(item => item.documentId != docId);
                console.log(this.form.previewDocs)
              }
          }).catch(e=>{console.log(e)});
        
      },
      previewhandleSucccess(response, file, fileList){
        debugger;
         this.form.previewDocs.push(response.data[0]);
      },
      previewhandleBeforeUpload(file){
        return new Promise((resolve, reject) => {
          console.log(file);
          debugger;
        const suffix = file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/jpeg' || file.type==="video/mp4"
        const isLt1M = file.size>1024*1024*50;
        if (!suffix) {
          this.$message.error('文件类型不匹配！')
          return reject(false);
        }
        if (isLt1M) {
          this.$message.error('上传图片大小不能超过50MB!')
          return reject(false);
        }
        resolve(true);
      })
      },


    /* 上传完文件的预览 */
    previewFile(file){
      this.preResourceItem={fileType:'',filePath:''};
      this.preResourceItem.fileType=file.response.data[0].fileType;
      this.preResourceItem.filePath=process.env.VUE_APP_BASE_API+"/" +file.response.data[0].filePath;
      this.previewDialog=true;
    },

    //资源预览对话框关闭回调
    closePreviewDialogHanddle(){
      if(this.preResourceItem.fileType=='mp4'){
        this.$refs.videoRef.pause();
      }
    },


     resourcebeforeRemove(file, fileList) {
        return this.$confirm(`确定移除 ${ file.name }？`);
      },

      resourcehandleExceed(files, fileList) {
        this.$message.warning(`当前限制选择 1 个文件，本次选择了 ${files.length} 个文件，共选择了 ${files.length + fileList.length} 个文件`);
      },
      resourcehandleRemove(file, fileList) {
          let docId=file.response.data[0].documentId;
          // deleteDocument(docId).then((response)=>{
          //     if(response.code==200){
          //       this.form.resourceDocs=this.form.resourceDocs.filter(item=>item.documentId!=docId);
          //       console.log( '预览列表')
          //        console.log(  this.form.previewDocs)
          //     }
          // }).catch(e=>{console.log(e)});

          delContentDoc({contentId:this.form.contentId,documentId:docId,docType:2}).then((response)=>{
              if(response.code==200){
                this.form.resourceDocs = this.form.resourceDocs.filter(item => item.documentId != docId);
              }
          }).catch(e=>{console.log(e)});
        
      },
      resourcehandleSucccess(response, file, fileList){
         this.form.resourceDocs.push(response.data[0]);
      },
      resourcehandleBeforeUpload(file){
        return new Promise((resolve, reject) => {
         var acceptList=[  ".gif",".png",".jpg",".jpeg",".doc",".docx",".ppt",".pptx",".pdf",".xlsx",".xls",".mp3",".mp4"]
         let extName=  file.name.substring(file.name.lastIndexOf("."));
         const suffix =   acceptList.indexOf(extName)>-1;
       // const suffix = file.type === 'image/jpg' || file.type === 'image/png' || file.type === 'image/jpeg'
        const isLt1M = file.size>1024*1024*50;
        if (!suffix) {
          this.$message.error('文件格式错误！')
          return reject(false);
        }
        if (isLt1M) {
          this.$message.error('上传图片大小不能超过50MB!')
          return reject(false);
        }
        resolve(true);
      })
      },


      handleCategoryCreateChange(value){
        this.form.categoryIds=[]
        if(value==null || value.length<1){
          return;
        }
        for(let i=0;i<value.length;i++){
           this.form.categoryIds.push(value[i][2])
        }
      
      },
      handleNavmenuCreateChange(value){
        this.form.menuId="";
        if(value==null || value.length<1){
          return;
        }
        this.form.menuId=value[value.length-1];
      },

      //查询时候 分类 选择框 changed 事件
      handleCategoryQueryChange(value){
        this.queryParams.categoryId=value[value.length-1]
      },
    //查询时候 导航菜单 选择框 changed 事件
    handleNavmenuQueryChange(value) {
      this.queryParams.menuId=value[value.length-1]
    }
  }
};
</script>
