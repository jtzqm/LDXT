using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.IRepository.System;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Dtos.Performance;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WorkspaceManagement.Service.Implementations.Applicaton
{
    public class PerformanceService : IPerformanceService
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IUserRepository userRepository;
        private readonly IDepartmentRepository departmentRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;

        private readonly IOrderReportViewRepository _orderReportViewRepository;
        private readonly IOrderDetailViewRepository orderDetailViewRepository;
        public PerformanceService(IDepartmentRepository departmentRepository,
            IOrderReportViewRepository orderReportViewRepository, IOrderDetailViewRepository orderDetailViewRepository, IOrderDetailRepository orderDetailRepository, IHttpContextAccessor httpContextAccessor, IUserRepository userRepository)
        {
            this.departmentRepository = departmentRepository;
            _orderReportViewRepository = orderReportViewRepository;
            this.orderDetailViewRepository = orderDetailViewRepository;
            _orderDetailRepository = orderDetailRepository;
            this.httpContextAccessor = httpContextAccessor;
            this.userRepository = userRepository;
        }
        public async Task<IEnumerable<DepartmentPerformanceChartData>> GetDeptPerformanceChartDatasAsync()
        {
            var userId=  httpContextAccessor.HttpContext.GetUserId();
            var userEntity = userRepository.GetById(userId);
            List<DepartmentPerformanceChartData> result = new List<DepartmentPerformanceChartData>();
            if (userEntity == null)
            {
                // 当前登录用户记录缺失时返回空图表，避免空引用导致 500
                return result;
            }
            var dpts = departmentRepository.GetAll().Where(item=>item.CompanyId== userEntity.CompanyId);
            int year = DateTime.Now.Year;//当前年 
            int month = DateTime.Now.Month;//当前月 
            int beforeYear = 0;
            int beforeMouth = 0;
            if (month <= 1)//如果当前月是一月，那么年份就要减1 
            {
                beforeYear = year - 1;
                beforeMouth = 12;//上个月 
            }
            else
            {
                beforeYear = year;
                beforeMouth = month - 1;//上个月 
            }
            string beforeMouthLastDay = beforeYear + "年" + beforeMouth + "月" + DateTime.DaysInMonth(year, beforeMouth) + "日";//上个月最后一天 

            DateTime lastMonthStart=new DateTime(beforeYear, beforeMouth,1);
            DateTime lastMonthEnd = new DateTime(beforeYear, beforeMouth, DateTime.DaysInMonth(beforeYear,beforeMouth),23,59,59);

            var lastmonthDatas = await orderDetailViewRepository.GetDepartmentReport(new DeptQuery() {  Start=lastMonthStart,End=lastMonthEnd, OrderStatus = OrderStatusEnum.Finished });

            DateTime currentStart = new DateTime(year, month, 1);
            var currentMonthDatas = await orderDetailViewRepository.GetDepartmentReport(new DeptQuery() { Start = currentStart, End = DateTime.Now, OrderStatus= OrderStatusEnum.Finished });
            foreach (var dpt in dpts)
            {
                DepartmentPerformanceChartData data = new DepartmentPerformanceChartData();
                data.DepartmentName = dpt.DepartmentName;
                data.LastMonth = (float)lastmonthDatas.Where(item => item.DepartmentId == dpt.Id).Sum(a => a.TotalAmount);
                data.CurrentMonth = (float)currentMonthDatas.Where(item => item.DepartmentId == dpt.Id).Sum(a => a.TotalAmount);
                result.Add(data);
            }
            return result;
        }

        public async Task<IEnumerable<EmpPerformanceTopChartData>> GetEmpPerformanceChartDatasAsync(EmpPerformanceChartQuery query)
        {
            var userId = httpContextAccessor.HttpContext.GetUserId();
            var userEntity = userRepository.GetById(userId);

            List<EmpPerformanceTopChartData> result = new List<EmpPerformanceTopChartData>();
            if (userEntity == null)
            {
                // 当前登录用户记录缺失时返回空图表，避免空引用导致 500
                return result;
            }
            var now = DateTime.Now;
            var dataQuery = new PersonalQuery() { Start = new DateTime(now.Year, now.Month, 1), End = now, ReportStatus=new List<ReportStatusEnum>() {  ReportStatusEnum.Approved} };
            var datas = await _orderReportViewRepository.GetPersonalReportAsync(dataQuery);
            datas = datas.Where(item => item.CompanyId == userEntity.CompanyId);
            var names = datas.Select(item => item.ReportUserName).Distinct().ToList();
            for (int i = 0; i < names.Count(); i++)
            {
                var d = new EmpPerformanceTopChartData()
                {
                    Name = names[i],
                    Value = (float)datas.Where(item => item.ReportUserName == names[i]).Sum(a => a.Charges)
                };
                result.Add(d);
            }
            if (names.Count()>10)
            {
                return result.OrderByDescending(item => item.Value).Take(10);
            }
            else
            {
                return result.OrderByDescending(item => item.Value);
            }
            
        }



        public async Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query)
        {
            var datas= await orderDetailViewRepository.GetDepartmentReport(query);
            var rst = datas.ToList();
            for (int i = 0; i < rst.Count(); i++)
            {
                rst[i].Seq = i + 1;
            }
            return rst;
        }

        public async Task<IEnumerable<PersonalPerformanceView>> GetPersonalReport(PersonalQuery query)
        {
            var datas= await _orderReportViewRepository.GetPersonalReportAsync(query);
            var rst = datas.ToList();
            for (int i = 0; i < rst.Count(); i++)
            {
                rst[i].Seq = i + 1;
            }
            return rst;
        }

        public async  Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query)
        {
            var companyId= httpContextAccessor.HttpContext.GetCompanyId();
            var datas = await orderDetailViewRepository.GetPartnerReport(query, companyId);
            var rst = datas.ToList();
            for (int i = 0; i < rst.Count(); i++)
            {
                rst[i].Seq = i + 1;
            }
            return rst;
        }

        public async Task<IEnumerable<OrderDetailView>> GetUserOwnOrderReport(OrderCreaterQuery query)
        {
            var companyId = httpContextAccessor.HttpContext.GetCompanyId();
            var datas=  await _orderDetailRepository.GetUserOwnOrderDetails(query, companyId);
            var rst = datas.ToList();
            for (int i = 0; i < rst.Count(); i++)
            {
                rst[i].Seq = i + 1;
            }
            return rst;
        }

        //public async Task<PersonalCharts> GetPersonalCharts(PersonalQuery query)
        //{
        //    var datas = await this.GetPersonalReport(query);
        //    var names = datas.Select(item => item.ReportUserName).Distinct().ToList();
        //    PersonalCharts result = new PersonalCharts();
        //    result.XAxis = new List<DateTime>();
        //    result.Series = new List<YSeries>();

        //    DateTime begin = query.Start;
        //    while (begin.Date <= query.End.Date)
        //    {
        //        result.XAxis.Add(begin.Date);

        //        begin = begin.AddDays(1);
        //    }
        //    for (int i = 0; i < names.Count(); i++)
        //    {
        //        YSeries ySeries = new YSeries(names[i]);
        //        begin = query.Start;
        //        while (begin.Date <= query.End.Date)
        //        {
        //            var count = datas.Where(item => item.ReportUserName == names[i] && item.SubmitTime.Value.Date == begin.Date).Sum(a => a.TotalCharges);
        //            ySeries.Data.Add((float)count);
        //            begin= begin.AddDays(1);
        //        }
        //        result.Series.Add(ySeries);
        //    }
        //    return result;
        //}
    }
}
