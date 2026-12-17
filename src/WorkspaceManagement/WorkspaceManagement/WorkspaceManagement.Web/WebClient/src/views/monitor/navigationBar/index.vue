<template>
  <div class="app-container">
    <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" label-width="68px">
      <el-form-item label="导航名称" prop="ipaddr">
        <el-input v-model="queryParams.ipaddr" placeholder="请输入导航名称" clearable @keyup.enter.native="handleQuery" />
      </el-form-item>
      <!-- <el-form-item label="用户名称" prop="userName">
        <el-input
          v-model="queryParams.userName"
          placeholder="请输入用户名称"
          clearable
          @keyup.enter.native="handleQuery"
        />
      </el-form-item> -->
      <el-form-item>
        <el-button type="primary" icon="el-icon-circle-plus" size="mini" @click="handleAdd">新建导航</el-button>
        <el-button type="primary" icon="el-icon-search" size="mini" @click="handleQuery">搜索</el-button>
        <el-button icon="el-icon-refresh" size="mini" @click="resetQuery">重置</el-button>
      </el-form-item>
    </el-form>

    <el-table v-loading="loading" stripe border :data="list.slice((pageNum - 1) * pageSize, pageNum * pageSize)"
      highlight-current-row style="width: 100%;">
      <el-table-column label="序号" type="index" align="center">
        <template slot-scope="scope">
          <span>{{ (pageNum - 1) * pageSize + scope.$index + 1 }}</span>
        </template>
      </el-table-column>
      <el-table-column label="导航编号" align="center" prop="navigationBarId" :show-overflow-tooltip="true" />
      <el-table-column label="导航名称" align="center" prop="barName" :show-overflow-tooltip="true" />
      <el-table-column label="显示序号" align="center" prop="displayNo" sortable />
      <el-table-column label="图标" align="center" prop="Icon" width="180">
        <!-- 图片的显示 -->
        <template slot-scope="scope">
          <img :src="scope.row.icon" min-width="50" height="50" />
        </template>
      </el-table-column>
      <el-table-column label="操作" align="center" class-name="small-padding fixed-width">
        <template slot-scope="scope">
          <el-button size="mini" type="text" icon="el-icon-edit" @click="handleUpdate(scope.row)">修改</el-button>
          <!-- v-hasPermi="['system:role:edit']" -->
          <el-button size="mini" type="text" icon="el-icon-delete" @click="handleDelete(scope.row)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <pagination v-show="total > 0" :total="total" :page.sync="pageNum" :limit.sync="pageSize" />



     <!-- 添加或修改导航对话框 -->
     <el-dialog :title="title" :visible.sync="open" width="650px" append-to-body>
      <el-form  :model="form" ref="form" label-width="100px">
        <el-form-item label="导航名称" prop="barName" :rules="{ required: true, message: '导航名称不能为空', trigger: 'blur' }">
          <el-input v-model="form.barName" placeholder="请输入导航名称" />
        </el-form-item>
        <el-form-item label="显示顺序号" prop="displayNo">
          <el-input-number   v-model="form.displayNo" placeholder="" :min="1" :max="10000" label="显示序号"></el-input-number>
        </el-form-item>
        <el-form-item label="icon" >
          <el-row>
            <el-col :span="16">
              <!-- <img width="80px" :src="form.previewUrl" alt=""> -->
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
        <el-button @click="() => { this.open = false }">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { list, deleteBar, findById,addNav,updateBar,deleteBarIcon } from "@/api/monitor/navigationBar";
import { getToken } from '@/utils/auth'

import {deleteDocument}  from '@/api/documents'



