<template>
  <div class="app-container">
    <el-row :gutter="10">
      <el-col :span="24" :xs="24">
        <el-form :model="queryParams" ref="queryForm" size="small" :inline="true" v-show="showSearch">
          <el-form-item label="时间范围" prop="orderNameOrNo">
            <el-date-picker v-model="queryParams.start" type="date" value-format="yyyy-MM-dd"
              placeholder="选择开始日期时间"></el-date-picker>
            至
            <el-date-picker v-model="queryParams.end" type="date" value-format="yyyy-MM-dd"
              placeholder="选择结束日期时间"></el-date-picker>
          </el-form-item>
          <el-form-item label="订单名称/订单号" prop="orderNameOrNo">
            <el-input v-model="queryParams.orderNameOrNo" placeholder="订单名称/订单号" clearable style="width: 240px"
              @keyup.enter.native="handleQuery" />
          </el-form-item>
 
          <el-form-item label="所属公司" prop="companyId">
          <el-select size="small" v-model="queryParams.companyId" placeholder="所属公司" @change="companyQueryChange" clearable
            style="width: 100%">
            <el-option v-for="comp in allCompany" :key="`${comp.companyName}`" :label="comp.companyName"
              :value="comp.id" />
          </el-select>
        </el-form-item>

          <el-form-item label="所属部门" v-hasPermi="['604']" prop="departmentId">
            <el-select size="small" v-model="queryParams.departmentId" placeholder="所属部门" clearable>
              <el-option v-for="cus in queryCompanyDepartments" :key="cus.id" :label="cus.departmentName" :value="cus.id" />
            </el-select>
          </el-form-item>

          <el-form-item label="订单状态" prop="orderStatus">
            <el-select size="small" v-model="queryParams.orderStatus" placeholder="订单状态" clearable>
              <el-option label="未完成" value="0" />
              <el-option label="已完成" value="1" />
            </el-select>
          </el-form-item>

          <el-form-item label="客户名称" prop="customerId">
            <el-select size="small" filterable v-model="queryParams.customerId" placeholder="客户名称" clearable>
              <el-option v-for="cus in allCustomers" :key="cus.id" :label="cus.customerName" :value="cus.id" />
            </el-select>
          </el-form-item>



          <el-form-item>
            <el-button type="primary" icon="el-icon-search" size="small" @click="handleQuery">搜索</el-button>
          </el-form-item>
        </el-form>

        <el-row :gutter="10" class="mb8">
          <el-col :span="1.5">
            <el-button type="primary" plain icon="el-icon-plus" size="small" @click="handleAdd"
              v-hasPermi="['701']">新增</el-button>
          </el-col>

          <el-col :span="1.5">
            <el-button type="danger" plain icon="el-icon-delete" size="small" :disabled="multiple"
              @click="handleDeleteMany" v-hasPermi="['703']">删除</el-button>
          </el-col>
          <right-toolbar :showSearch.sync="showSearch" @queryTable="getList"></right-toolbar>
        </el-row>

        <el-table v-loading="loading" size="mini" stripe highlight-current-row border :data="orderList"
          @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="50" align="center" prop="id" label="Id" />
          <el-table-column label="Id" align="center" key="Id" prop="id" width="250" v-if="false" />
          <el-table-column label="订单号" align="center" key="orderNo" prop="orderNo" />
          <el-table-column label="客户名称" align="center" key="customerName" prop="customerName"
            :show-overflow-tooltip="true" />
          <el-table-column label="订单名称" align="center" key="orderName" prop="orderName" />
          <el-table-column label="所属公司" align="center" key="companyName" prop="companyName" />
          <el-table-column label="所属部门" align="center" key="departmentName" prop="departmentName" />
          <el-table-column label="客户来源(合作商)" align="center" key="partnerName" prop="partnerName" />
          <!-- <el-table-column label="特别提醒" align="center" prop="reminder" /> -->
          <el-table-column label="创建时间" align="center" prop="createTime" width="160"> </el-table-column>
          <el-table-column label="创建人员" align="center" prop="createUserName" />
          <el-table-column label="备注" align="center" key="remarks" prop="remarks" />
          <el-table-column label="状态" align="center" key="orderStatus" prop="orderStatus"
            :formatter="orderStatusFormatter">

          </el-table-column>
          <el-table-column label="lastmodify" align="center" key="lastModifyTag" prop="lastModifyTag" v-if="false" />
          <el-table-column label="操作" align="center" width="160" class-name="small-padding fixed-width">
            <!-- <template slot-scope="scope" v-if="scope.row.userId !== 1"> -->
            <template slot-scope="scope">
              <el-button size="mini" type="text" icon="el-icon-circle-check" @click="handleFinishedOrder(scope.row)"
                v-hasPermi="['706']">完工</el-button>

              <!-- <el-button size="mini" type="text" icon="el-icon-edit" @click="handleUpdate(scope.row)"
                v-hasPermi="['702']">修改</el-button> -->
              <el-button size="mini" type="text" icon="el-icon-edit" @click="showDetail(scope.row)"
                v-hasPermi="['704']">详细</el-button>
              <el-button size="mini" type="text" icon="el-icon-delete" @click="handleDelete(scope.row)"
                v-hasPermi="['703']">删除</el-button>

              <el-button size="mini" type="text" icon="el-icon-s-platform" @click="showApprove(scope.row)"
                v-hasPermi="['705']">审批</el-button>

            </template>
          </el-table-column>
        </el-table>

        <pagination v-show="total > 0" :total="total" :page.sync="queryParams.pageNum" :limit.sync="queryParams.pageSize"
          @pagination="getList" />
      </el-col>
    </el-row>

    <!-- 添加配置对话框 -->
    <el-dialog title="添加" :close-on-click-modal="false" :visible.sync="open" width="700px" append-to-body>
      <el-form ref="form" :model="form" :rules="rules" label-width="160px">

        <el-form-item label="订单名称" prop="orderName">
          <el-input size="large" v-model="form.orderName" placeholder="订单名称" />
        </el-form-item>

        <el-form-item label="所属公司" prop="companyId">
          <el-select size="large" v-model="form.companyId" placeholder="所属公司" @change="companyChange" clearable
            style="width: 100%">
            <el-option v-for="comp in allCompany" :key="`${comp.id}-${comp.companyName}`" :label="comp.companyName"
              :value="comp.id" />
          </el-select>
        </el-form-item>


        <el-form-item label="所属部门" prop="departmentId">
          <el-select size="large" v-model="form.departmentId" placeholder="所属部门" clearable style="width: 100%">
            <el-option v-for="cus in companyDepartments" :key="cus.id" :label="cus.departmentName" :value="cus.id" />
          </el-select>
        </el-form-item>

        <el-form-item label="订单号" prop="orderNo">
          <el-input size="large" v-model="form.orderNo" placeholder="默认系统按照年月日生成(如:20240101010101)" />
        </el-form-item>

        <el-form-item label="客户名称" prop="customerName">
          <!-- <el-select size="large" v-model="form.customerId" placeholder="订单客户" clearable style="width: 100%">
              <el-option v-for="cus in allCustomers" :key="cus.id" :label="cus.customerName" :value="cus.id" />
            </el-select> -->
          <el-autocomplete class="inline-input" value-key="customerName" v-model="form.customerName"
            :fetch-suggestions="querySearch" placeholder="请输入内容" :trigger-on-focus="false" @select="customerChange">
          </el-autocomplete>
        </el-form-item>

        <el-form-item label="合作商" prop="orderSrc">
          <el-select clearable filterable style="width: 100%" v-model="form.orderSrc" placeholder="请选择">
            <el-option v-for="item in allpartners" :key="item.id" :label="item.name" :value="item.id">
            </el-option>
          </el-select>
        </el-form-item>

        <!-- <el-form-item  label="特别提醒" prop="reminder"  >
            <el-input   size="large" v-model="form.reminder" placeholder="特别提醒"  />
          </el-form-item> -->

        <!-- <el-form-item  label="业绩单价" prop="price">
            <el-input   size="large" v-model="form.price" placeholder="业绩单价" maxlength="25" />
          </el-form-item> -->
        <el-form-item label="总业绩" prop="totalAmount">
          <el-input-number style="width:100%" size="large" v-model="form.totalAmount" placeholder="总业绩" maxlength="25" />
        </el-form-item>

        <el-form-item label="发放提成" prop="payAmount">
          <el-input-number style="width:100%" size="large" v-model="form.payAmount" placeholder="发放提成" maxlength="25" />
        </el-form-item>

        <!-- <el-form-item  label="派单" prop="orderUserIds" >
            <el-select multiple  filterable clearable   style="width: 100%" v-model="form.orderUserIds"  placeholder="请选择">
               <el-option-group    v-for="group in deptUsersOptions"  :key="group.deptName"  :label="group.deptName">
                 <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
                </el-option-group>
            </el-select>
          </el-form-item> -->

        <el-form-item v-for="(orderUserItem, index) in form.orderPostUsers" :label="'派单用户' + (index + 1)"
          :key="orderUserItem.userId">
          <el-col :span="7">
            <el-select filterable clearable style="width: 100%" v-model="orderUserItem.userId" placeholder="请选择"
              @change="userChanged">
              <el-option-group v-for="group in deptUsersOptions" :key="group.deptName" :label="group.deptName">
                <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
              </el-option-group>
            </el-select>
          </el-col>
          <el-col :span="3" style="margin-left:5px;margin-right:8px">
            <el-tag size="medium ">个人业绩</el-tag>
          </el-col>
          <el-col :span="5">
            <el-input type="number" v-model="orderUserItem.charges"
              @change="() => inputValueChange(orderUserItem)"></el-input>
          </el-col>
          <el-col :span="7" style="display:flex;align-items: center; ">
            <el-tag size="medium ">提成</el-tag>
            <el-input type="number" :min="0" v-model="orderUserItem.actualCharges"
              @change="() => actualChargesChange(orderUserItem)"></el-input>
            <el-input type="number" :min="0" style="display:none" v-model="orderUserItem.performancePercent"></el-input>
          </el-col>
          <el-col :span="2">
            <el-button type="danger" size="small" plain @click.prevent="removeOrderUser(orderUserItem)">删除</el-button>
          </el-col>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" plain @click="addorderPostUsers">新增派单用户</el-button>
        </el-form-item>

        <el-form-item label="备注信息" prop="remarks">
          <el-input size="large" v-model="form.remarks" placeholder="备注" maxlength="25" />
        </el-form-item>

        <el-form-item v-if="false" label="etag" prop="lastModifyTag">
          <el-input size="large" v-model="form.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitForm">确 定</el-button>
        <el-button @click="cancel">取 消</el-button>
      </div>
    </el-dialog>

    <!-- 修改配置对话框 -->
    <!-- <el-dialog :close-on-click-modal="false" title="修改" :visible.sync="modifyOpen" width="700px" append-to-body>
      <el-form ref="modifyForm" :model="modifyForm" :rules="modifyrules" label-width="160px">
        <el-form-item label="订单名称" prop="orderName" required>
          <el-input size="large" v-model="modifyForm.orderName" placeholder="订单名称" />
        </el-form-item>
        <el-form-item label="客户名称" prop="customerId">
          <el-select size="large" v-model="modifyForm.customerId" placeholder="订单客户" clearable style="width: 100%">
            <el-option v-for="cus in allCustomers" :key="cus.id" :label="cus.customerName" :value="cus.id" />
          </el-select>
        </el-form-item>

        <el-form-item label="所属部门" prop="departmentId">
          <el-select size="large" v-model="modifyForm.departmentId" placeholder="所属部门" clearable style="width: 100%">
            <el-option v-for="cus in companyDepartments" :key="cus.id" :label="cus.departmentName" :value="cus.id" />
          </el-select>
        </el-form-item>

        <el-form-item label="订单号" prop="orderNo">
          <el-input size="large" v-model="modifyForm.orderNo" placeholder="默认系统按照年月日生成(如:20240101)" />
        </el-form-item>

        <el-form-item label="客户来源" prop="orderSrc">
          <el-input size="large" v-model="modifyForm.orderSrc" placeholder="客户来源" />
        </el-form-item>


        <el-form-item label="备注信息" prop="remarks">
          <el-input size="large" v-model="modifyForm.remarks" placeholder="备注" maxlength="25" />
        </el-form-item>

        <el-form-item v-if="false" label="etag" prop="lastModifyTag">
          <el-input size="large" v-model="modifyForm.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="saveModify">确 定</el-button>
        <el-button @click="modifyOpen = false">取 消</el-button>
      </div>
    </el-dialog> -->

    <!-- 订单详细 -->
    <el-drawer title="订单详细" :wrapperClosable="false" :visible.sync="detailVisiable" size="45%">
      <el-row>

        <el-form ref="modifyForm" :model="modifyForm" :rules="modifyrules" label-width="160px">
          <el-form-item label="订单名称" prop="orderName" required>
            <el-input size="large" v-model="modifyForm.orderName" placeholder="订单名称" />
          </el-form-item>
          <el-form-item label="客户名称" prop="customerId">
            <el-select size="large" v-model="modifyForm.customerId" placeholder="订单客户" clearable style="width: 100%">
              <el-option v-for="cus in allCustomers" :key="cus.id" :label="cus.customerName" :value="cus.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="所属公司" prop="companyId">
            <el-select size="large" v-model="modifyForm.companyId" placeholder="所属公司" @change="companyChange" clearable
              style="width: 100%">
              <el-option v-for="comp in allCompany" :key="`${comp.id}-${comp.companyName}`" :label="comp.companyName"
                :value="comp.id" />
            </el-select>
          </el-form-item>

          <el-form-item label="所属部门" prop="departmentId">
            <el-select size="large" v-model="modifyForm.departmentId" placeholder="所属部门" clearable style="width: 100%">
              <el-option v-for="cus in companyDepartments" :key="cus.id" :label="cus.departmentName" :value="cus.id" />
            </el-select>
          </el-form-item>

          <el-form-item label="订单号" prop="orderNo">
            <el-input size="large" v-model="modifyForm.orderNo" placeholder="默认系统按照年月日生成(如:20240101)" />
          </el-form-item>

          <el-form-item label="客户来源" prop="orderSrc">
            <el-select clearable filterable style="width: 100%" v-model="modifyForm.orderSrc" placeholder="请选择">
              <el-option v-for="item in allpartners" :key="item.id" :label="item.name" :value="item.id">
              </el-option>
            </el-select>
          </el-form-item>


          <el-form-item label="备注信息" prop="remarks">
            <el-input size="large" v-model="modifyForm.remarks" placeholder="备注" maxlength="25" />
          </el-form-item>

          <el-form-item v-if="false" label="etag" prop="lastModifyTag">
            <el-input size="large" v-model="modifyForm.lastModifyTag" placeholder="lastModifyTag" maxlength="25" />
          </el-form-item>

        </el-form>

        <el-form :model="orderDetailInfo" label-width="120px" label-position="right" class="demo-form-inline"
          ref="orderDetailInfo">



          <el-form-item label="总业绩" prop="totalAmount">
            <el-input-number style="width:100%" v-model="orderDetailInfo.totalAmount"></el-input-number>
          </el-form-item>
          <el-form-item label="发放提成" prop="payAmount">
            <el-input v-model="orderDetailInfo.payAmount"></el-input>
          </el-form-item>
          <!-- <el-form-item label="派单" prop="orderUserIds">
            <el-select multiple filterable clearable style="width: 100%" v-model="orderDetailInfo.orderUserIds"
              placeholder="请选择">
              <el-option-group v-for="group in deptUsersOptions" :key="group.deptName" :label="group.deptName">
                <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
              </el-option-group>
            </el-select>
          </el-form-item> -->


          <el-form-item v-for="(orderUserItem, index) in orderDetailInfo.orderPostUsers" :label="'派单用户' + (index + 1)"
            :key="orderUserItem.userId">
            <el-col :span="6">
              <el-select filterable clearable style="width: 100%" v-model="orderUserItem.userId" placeholder="请选择"
                @change="modifyDetailUserChanged">
                <el-option-group v-for="group in deptUsersOptions" :key="group.deptName" :label="group.deptName">
                  <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                  </el-option>
                </el-option-group>
              </el-select>
            </el-col>
            <el-col :span="3" style="margin-left:5px;margin-right:8px">
              <el-tag size="medium ">个人业绩</el-tag>
            </el-col>
            <el-col :span="5">
              <el-input type="number" v-model="orderUserItem.charges"
                @change="() => modifyChargeValueChange(orderUserItem)"></el-input>
            </el-col>

            <el-col :span="6" style="display:flex;align-items: center; ">
              <el-tag size="medium ">提成</el-tag>
              <el-input type="number" :min="0" v-model="orderUserItem.actualCharges"
                @change="() => modifyactualChargesChange(orderUserItem)"></el-input>
              <el-input type="number" :min="0" style="display:none" v-model="orderUserItem.performancePercent"></el-input>
            </el-col>

            <el-col :span="2">
              <el-button type="danger" size="small" plain
                @click.prevent="removeDetailOrderUser(orderUserItem)">删除</el-button>
            </el-col>
          </el-form-item>

          <el-form-item>
            <el-button type="primary" plain @click="addDetailOrderPostUsers">新增派单用户</el-button>
          </el-form-item>

        </el-form>
      </el-row>
      <el-row style="text-align:right">
        <el-button type="primary" size="small" @click="saveDetailInfo">保存</el-button>
        <el-button size="small" @click="detailVisiable = false">取消</el-button>
      </el-row>


    </el-drawer>


    <!-- 订单审批列表 -->
    <el-drawer title="订单审批" :wrapperClosable="false" :visible.sync="ordersapproveClosable" size="60%">
      <el-row>
        <el-form :model="orderDetailInfo" label-width="120px" label-position="right" class="demo-form-inline"
          ref="orderDetailInfo">
          <el-form-item label="订单名称" prop="orderName">
            <el-input v-model="orderDetailInfo.orderName" :disabled="true"></el-input>
          </el-form-item>
          <el-form-item label="总业绩" prop="totalAmount">
            <el-input-number style="width:100%" v-model="orderDetailInfo.totalAmount" :disabled="true"></el-input-number>
          </el-form-item>
          <el-form-item label="发放提成" prop="payAmount">
            <el-input v-model="orderDetailInfo.payAmount" :disabled="true"></el-input>
          </el-form-item>
          <el-form-item label="派单" prop="orderUserIds">
            <el-select :disabled="true" multiple filterable clearable style="width: 100%"
              v-model="orderDetailInfo.orderUserIds" placeholder="请选择">
              <el-option-group v-for="group in deptUsersOptions" :key="group.deptName" :label="group.deptName">
                <el-option v-for="item in group.users" :key="item.userId" :label="item.userName" :value="item.userId">
                </el-option>
              </el-option-group>
            </el-select>
          </el-form-item>
        </el-form>
        <el-table size="small" stripe highlight-current-row border :data="userOrdersApproves">
          <el-table-column label="填报人" align="center" prop="reportUserName" width="100" fixed> </el-table-column>
          <el-table-column label="订单名称" align="center" key="orderName" prop="orderName" />
          <el-table-column label="完成部分" align="center" key="completeWork" prop="completeWork" />
          <el-table-column label="订单业绩" align="center" key="totalAmount" prop="totalAmount" />
          <el-table-column label="个人业绩" align="center" key="charges" prop="charges" />
          <el-table-column label="个人提成" align="center" key="actualCharges" prop="actualCharges" />
          <el-table-column label="游戏战绩" align="center" key="gameScore" prop="gameScore"    />
          <el-table-column label="开始时间" align="center" key="startTime" prop="startTime" width="136" />
          <el-table-column label="结束时间" align="center" key="endTime" prop="endTime" width="136" />
          <el-table-column label="提交时间" align="center" key="submitTime" prop="submitTime" width="136" />
          <el-table-column label="提交备注" align="center" key="reportRemarks" prop="reportRemarks" />
          <el-table-column label="处理人" align="center" key="approveUserName" prop="approveUserName" width="100" />
          <el-table-column label="处理状态" align="center" key="approveStatus" prop="approveStatus" width="100">
            <!--  :formatter="approveStatusFormatter"    -->
            <template slot-scope="scope">
              <span v-if="scope.row.approveStatus == 0">
                <el-tag type="warning" effect="light"> <i class="el-icon-alarm-clock"></i> 待审批 </el-tag>
              </span>
              <span v-else>
                {{ approveStatusFormatter(scope.row) }}
              </span>
            </template>
          </el-table-column>
          <el-table-column label="是否完成" align="center" key="finished" prop="finished">
            <template slot-scope="scope">
              {{ scope.row.finished ? "已处理" : "未处理" }}
            </template>
          </el-table-column>
          <el-table-column label="处理时间" align="center" key="finishedTime" prop="finishedTime" width="140" />
          <el-table-column label="系统备注" align="center" key="sysRemarks" prop="sysRemarks" width="140" />
          <el-table-column label="操作" align="center" width="120" class-name="small-padding fixed-width" fixed="right">
            <template slot-scope="scope">
              <el-button size="mini" type="text" icon="el-icon-edit" @click="handleApprove(scope.row)">审批</el-button>
            </template>
          </el-table-column>
        </el-table>


      </el-row>
      <el-row style="text-align:right">
        <el-button size="small" @click="ordersapproveClosable = false">取消</el-button>
      </el-row>


    </el-drawer>

    <!-- 管理员对话框 -->
    <el-dialog title="审批" :visible.sync="approveOpen" :close-on-click-modal="false" width="700px" append-to-body>
      <el-form ref="formApprove" :model="formApprove" :rules="rules" label-width="160px">

        <el-form-item label="客户名称" prop="customerName">
          <el-input size="small" v-model="formApprove.customerName" placeholder="客户名称" :disabled="true" />
        </el-form-item>
        <el-form-item label="订单名称" prop="orderName">
          <el-input size="small" v-model="formApprove.orderName" placeholder="订单名称" :disabled="true" />
        </el-form-item>
        <!-- <el-form-item label="订单总业绩" prop="orderTotalAmount">
          <el-input size="small" v-model="formApprove.orderTotalAmount" placeholder="订单总业绩" :disabled="true" />
        </el-form-item> -->

        <el-form-item  label="游戏战绩" prop="gameScore"  >
            <el-input v-model="formApprove.gameScore" placeholder="游戏战绩"  :disabled="true"  />
          </el-form-item>

        <el-form-item label="填报人" prop="reportUserName">
          <el-input size="small" v-model="formApprove.reportUserName" placeholder="填报人" :disabled="true" />
        </el-form-item>
        <el-form-item label="完成部分" prop="completeWork">
          <el-input size="small" v-model="formApprove.completeWork" placeholder="完成部分" :disabled="true" />
        </el-form-item>
        <el-form-item label="个人业绩" prop="charges">
          <el-input size="small" v-model="formApprove.charges" placeholder="个人业绩" :disabled="true" />
        </el-form-item>
        <el-form-item label="个人提成" prop="actualCharges">
          <el-input size="small" v-model="formApprove.actualCharges" placeholder="个人提成" :disabled="true" />
        </el-form-item>
        <el-form-item label="附件清单" prop="attachments">
          <ul class="infinite-list" style="overflow:auto">
            <li style="cursor:pointer" :key="item.id" v-for="item in form.attachments" @click="previewAttachment(item)">{{
              item.fileName }}</li>
          </ul>
        </el-form-item>
        <el-form-item label="审批说明" prop="suggestion">
          <el-input size="large" v-model="formApprove.suggestion" placeholder="说明" />
        </el-form-item>
        <el-form-item label="是否通过:" prop="approveStatus">
          <el-select clearable style="width: 100%" v-model="formApprove.approveStatus" placeholder="请选择">
            <el-option key="1" label="通过" value="1"></el-option>
            <el-option key="2" label="拒绝" value="2"></el-option>
          </el-select>
        </el-form-item>

      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="submitApprove">完 成</el-button>
        <el-button type="warning" plain @click="cancelApprove" v-hasPermi="['902']">撤 销</el-button>
        <el-button @click="approveOpen = false">取 消</el-button>
      </div>
    </el-dialog>

  </div>
