<template>
  <div>
    <el-row :gutter="20" class="app-container home">
      <el-col :sm="24" :lg="12" class="card-box">
        <div id="dptPerformance" style="height:80vh ;width:100%"></div>
      </el-col>
      <el-col :sm="24" :lg="12">
        <el-row>
          <el-col :sm="24" :lg="24" class="card-box">
            <div id="empPerformanceTop" style="width:100%;height:80vh"> </div>
          </el-col>
        </el-row>
      </el-col>
    </el-row>
    <!--
    <el-row :gutter="20" class="app-container home">
      <el-col :sm="24" :lg="12">
        <el-row>
          <el-col :sm="24" :lg="24" class="card-box">
            <div id="disk" style="width:100%;height:50vh"> </div>
          </el-col>
        </el-row>
      </el-col>
      <el-col :sm="24" :lg="12">
        <el-row>
          <el-col :sm="24" :lg="24" class="card-box">
            <div id="traffic" style="width:100%;height:50vh"> </div>
          </el-col>
        </el-row>
      </el-col>
    </el-row>
   -->

  </div>
</template>

<script>
import { getEmpPerformance,getDetpPerformance} from "@/api/statistics/deptStatistics";
import * as echarts from 'echarts';



export default {
  name: "Index",
  data() {
    return {

      empChartInstance: null,
      empOptions: {
        title: {
          text: "当月员工绩效前10名",
          left: 'left',
          top: "0%",
          bottom:'120px',
          textStyle: {
            fontSize: 16,
            fontFamily: "Courier New",
            color: '#5580a0'
          }
        },
        legend: {
          top: 'bottom'
        },
        toolbox: {
          show: false,
          feature: {
            mark: { show: true },
            dataView: { show: true, readOnly: false },
            restore: { show: true },
            saveAsImage: { show: true }
          }
        },
        tooltip: {
          trigger: 'item',
         // formatter: '{a} <br/>{b} : {c} ({d}%)'
        },
        series: [
          {
            name: '当月绩效',
            type: 'pie',
            radius: [50, 250],
            center: ['50%', '45%'],
            roseType: 'area',
            itemStyle: {
              borderRadius: 8
            },
            data: [ ]
          }
        ]
      },



      departmentChartInstance: null,
      departmentOptions:{
        title: {
          text: "部门绩效",
          left: 'center',
          top: "0%",
          textStyle: {
            fontSize: 16,
            fontFamily: "Courier New",
            color: '#5580a0'
          }
        },
        legend: {
          top: '5%'
        },
        tooltip: {},
        dataset: {
         // dimensions: ['部门名称', '上月', '当月',],
         dimensions: [ 
          { name: 'departmentName', displayName: '部门' },
          { name: 'lastMonth', displayName: '上月' },
          { name: 'currentMonth', displayName: '本月' },
        ],
          source: [
            { departmentName: '軟件', lastMonth: 20, currentMonth: 24 },
            { departmentName: '質量', lastMonth: 33, currentMonth: 21, },
          ]
        },
        xAxis:
        {
          type: 'category', axisLabel:
          {
            rotate: 45,
            interval: 0
          }
        },
        yAxis: {},
        // Declare several bar series, each will be mapped
        // to a column of dataset.source by default.
        series: [{ type: 'bar' }, { type: 'bar' }]
      },


    };
  },
  created() {
    this.getEmpPerformanceData();
    this.getdeptPerformanceData();
  },
  mounted() {
    this.initDeptPerformanceCharts();
    this.initEmpPerformanceCharts();
    window.addEventListener('resize', () => {
      // this.initContainer().resize();
      //this.initTraffic().resize();
      //this.initDisk().resize();
    });
    //this.initDisk();
    setInterval(() => {
      // this.initContainer().setOption({
      //   series: [
      //     {
      //       data: data
      //     }
      //   ]
      // });
      //this.getCpuAndRamUsage();
    }, 60 * 1000);
  },
  methods: {

    initDeptPerformanceCharts() {
     this.departmentChartInstance = echarts.init(document.getElementById('dptPerformance'));
      this.departmentChartInstance.setOption(this.departmentOptions);

    },
    initEmpPerformanceCharts() {
      this.empChartInstance = echarts.init(document.getElementById('empPerformanceTop'));
      this.empChartInstance.setOption(this.empOptions);
    },

    getEmpPerformanceData() {
      getEmpPerformance().then((res) => {
        if (res.code == 200) {
          this.empOptions.series[0].data = res.data;
          this.empChartInstance.setOption(this.empOptions);
        }
      });
    },
    getdeptPerformanceData() {
      getDetpPerformance().then((res) => {
        if (res.code == 200) {
          this.departmentOptions.dataset.source = res.data;
          this.departmentChartInstance.setOption(this.departmentOptions);
        }
      });
    },

    // 打开加载层
    openLoading() {
      // this.$modal.loading("正在加载服务监控数据，请稍候！");
    },

  }

};
</script>

<style scoped lang="scss">
.home {
  blockquote {
    padding: 10px 20px;
    margin: 0 0 20px;
    font-size: 17.5px;
    border-left: 5px solid #eee;
  }

  hr {
    margin-top: 20px;
    margin-bottom: 20px;
    border: 0;
    border-top: 1px solid #eee;
  }

  .col-item {
    margin-bottom: 20px;
  }

  .el-row {
    margin-top: 2px
  }

  .el-col {
    margin-top: 2px;
  }

  ul {
    padding: 0;
    margin: 0;
  }

  font-family: "open sans",
  "Helvetica Neue",
  Helvetica,
  Arial,
  sans-serif;
  font-size: 13px;
  color: #676a6c;
  overflow-x: hidden;

  ul {
    list-style-type: none;
  }

  h4 {
    margin-top: 0px;
  }

  h2 {
    margin-top: 10px;
    font-size: 26px;
    font-weight: 100;
  }

  p {
    margin-top: 10px;

    b {
      font-weight: 700;
    }
  }

  .update-log {
    ol {
      display: block;
      list-style-type: decimal;
      margin-block-start: 1em;
      margin-block-end: 1em;
      margin-inline-start: 0;
      margin-inline-end: 0;
      padding-inline-start: 40px;
    }
  }
}

.el-row {
  margin-bottom: 20px;

  &:last-child {
    margin-bottom: 0;
  }
}

.el-col {
  border-radius: 4px;
}

.bg-purple-dark {
  background: #99a9bf;
}

.bg-purple {
  background: #d3dce6;
}

.bg-purple-light {
  background: #e5e9f2;
}

.grid-content {
  border-radius: 4px;
  min-height: 36px;
}

.row-bg {
  padding: 10px 0;
  background-color: #f9fafc;
}
</style>

