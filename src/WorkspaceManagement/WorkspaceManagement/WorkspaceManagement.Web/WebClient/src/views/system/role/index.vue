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
          v-hasPermi="['301']"
        >新增</el-button>
     
      </el-col>
      <!-- <el-col :span="1.5">
        <el-button
          type="success"
          plain
          icon="el-icon-edit"
          size="mini"
          :disabled="single"
          @click="handleUpdate"
           v-hasPermi="['system:role:edit']" 
        >修改</el-button>
      </el-col> -->
      <el-col :span="1.5">
        <el-button
          type="danger"
          plain
          icon="el-icon-delete"
          size="mini"
          :disabled="multiple"
          @click="handleDeleteMany"
          v-hasPermi="['303']"
        >删除</el-button>
      
      </el-col>
      <!-- <el-col :span="1.5">
        <el-button
          type="warning"
          plain
          icon="el-icon-download"
          size="mini"
          @click="handleExport"
          v-hasPermi="['system:role:export']" 
        >导出</el-button>
        
      </el-col> -->
      <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
    </el-row>

    <el-table v-loading="loading" :data="roleList" @selection-change="handleSelectionChange">
      <el-table-column type="selection" width="55" align="center"  prop="id" label="Id" />
      <el-table-column label="角色编号" prop="id"  />
      <el-table-column label="角色名称" prop="roleName" :show-overflow-tooltip="true"  />

      <el-table-column label="备注" prop="remarks"  />
<!-- 
      <el-table-column label="状态" align="center" width="100">
        <template slot-scope="scope">
          <el-switch
            v-model="scope.row.status"
            active-value="0"
            inactive-value="1"
            @change="handleStatusChange(scope.row)"
          ></el-switch>
        </template>
      </el-table-column> -->
 
      <el-table-column label="操作" align="center" class-name="small-padding fixed-width">
        <template slot-scope="scope">
          <el-button
            size="mini"
            type="text"
            icon="el-icon-edit"
            @click="handleUpdate(scope.row)"
            v-hasPermi="['302']"
          >修改</el-button>
         
          <el-button
            size="mini"
            type="text"
            icon="el-icon-delete"
            @click="handleDelete(scope.row)"
            v-hasPermi="['303']"
          >删除</el-button>
          <!--  v-hasPermi="['system:role:remove']" -->
          <el-dropdown size="mini" @command="(command) => handleCommand(command, scope.row)"  v-hasPermi="['304']" >
            <el-button size="mini" type="text" icon="el-icon-d-arrow-right">更多</el-button>
            <el-dropdown-menu slot="dropdown">
              <el-dropdown-item command="handleDataScope" icon="el-icon-circle-check"
           >分配权限</el-dropdown-item>
           <!--      v-hasPermi="['system:role:edit']" -->
              <!-- <el-dropdown-item command="handleAuthUser" icon="el-icon-user"
                v-hasPermi="['system:role:edit']">分配用户</el-dropdown-item> -->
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

    <!-- 添加或修改角色配置对话框 -->
    <el-dialog :title="title" :visible.sync="open" width="650px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="角色名称" prop="roleName">
          <el-input v-model="form.roleName" placeholder="请输入角色名称" />
        </el-form-item>
        <el-form-item label="公司" prop="companyId">
          <el-select size="large" v-model="form.companyId" placeholder="公司"  clearable style="width: 100%">
            <el-option v-for="dept in allCompanys" :key="dept.companyName" :label="dept.companyName" :value="dept.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remarks" type="textarea" placeholder="请输入内容"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm">确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 分配角色数据权限对话框 -->
    <el-dialog :title="title" :visible.sync="openDataScope" width="600px" append-to-body>
      <el-form :model="form" label-width="80px">
        <el-form-item label="角色名称">
          <el-input v-model="form.roleName" :disabled="true" />
        </el-form-item>
        

        <!-- <el-form-item label="权限字符">
          <el-input v-model="form.roleKey" :disabled="true" />
        </el-form-item>
        <el-form-item label="权限范围">
          <el-select v-model="form.dataScope" @change="dataScopeSelectChange">
            <el-option
              v-for="item in dataScopeOptions"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            ></el-option>
          </el-select>
        </el-form-item> -->
        <el-form-item label="数据权限" >
          <!-- <el-checkbox v-model="deptExpand" @change="handleCheckedTreeExpand($event, 'menu')">展开/折叠</el-checkbox>
          <el-checkbox v-model="deptNodeAll" @change="handleCheckedTreeNodeAll($event, 'menu')">全选/全不选</el-checkbox> -->
          <!-- <el-checkbox v-model="form.deptCheckStrictly" @change="handleCheckedTreeConnect($event, 'menu')">父子联动</el-checkbox> -->
          <!-- <el-tree
            class="tree-border"
            :data="menuOptions"
            show-checkbox
            default-expand-all
            ref="menu"
            node-key="id"
            empty-text="加载中，请稍候"
            :props="defaultProps"
            check-strictly
            :default-checked-keys="checkFuncs"
          ></el-tree> -->
          <!--   :check-strictly="!form.deptCheckStrictly" -->
       
 
          <el-tree :data="menuOptions"
                         show-checkbox
                         node-key="id"
                         ref="menu"
                         check-strictly
                         check-on-click-node
                         @check="treeCheck"
                         default-expand-all
                         :default-checked-keys="checkFuncs"
                         :props="defaultProps">
                    <span slot-scope="{ node, data }">
                        <span>
                            <i :class="data.icon" aria-hidden="true"></i>
                            <span style="color :#463B3E;padding-left:6px">{{ node.label }}</span>
                        </span>
                    </span>
                </el-tree>

             <!-- :default-checked-keys="checkFuncs" -->
          <!--  @check="treeCheck"  -->
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitDataScope">确 定</el-button>
        <el-button @click="cancelDataScope">取 消</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { listRole, getRole, delRole, addRole, updateRole, dataScope, changeRoleStatus, deptTreeSelect } from "@/api/system/role";