</template>
  
<script>
import { orderList, getById, update, create, delOrders, getOrderDetail, updateDetail, closeOrder } from "@/api/orders/order";
import { customerAll } from "@/api/customers/customer";
import { allPartners } from "@/api/partner/partner";
import { getUserDetail,companyUsers } from "@/api/system/user";
import { getToken } from "@/utils/auth";
import { buildFileUrl } from "@/utils/file";
import { deptUsers, allDepts, companyDepts } from "@/api/system/dept";

import { getall as allCompanys,companyDepartmentList } from "@/api/system/company";
import { orderApproveListByOrderId, saveApprove, orderApproveItem, cancelApproveItem } from "@/api/orders/orderApprove";
import { number } from 'echarts';
export default {
  name: "Order",
  data() {
    return {
      showPeople: false,
      approveOpen: false,
      ordersapproveClosable: false,
      modifyForm: {},
      modifyOpen: false,

      orderDetailInfo: {
        id: undefined,
        orderId: undefined,
        orderPostUsers: [],
        // orderUserIds:[],
        orderUsers: [],
        payAmount: undefined,
        totalAmount: undefined,


      },
      detailVisiable: false,
      //部门用户列表
      deptUsersOptions: [],

      //所有客户
      allCustomers: [],

      allCompany: [],
      //所有部门
      companyDepartments: [],

      queryCompanyDepartments:[],
      allpartners: [],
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
      orderList: null,
      // 是否显示弹出层
      open: false,

      // 表单参数
      form: {
        id: undefined,
        customerName: "",
        orderName: undefined,
        // reminder: undefined,
        createTime: undefined,
        deleted: undefined,
        remarks: undefined,
        lastModifyTag: undefined,
        orderSrc: undefined,
        orderNo: undefined,
        orderPostUsers: [
          {
            userId: undefined,
            charges: 0,
            performancePercent: 0,
            actualCharges: 0,
          }
        ],
        totalAmount: 0,
        payAmount: 0,
        departmentId: undefined

      },
      // 查询参数
      queryParams: {
        pageNum: 1,
        pageSize: 10,
        orderNameOrNo: undefined,
        customerId: undefined,
        start: undefined,
        end: undefined,
        departmentId:undefined,
        companyId:undefined
      },

      // 表单校验
      rules: {
        companyId: [
          { required: true, message: "公司不能为空", trigger: "blur" }
        ],
        orderName: [
          { required: true, message: "订单名称不能为空", trigger: "blur" }
        ],
        departmentId: [
          { required: true, message: "订单所属部门是必填项", trigger: "blur" }
        ],
        customerName: [
          { required: true, message: "客户名称是必填项", trigger: "blur" }
        ],
        // orderSrc: [
        //   { required: true, message: "客户来源是必填项", trigger: "blur" }
        // ],
        totalAmount: [
          { required: true, message: "总业绩是必填项", trigger: ["blur", "change"] }
        ],
        payAmount: [
          { required: true, message: "发放提成是必填项", trigger: "blur" }
        ],
        orderUserIds: [
          { required: true, message: "派单人员是必填项", trigger: "blur" }
        ],
        approveStatus: [
          { required: true, message: "请选择审批结果", trigger: "blur" }
        ],

        email: [
          {
            type: "email",
            message: "请输入正确的邮箱地址",
            trigger: ["blur", "change"]
          }
        ],
        phoneNo: [
          {
            pattern: /^1[3|4|5|6|7|8|9][0-9]\d{8}$/,
            message: "请输入正确的手机号码",
            trigger: "blur"
          }
        ]
      },
      modifyrules: {
        orderName: [
          { required: true, message: "订单名称不能为空", trigger: "blur" }
        ],
        departmentId: [
          { required: true, message: "订单所属部门是必填项", trigger: "blur" }
        ],
      },
      userOrdersApproves: null,
      formApprove: {},
    };
  },
  watch: {

  },
  created() {
    const now = new Date(); // 获取当前时间
    const sevenDaysAgo = new Date(now); // 创建一个新的 Date 对象，避免影响原始对象
    sevenDaysAgo.setDate(now.getDate() - 7); // 设置为前7天
    this.queryParams.start = this.formatDate(sevenDaysAgo)
    this.queryParams.end = this.formatDate(now)
    this.getCustomerList();
    this.getList();
    this.getDeptUsers();
    //  this.getAllDepts();
    this.getAllPartnets();
    this.getAllCompanys();
  },
  methods: {
    // 附件预览（原模板绑定了 previewAttachment 但方法缺失，点击会报 not a function）
    previewAttachment(item) {
      if (!item || !item.filePath) return;
      window.open(buildFileUrl(item.filePath), "_blank");
    },

    companyQueryChange(value){
      if (value != undefined && value != "") {
        this.queryCompanyDepartments = [];
        this.queryParams.departmentId = '';
        companyDepts(value).then(rst => {
          if (rst.code == 200 && rst.data != null) {
            this.queryCompanyDepartments = rst.data;
          }
        });
      }
      else {
        this.queryCompanyDepartments = [];
        this.queryParams.departmentId = undefined;
      }
    },
    companyChange(value) {
      if (value != undefined && value != "") {
        this.companyDepartments = [];
        this.form.departmentId = '';
        companyDepts(value).then(rst => {
          if (rst.code == 200 && rst.data != null) {
            this.companyDepartments = rst.data;
          }
        });
        companyUsers(value).then(rst => {
          if (rst.code == 200 && rst.data != null) {
            
          }
        });

      }
      else {
        this.companyDepartments = [];
        this.form.departmentId = undefined;
      }
    },

    getAllCompanys() {
      allCompanys().then(rst => {
        if (rst.code == 200) {
          this.allCompany = rst.data;
        }
      })
    },
    modifyDetailUserChanged(newval) {
      if (newval == null || newval == "" || newval == undefined) {
        return;
      }
      //newval 就是当前选择userid
      var item = this.orderDetailInfo.orderPostUsers.find(u => u.userId == newval);
      item.actualCharges = 0;
      item.charges = 0;
      getUserDetail(newval).then(rst => {
        if (rst.data != null && rst.data.performancePercent != null) {
          if (item) {
            item.performancePercent = rst.data.performancePercent;
          }
        }
        else {
          item.performancePercent = 1.0;
        }
      })

      this.orderDetailInfo.totalAmount = this.orderDetailInfo.orderPostUsers.reduce((sum, item) => sum + Number(item.charges), 0);
      this.orderDetailInfo.payAmount = this.orderDetailInfo.orderPostUsers.reduce((sum, item) => sum + Number(item.actualCharges), 0);

    },

    modifyactualChargesChange(orderUserItem) {
      console.log("modifyactualChargesChange")
      this.orderDetailInfo.payAmount = this.orderDetailInfo.orderPostUsers.reduce((sum, item) => sum + Number(item.actualCharges), 0);

    },

    modifyChargeValueChange(orderUserItem) {
      console.log("modifyChargeValueChange:", orderUserItem)
      console.log("this.orderDetailInfo.orderPostUsers:", this.orderDetailInfo.orderPostUsers)
      orderUserItem.actualCharges = 0;
      orderUserItem.actualCharges = Number(orderUserItem.charges) * Number(orderUserItem.performancePercent);
      this.orderDetailInfo.totalAmount = this.orderDetailInfo.orderPostUsers.reduce((sum, item) => sum + Number(item.charges), 0);
      this.orderDetailInfo.payAmount = this.orderDetailInfo.orderPostUsers.reduce((sum, item) => sum + Number(item.actualCharges), 0);
    },

    customerChange(customer) {

      if (customer.partnerId != null && customer.partnerId != undefined && customer.partnerId != "") {
        this.form.orderSrc = customer.partnerId;

      }
    },
    actualChargesChange(orderUserItem) {
      this.form.payAmount = this.form.orderPostUsers.reduce((sum, item) => sum + Number(item.actualCharges), 0);
    },
    inputValueChange(orderUserItem) {
      //这里传入的orderUserItem是那个orderPostUsers里面的对象
      orderUserItem.actualCharges = orderUserItem.charges * orderUserItem.performancePercent;
      this.form.totalAmount = this.form.orderPostUsers.reduce((sum, item) => sum + Number(item.charges), 0);
      this.form.payAmount = this.form.orderPostUsers.reduce((sum, item) => sum + Number(item.charges) * Number(item.performancePercent), 0);
    },
    userChanged(newval, oldval) {
      if (newval == null || newval == "" || newval == undefined) {
        return;
      }
      //newval 就是当前选择userid
      var item = this.form.orderPostUsers.find(u => u.userId == newval);
      item.actualCharges = 0;
      item.charges = 0;
      getUserDetail(newval).then(rst => {
        if (rst.data != null && rst.data.performancePercent != null) {
          if (item) {
            item.performancePercent = rst.data.performancePercent;
          }
        }
        else {
          item.performancePercent = 1.0;
        }
      })

      this.form.totalAmount = this.form.orderPostUsers.reduce((sum, item) => sum + Number(item.charges), 0);
      this.form.payAmount = this.form.orderPostUsers.reduce((sum, item) => sum + Number(item.charges) * Number(item.performancePercent), 0);
    },
    getAllPartnets() {
      allPartners().then(rst => {
        this.allpartners = rst.data;
      })
    },
    addorderPostUsers() {
      this.form.orderPostUsers.push(
        {
          userId: undefined,
          charges: 0,
          performancePercent: 0,
          actualCharges: 0,
        }
      )
    },
    removeOrderUser(userOrderItem) {
      var index = this.form.orderPostUsers.indexOf(userOrderItem)
      if (index !== -1) {
        this.form.orderPostUsers.splice(index, 1)
      }
    },
    removeDetailOrderUser(userOrderItem) {
      var index = this.orderDetailInfo.orderPostUsers.indexOf(userOrderItem)
      if (index !== -1) {
        this.orderDetailInfo.orderPostUsers.splice(index, 1)
      }
      this.orderDetailInfo.totalAmount = this.orderDetailInfo.totalAmount - userOrderItem.charges
      this.orderDetailInfo.payAmount = this.orderDetailInfo.payAmount - userOrderItem.actualCharges
    },

    addDetailOrderPostUsers() {
      this.orderDetailInfo.orderPostUsers.push(
        {
          userId: undefined,
          charges: 0,
          performancePercent: 0,
          actualCharges: 0,
        }
      )
    },
    formatDate(date) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0'); // 注意月份是从0开始的
      const day = String(date.getDate()).padStart(2, '0');
      return `${year}-${month}-${day}`;
    },

    orderStatusFormatter(row, column, cellValue) {

      if (row.orderStatus == 0) {
        return "未完成"
      }
      else if (row.orderStatus == 1) {
        return "已完成"
      }
      else {
        return "-"
      }
    },
    querySearch(queryString, cb) {
      var restaurants = this.allCustomers;
      var results = queryString ? restaurants.filter(this.createFilter(queryString)) : restaurants;
      // 调用 callback 返回建议列表的数据
      cb(results);
    },
    createFilter(queryString) {
      return (restaurant) => {
        var data = (restaurant.customerName.toLowerCase().indexOf(queryString.toLowerCase()) === 0);
        return data;
      };
    },

    getAllDepts() {
      allDepts().then(rst => {
        this.companyDepartments = rst.data;
      })
    },

    /** 查询列表 */
    getList() {
      this.loading = true;
      orderList(this.queryParams).then(response => {
        this.orderList = response.data.data;
        this.total = response.data.dataTotal;
        this.loading = false;
      }
      ).catch((error) => {
        this.loading = false;
        this.$modal.msgError("获取数据失败");
      });
    },

    getCustomerList() {
      customerAll().then(rst => {
        if (rst.code == 200) {
          this.allCustomers = rst.data;
        }
      }).catch(e => {
        console.log("获取所有客户失败")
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
        id: undefined,
        customerName: "",
        orderName: undefined,
        reminder: undefined,
        createTime: undefined,
        deleted: undefined,
        remarks: undefined,
        lastModifyTag: undefined,
        orderSrc: undefined,
        orderNo: undefined,
        departmentId: undefined,
        orderPostUsers: [{
          userId: undefined,
          charges: 0,
          performancePercent: 0,
          actualCharges: 0,
        }]
      };
      this.resetForm("form");
    },
    resetModify() {
      this.modifyForm = {
        id: undefined,
        customerId: "",
        orderName: undefined,
        reminder: undefined,
        remarks: undefined,
        lastModifyTag: undefined,
      };
      this.resetForm("modifyForm");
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
      this.$refs.tree.setCurrentKey(null);
      this.handleQuery();
    },
    // 多选框选中数据
    handleSelectionChange(selection) {
      this.ids = selection.map(item => item.id);
      this.single = selection.length != 1;
      this.multiple = !selection.length;
    },
    // 更多操作触发
    handleCommand(command, row) {
      switch (command) {
        case "handleResetPwd":
          this.handleResetPwd(row);
          break;
        case "showDetail":
          this.showDetail(row);
          break;
        default:
          break;
      }
    },
    /** 新增按钮操作 */
    handleAdd() {
      this.reset();
      this.open = true;
    },
    /** 修改按钮操作 */
    handleUpdate(row) {
      this.resetModify();
      getById(row.id).then(response => {
        this.modifyForm = response.data;
        this.modifyOpen = true;
      });
    },
    /** 修改按钮操作 */
    handleFinishedOrder(row) {
      this.$modal.confirm('确定要完成该订单吗？').then(function () {
        return closeOrder(row);
      }).then((rst) => {
        if (rst.code == 200) {
          this.$modal.msgSuccess("订单关闭成功");
          this.getList();
        } else {
          this.$modal.msgSuccess("订单关闭失败");
        }

      }).catch(() => { });
    },

    /** 提交按钮 */
    submitForm: function () {
      this.$refs["form"].validate(valid => {
        if (valid) {
          if (this.form.id != undefined) {
            // let webClientUpdate={
            //   id:this.form.id,
            //   customerId:this.form.customerId,
            //   remarks:this.form.remarks,
            //   seq:this.form.seq,
            //   snLength:this.form.snLength,
            //   readLevel:this.form.readLevel,
            //   lastModifyTag:this.form.lastModifyTag,
            // }
            // update(webClientUpdate).then(response => {
            //   this.$modal.msgSuccess("修改成功");
            //   this.open = false;
            //   this.getList();
            // }).catch(e=>{
            // });
          } else {

            const loadingInstance = this.$loading({
              lock: true,
              text: 'Loading',
              spinner: 'el-icon-loading',
              background: 'rgba(0, 0, 0, 0.7)'
            });
            create(this.form).then(rsp => {
              if (rsp.code == 200) {
                this.$modal.msgSuccess("添加成功");
                this.open = false;
                loadingInstance.close()
                this.getList();
              }
            }).catch(e => {
              this.$modal.msgError("添加失败");
            })
          }
        }
      });
    },
    /** 删除按钮操作 */
    handleDelete(row) {
      const delIds = [];
      delIds.push(row.id);
      this.$modal.confirm('确定要删除吗？').then(function () {
        return delOrders(delIds);
      }).then((rst) => {
        if (rst.code == 200) {
          this.$modal.msgSuccess("删除成功");
          this.getList();
        } else {
          this.$modal.msgSuccess("删除失败");
        }

      }).catch(() => { });
    },
    /** 删除按钮操作 */
    handleDeleteMany() {
      if (this.ids == null || this.ids.length < 1) {
        this.$modal.msg("请选择要删除的数据!");
        return;
      }
      const delIds = this.ids || [].push(row.id)
      this.$modal.confirm('确定要删除吗？').then(function () {
        return delOrders(delIds);
      }).then((rst) => {
        if (rst.code == 200) {
          this.$modal.msgSuccess("删除成功");
          this.getList();
        }
      }).catch((e) => {
        this.$modal.msgError("删除失败");
      });
    },

    getDeptUsers() {
      deptUsers().then(rsp => {
        if (rsp.code == 200) {
          this.deptUsersOptions = rsp.data;
        }
      });
    },
    orderUserFilter(data) {
      if (data == '') {
        //   this.deptUsersOptions.forEach(group => {
        //     group.users = group.users;
        // });
      } else {
        this.deptUsersOptions.forEach(group => {
          group.users = group.users.filter(user =>
            user.userName.toLowerCase().includes(data.toLowerCase())
          );
        });
      }

      // var a=   this.deptUsersOptions.filter(item=>item.users.filter(u=>u.userName.includes(data)));
      // console.log(a);
    },

    showDetail(row) {
      var that = this;
      this.resetModify();
      getById(row.id).then(response => {
        this.modifyForm = response.data;
        //  this.modifyOpen = true;
        
        getOrderDetail(row.id).then(rst => {
          if (rst.data != null) {
            that.orderDetailInfo = rst.data;
            companyDepts(response.data.companyId).then(rst => {
              if (rst.code == 200 && rst.data != null) { this.companyDepartments = rst.data; }
              that.detailVisiable = true;
            });
          }
        
        }).catch(e => {
          that.$modal.msgError("获取用户详细数据失败");
        })
      });


      // getOrderDetail(row.id).then(rst => {
      //   if (rst.data != null) {
      //     this.orderDetailInfo = rst.data;
      //     this.orderDetailInfo.orderName = row.orderName;
      //   }
      //   this.detailVisiable = true;
      // }).catch(e => {
      //   this.$modal.msgError("获取用户详细数据失败");
      // })
    },
    saveDetailInfo() {
      const loadingInstance = this.$loading({
        lock: true,
        text: 'Loading',
        spinner: 'el-icon-loading',
        background: 'rgba(0, 0, 0, 0.7)'
      });
      let orderAnddetail = {
        detail: this.orderDetailInfo,
        order: this.modifyForm
      }
      updateDetail(orderAnddetail).then(rst => {
        if (rst.code == 200) {
          this.detailVisiable = false;
          this.$modal.msgSuccess("数据修改成功");
          loadingInstance.close();
          this.getList();
        } else {
          this.$modal.msgError("数据修改失败");
          loadingInstance.close();
        }
      }).catch(e => { loadingInstance.close(); })
    },
    saveModify() {
      this.$refs["modifyForm"].validate(valid => {
        if (valid) {
          const loadingInstance = this.$loading({
            lock: true,
            text: 'Loading',
            spinner: 'el-icon-loading',
            background: 'rgba(0, 0, 0, 0.7)'
          });
          update(this.modifyForm).then(rsp => {
            if (rsp.code == 200) {
              this.$modal.msgSuccess("修改成功");
              this.modifyOpen = false;
              loadingInstance.close();
              this.getList();
            }
            else {
              this.$modal.msgError(rst.message);
              loadingInstance.close();
            }
          })
        }
      });

    },
    showApprove(row) {
      getOrderDetail(row.id).then(rst => {
        if (rst.data != null) {
          this.orderDetailInfo = rst.data;
          this.orderDetailInfo.orderName = row.orderName;
          orderApproveListByOrderId(rst.data.orderId).then(rsp => {
            this.userOrdersApproves = rsp.data
          })
        }
        this.ordersapproveClosable = true;
      }).catch(e => {
        this.$modal.msgError("获取用户详细数据失败");
      })
    },
    // 表单重置
    resetApproveForm() {
      this.formApprove = {
        id: undefined,
        orderReportId: "",
        suggestion: undefined,
        approveUserId: undefined,
        approveStatus: undefined,
        finishedTime: undefined,
        finished: undefined,
        approveUserName: undefined,
        reportUserId: undefined,
        reportUserName: undefined,
        completeWork: undefined,
        actualCharges: undefined,
        totalCharges: undefined,
        reportRemarks: undefined,
        attachmentFileIds: undefined,
        orderName: undefined,
        submitTime: undefined,
        attachments: [],
        orderTotalAmount: undefined,
        customerName: undefined,
        orderId: undefined,
      };
    },

    handleApprove(row) {
      this.resetApproveForm();
      orderApproveItem(row.id).then(response => {
        if (response.code == 200) {
          if (response.data != null) {
            this.formApprove = response.data;
            this.formApprove.orderName = row.orderName;
            this.formApprove.userId = row.userId;
            if (this.formApprove.approveStatus == 0) {
              this.formApprove.approveStatus = null;
            }
            else {
              this.formApprove.approveStatus = this.formApprove.approveStatus.toString()
            }
          }
          this.approveOpen = true;
        }
        else {
          this.$modal.msgError("获取报工数据失败");
        }
      });
    },
    submitApprove() {
      this.$refs["formApprove"].validate(valid => {
        if (valid) {
          let data = {
            id: this.formApprove.id,
            suggestion: this.formApprove.suggestion,
            approveStatus: this.formApprove.approveStatus,
            approveUserId: this.formApprove.approveUserId
          }
          saveApprove(data).then(rst => {
            if (rst.code == 200) {
              this.$modal.msgSuccess("提交成功");
              this.approveOpen = false;
              orderApproveListByOrderId(this.formApprove.orderId).then(rsp => {
                this.userOrdersApproves = rsp.data
              })
            }
            else {
              this.$modal.msgError("提交失败");
            }
          }).catch(e => {
          });
        }
      });
    },
    approveStatusFormatter(row, index) {
      console.log("row1111111111", row)
      if (row.approveStatus == 0) {
        return "待审批"
      }
      else if (row.approveStatus == 1) {
        return "已通过"
      }
      else if (row.approveStatus == 2) {
        return "已拒绝"
      }
      else if (row.approveStatus == 3) {
        return "已撤销"
      }
    },

    cancelApprove() {
      if (this.formApprove.id == null || this.formApprove.id == undefined) {
        this.$modal.msgError("请先选择一条数据");
        return;
      }
      cancelApproveItem(this.formApprove.id).then(rst => {
        if (rst.code == 200) {
          this.$modal.msgSuccess("撤销成功");
          this.approveOpen = false;
          orderApproveListByOrderId(this.formApprove.orderId).then(rsp => {
            this.userOrdersApproves = rsp.data
          })
        }
      })
    }
  }
};
</script>




<style lang="scss" scoped>.close-btn {
  font-size: large;
  // position: absolute;
  // top: 0;
  // right: 0;
  cursor: pointer;
}</style>