export default {
 // name: "Online",
  data() {
    return {
      // 遮罩层
      loading: true,
      // 总条数
      total: 0,
      // 表格数据
      list: [],
      pageNum: 1,
      pageSize: 10,
      // 查询参数
      queryParams: {
        ipaddr: undefined,
        userName: undefined
      },
      //添加或者打开的对话框 显示控制
      open: false,
      picOpen:false,
      title: '',

      //更新的或者添加的form
      form: {
        navigationBarId: undefined,
        barName: "",
        displayNo:undefined,
        previewUrl:'',
        IconDoc:null,//icon上传成功后返回的document对象
      },

      fileUploadUrl: process.env.VUE_APP_BASE_API+'/'+'Document/UpoldFile',
      fileList:[],
       headers: {
        Authorization: ''
      },
    };
  },
  created() {
    this.getList();
    this.headers.Authorization="Bearer "+getToken();
  },
  methods: {
    
    /** 查询登录日志列表 */
    getList() {
      //let host="http://localhost:5136/";
      let host = process.env.VUE_APP_BASE_API + "/"
      this.loading = true;
      list(this.queryParams).then(response => {
        var tempData = response.data.map((item, index) => {
          item.icon = host + item.icon;
          return item;
        });
        this.list = tempData;
        this.total = response.data.length;
        this.loading = false;
      });
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.pageNum = 1;
      this.getList();
    },
    /** 重置按钮操作 */
    resetQuery() {
      this.resetForm("queryForm");
      this.handleQuery();
    },

    resetForm(formRefName)
    { 
      
      if(formRefName=="form"){
        this.form= {
        navigationBarId: undefined,
        barName: "",
        displayNo:undefined,
        previewUrl:'',
        IconDoc:null,//icon上传成功后返回的document对象
      }
      }
      this.$nextTick(()=>{
                    this.$refs[formRefName].resetFields();
                })         
    },

    /*处理删除操作 */
    handleDelete(row) {
      const barId = row.navigationBarId;
      this.$modal.confirm('删除该导航将会将关联此导航下的内容一起删除.确认要删除数据项吗？').then(function () {
        return deleteBar(barId);
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch((error ) => { $.model.msgError('服务端异常') });
    },
    /*处理更新操作 */
    handleUpdate(row) {
        var _this=this;
      findById(row.navigationBarId).then(response => {
        if (response.code != 200 || response.data == null) {
          this.$modal.msg("未获取到数据");
          return;
        }

        console.log(response)
        this.title="修改"
        let host = process.env.VUE_APP_BASE_API + "/"
        response.data.navigationBar.icon = host +  response.data.navigationBar.icon;

        this.form.previewUrl=  response.data.navigationBar.icon

        this.form.navigationBarId = response.data.navigationBar.navigationBarId;
        this.form.barName=response.data.navigationBar.barName;
        this.form.displayNo=response.data.navigationBar.displayNo;
        this.form.IconDoc={ documentId:response.data.navigationBar.documentId,filePath :response.data.icon.filePath}

        if(response.data.icon){
          this.fileList=[{name:response.data.icon.documentName , url:  this.form.previewUrl},
         ]
        }
        this.open=true;
      }).catch(error => {

      });
    },
    /*显示添加对话框操作 */
    handleAdd() {
      this.title = "添加"
      this.open = true;
      this.fileList=[];
      this.form.previewUrl=''
      this.resetForm('form');
    },
    /** 提交按钮 */
    submitForm: function () {
     // this.$refs["form"].validate(valid => {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.navigationBarId != undefined) {
            // this.form.menuIds = this.getMenuAllCheckedKeys(); 
            updateBar(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
              this.resetForm('form');
              this.fileList=[];
            });
          } else {
             addNav(this.form).then(response => {
              if(response.code==200){
                this.$modal.msgSuccess("新增成功");
                this.open = false;
                this.getList();
                this.resetForm('form');
                this.fileList=[];
              }
            });
          }
        }
      });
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
        console.log(file);
        
        //  deleteDocument(file.response.data[0].documentId).then((response)=>{
        //       if(response.code==200){
        //         this.form.IconDoc=null;
        //         this.form.previewUrl=''
        //       }
        //   }).catch(e=>{console.log(e)});

        deleteBarIcon(this.form.navigationBarId).then((response)=>{
              if(response.code==200){
                this.form.IconDoc=null;
                this.form.previewUrl=''
              }
          }).catch(e=>{console.log(e)});
        
      },
      handleSucccess(response, file, fileList){
      
          this.form.IconDoc=response.data[0];
          this.form.previewUrl=process.env.VUE_APP_BASE_API + "/"+response.data[0].filePath;
        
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