import { treeselect as menuTreeselect, roleMenuTreeselect } from "@/api/system/menu";
import { getall as getCompanyAll } from "@/api/system/company";

export default {
  name: "Role",
 // dicts: ['sys_normal_disable'],
  data() {
    return {
      allCompanys:[],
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
      // 角色表格数据
      roleList: [],
      // 弹出层标题
      title: "",
      // 是否显示弹出层
      open: false,
      // 是否显示弹出层（数据权限）
      openDataScope: false,
      menuExpand: false,
      menuNodeAll: false,
      deptExpand: true,
      deptNodeAll: false,
      // 日期范围
      dateRange: [],
      // 数据范围选项
      dataScopeOptions: [
        {
          value: "1",
          label: "全部数据权限"
        },
        {
          value: "2",
          label: "自定数据权限"
        },
        {
          value: "3",
          label: "本部门数据权限"
        },
        {
          value: "4",
          label: "本部门及以下数据权限"
        },
        {
          value: "5",
          label: "仅本人数据权限"
        }
      ],
      // 菜单列表
      menuOptions: [],
      //角色已经存在的菜单列表
      checkFuncs:[],

      // 部门列表
      deptOptions: [],
      // 查询参数
      queryParams: {
        pageNum: 1,
        pageSize: 10,
        roleName: undefined,
        roleKey: undefined,
        status: undefined
      },
      // 表单参数
      form: {},
      defaultProps: {
        children: "children",
        label: "label"
      },
      // 表单校验
      rules: {
        roleName: [
          { required: true, message: "角色名称不能为空", trigger: "blur" }
        ],
        roleKey: [
          { required: true, message: "权限字符不能为空", trigger: "blur" }
        ],
        roleSort: [
          { required: true, message: "角色顺序不能为空", trigger: "blur" }
        ],
        companyId: [
          { required: true, message: "公司不能为空", trigger: "blur" }
        ]
      }
    };
  },
  created() {
    this.getList();
    this.getallCompany();
  },
  methods: {
    getallCompany(){
      getCompanyAll().then(rst=>{
        if(rst.code==200){
          this.allCompanys=rst.data;
        }
      })
    },

    /** 查询角色列表 */
    getList() {
      this.loading = true;
      listRole(this.addDateRange(this.queryParams, this.dateRange)).then(response => {
          this.roleList = response.data;
          this.total = response.data.length;
          this.loading = false;
        }
      );
    },
    /** 查询菜单树结构 */
    getMenuTreeselect() {
      menuTreeselect().then(response => {
        this.menuOptions = response.data;
      });
    },
    // 所有菜单节点数据
    getMenuAllCheckedKeys() {
      // 目前被选中的菜单节点
      let checkedKeys = this.$refs.menu.getCheckedKeys();
      // 半选中的菜单节点
      let halfCheckedKeys = this.$refs.menu.getHalfCheckedKeys();
      checkedKeys.unshift.apply(checkedKeys, halfCheckedKeys);
      return checkedKeys;
    },
    // 所有部门节点数据
    getDeptAllCheckedKeys() {
      // 目前被选中的部门节点
      let checkedKeys = this.$refs.dept.getCheckedKeys();
      // 半选中的部门节点
      let halfCheckedKeys = this.$refs.dept.getHalfCheckedKeys();
      checkedKeys.unshift.apply(checkedKeys, halfCheckedKeys);
      return checkedKeys;
    },
    /** 根据角色ID查询菜单树结构 */
    getRoleMenuTreeselect(roleId) {
      return roleMenuTreeselect(roleId).then(response => {
        this.menuOptions = response.data.nodes;
        this.checkFuncs=response.data.chedkedFuncs;
        return response;
      });
    },
    /** 根据角色ID查询部门树结构 */
    getDeptTree(roleId) {
       deptTreeSelect(roleId).then(response => {
        console.log('根据角色ID查询部门树结构');
        console.log(response);
        debugger;
        this.deptOptions = response.data;
        //return response;
      });
    },
    // 角色状态修改
    handleStatusChange(row) {
      let text = row.status === "0" ? "启用" : "停用";
      this.$modal.confirm('确认要"' + text + '""' + row.roleName + '"角色吗？').then(function() {
        return changeRoleStatus(row.id, row.status);
      }).then(() => {
        this.$modal.msgSuccess(text + "成功");
      }).catch(function() {
        row.status = row.status === "0" ? "1" : "0";
      });
    },
    // 取消按钮
    cancel() {
      this.open = false;
      this.reset();
    },
    // 取消按钮（数据权限）
    cancelDataScope() {
      this.openDataScope = false;
      this.reset();
    },
    // 表单重置
    reset() {
      if (this.$refs.menu != undefined) {
        this.$refs.menu.setCheckedKeys([]);
      }
      this.menuExpand = false,
      this.menuNodeAll = false,
      this.deptExpand = true,
      this.deptNodeAll = false,
      this.form = {
        id: undefined,
        roleName: undefined,
        // roleSort: 0,
        // menuIds: [],
        // menuCheckStrictly: true,
        // deptCheckStrictly: true,
        remarks: undefined
      };
      this.resetForm("form");
    },
    /** 搜索按钮操作 */
    handleQuery() {
      this.queryParams.pageNum = 1;
      this.getList();
    },
    /** 重置按钮操作 */
    resetQuery() {
      this.dateRange = [];
      this.resetForm("queryForm");
      this.handleQuery();
    },
    // 多选框选中数据
    handleSelectionChange(selection) {
      this.ids = selection.map(item => item.id)
      this.single = selection.length!=1
      this.multiple = !selection.length
    },
    // 更多操作触发
    handleCommand(command, row) {
      console.log("command,",command)
      switch (command) {
        case "handleDataScope":
          this.handleDataScope(row);
          break;
        case "handleAuthUser":
          this.handleAuthUser(row);
          break;
        default:
          break;
      }
    },
    // 树权限（展开/折叠）
    handleCheckedTreeExpand(value, type) {
      if (type == 'menu') {
        let treeList = this.menuOptions;
        for (let i = 0; i < treeList.length; i++) {
          this.$refs.menu.store.nodesMap[treeList[i].id].expanded = value;
        }
      // } else if (type == 'dept') {
      //   let treeList = this.menuOptions;
      //   for (let i = 0; i < treeList.length; i++) {
      //     this.$refs.dept.store.nodesMap[treeList[i].id].expanded = value;
      //   }
       }
    },
    // 树权限（全选/全不选）
    handleCheckedTreeNodeAll(value, type) {
      debugger;
      if (type == 'menu') {
        this.$refs.menu.setCheckedNodes(value ? this.menuOptions: []);
      } else if (type == 'dept') {
        this.$refs.dept.setCheckedNodes(value ? this.deptOptions: []);
      }
    },
    // 树权限（父子联动）
    handleCheckedTreeConnect(value, type) {
      if (type == 'menu') {
        this.form.menuCheckStrictly = value ? true: false;
      } else if (type == 'dept') {
        this.form.deptCheckStrictly = value ? true: false;
      }
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
  
      this.open = true;
      this.title = "添加角色";
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.reset();
      const roleId = row.id ;
      getRole(roleId).then(response => {
        this.form = response.data;
        this.open = true;
        // this.$nextTick(() => {
        //   roleMenu.then(res => {
        //     let checkedKeys = res.checkedKeys
        //     checkedKeys.forEach((v) => {
        //         this.$nextTick(()=>{
        //             this.$refs.menu.setChecked(v, true ,false);
        //         })
        //     })
        //   });
        // });
        this.title = "修改角色";
      });
    },
    /** 选择角色权限范围触发 */
    dataScopeSelectChange(value) {
      if(value !== '2') {
        this.$refs.dept.setCheckedKeys([]);
      }
    },
    /** 分配数据权限操作 */
    handleDataScope(row) {
      this.reset();
     getRole(row.id).then(rsp=>{
        this.form.id=rsp.data.id;
        this.form.roleName=rsp.data.roleName;
        this.form.remarks=rsp.data.remarks;
        this.form.menuCheckStrictly=true;
      }).catch(e=>{});
     // const deptTreeSelect = this.getDeptTree(row.roleId);
      this. getRoleMenuTreeselect(row.id);
      this.title = "分配数据权限";
      this.openDataScope = true;
      // getRole(row.roleId).then(response => {
      //   this.form = response.data;
      //   this.openDataScope = true;
      //   // this.$nextTick(() => {
      //   //   deptTreeSelect.then(res => {
      //   //     this.$refs.dept.setCheckedKeys(res.checkedKeys);
      //   //   });
      //   // });
      //   this.title = "分配数据权限";
      // });
    },
    /** 分配用户操作 */
    handleAuthUser: function(row) {
      const roleId = row.id;
      this.$router.push("/system/role-auth/user/" + roleId);
    },
    /** 提交按钮 */
    submitForm: function() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            // this.form.menuIds = this.getMenuAllCheckedKeys();
            updateRole(this.form).then(response => {
              this.$modal.msgSuccess("修改成功");
              this.open = false;
              this.getList();
            });
          } else {
            // this.form.menuIds = this.getMenuAllCheckedKeys();
            addRole(this.form).then(response => {
              this.$modal.msgSuccess("新增成功");
              this.open = false;
              this.getList();
            });
          }
        }
      });
    },
    /** 提交按钮（数据权限） */
    submitDataScope: function() {
       let selectedNodes= this.$refs.menu.getCheckedNodes();
       this.form.menuIds=[];
       for(let i = 0; i < selectedNodes.length;i++){
          this.form.menuIds.push(selectedNodes[i].id);
       }
      debugger;
       let updateRoleMenus={};
       updateRoleMenus.roleId=this.form.id;
       updateRoleMenus.menuIds=this.form.menuIds;
       console.log(updateRoleMenus);
      dataScope(updateRoleMenus).then(response => {
          this.$modal.msgSuccess("修改成功");
          this.openDataScope = false;
          this.getList();
        });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      const roleIds =[];
        roleIds.push(row.id)// row.roleId || this.ids;
      this.$modal.confirm('是否确认删除角色编号为"' + roleIds + '"的数据项？').then(function() {
        return delRole(roleIds);
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch(() => {});
    },
    //删除多个用户
    handleDeleteMany(){
      var roleIds =[];
      roleIds= this.ids;
      this.$modal.confirm('是否确认删除角色编号为"' + roleIds.toString() + '"的数据项？').then(function() {
        return delRole(roleIds);
      }).then(() => {
        this.getList();
        this.$modal.msgSuccess("删除成功");
      }).catch(() => {});
    },
    /** 导出按钮操作 */
    handleExport() {
      this.download('system/role/export', {
        ...this.queryParams
      }, `role_${new Date().getTime()}.xlsx`)
    },
    /* 权限树的点击事件*/
    treeCheck: function (value1, selectNodes) {
              
                //选中状态
                if (selectNodes.checkedKeys.indexOf(value1.id) > -1) {
                    var checkedIds = [];
                    checkedIds.push(value1.parentId);
                    if (value1.children != null) {
                        for (var i = 0; i < value1.children.length; i++) {
                            checkedIds.push(value1.children[i].id);
                        }
                    }
                    for (var i = 0; i < selectNodes.checkedNodes.length; i++) {
                        checkedIds.push(selectNodes.checkedNodes[i].id);
                    }
                    this.$refs.menu.setCheckedKeys(checkedIds, true);
                   // this.$refs.funcTree.setChecked(checkedIds,false,false);
                }
            },
  }
};
</script>