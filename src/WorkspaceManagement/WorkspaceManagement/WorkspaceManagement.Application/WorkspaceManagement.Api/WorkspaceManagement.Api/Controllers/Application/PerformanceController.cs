using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using WorkspaceManagement.Api.Tools;
using WorkspaceManagement.Models.Dtos.Performance;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Service.Interfaces.Applicaton;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WorkspaceManagement.Api.Controllers.Application
{
    [ApiController]
    [Route("api/[controller]")]
    public class PerformanceController : ApiBaseController
    {
        private readonly IPerformanceService performanceService;
        public PerformanceController(IPerformanceService performanceService)
        {
            this.performanceService = performanceService;
        }
        [HttpGet(nameof(EmpPerformance))]
        public async Task<IActionResult> EmpPerformance()
        {
             var datas=await performanceService.GetEmpPerformanceChartDatasAsync(null);
            return Success(datas);
        }
        /// <summary>
        /// 部门当月绩效
        /// </summary>
        /// <returns></returns>
        [HttpGet(nameof(DetpPerformance))]
        public async Task<IActionResult>  DetpPerformance()
        {
            var datas = await performanceService.GetDeptPerformanceChartDatasAsync();
            return Success(datas);
        }

        [HttpGet(nameof(GetDeptReport))]
        public async Task<IActionResult> GetDeptReport([FromQuery]DeptQuery query)
        {
            if (query.DepartmentId==0)
            {
                return Success();
            }
            var datas = await performanceService.GetDepartmentReport(query);
            return Success(datas);
        }

        [HttpPost(nameof(DeptReportExport))]
        public async Task<IActionResult> DeptReportExport([FromBody] DeptExportQuery query)
        {
            await Task.Delay(2000);
            if (query.Query.DepartmentId == 0)
            {
                return Fail("请选择部门");
            }
            var datas = await performanceService.GetDepartmentReport(query.Query);
            var workbook = ExcelHelper.WriteDeptReportExcel(query.ExportColumns.ToArray(),datas.ToList());
            // 创建一个新的工作簿  
            using (var stream = new MemoryStream())
            {
                string fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                workbook.Write(stream);
                Response.Headers["Access-Control-Expose-Headers"] = "Content-Disposition";
                Response.Headers.ContentDisposition = $"attachment; filename={fileName}";
                //  return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                return File(stream.ToArray(), "application/octet-stream");
            }
           // return Success(datas);
        }

        [HttpGet(nameof(GetPersonalReport))]
        public async Task<IActionResult> GetPersonalReport([FromQuery] PersonalQuery query)
        {
            var datas = await performanceService.GetPersonalReport(query);
            return Success(datas);
        }
        [HttpPost(nameof(PersonalReportExport))]
        public async Task<IActionResult> PersonalReportExport([FromBody] PersonalExportQuery query)
        {
            await Task.Delay(1000);
            var datas = await performanceService.GetPersonalReport(query.Query);
            var workbook = ExcelHelper.WritePersonalReportExcel(query.ExportColumns.ToArray(), datas.ToList());
            // 创建一个新的工作簿  
            using (var stream = new MemoryStream())
            {
                string fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                workbook.Write(stream);
                Response.Headers["Access-Control-Expose-Headers"] = "Content-Disposition";
                Response.Headers.ContentDisposition = $"attachment; filename={fileName}";
                //  return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                return File(stream.ToArray(), "application/octet-stream");
            }
            // return Success(datas);
        }


        [HttpGet(nameof(GetPartnerReport))]
        public async Task<IActionResult> GetPartnerReport([FromQuery] PartnerQuery query)
        {
            var datas = await performanceService.GetPartnerReport(query);
            return Success(datas);
        }

        [HttpPost(nameof(PartnerReportExport))]
        public async Task<IActionResult> PartnerReportExport([FromBody] PartnerExportQuery query)
        {
            await Task.Delay(1000);
            var datas = await performanceService.GetPartnerReport(query.Query);
            var workbook = ExcelHelper.WritePartnerReportExcel(query.ExportColumns.ToArray(), datas.ToList());
            // 创建一个新的工作簿  
            using (var stream = new MemoryStream())
            {
                string fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                workbook.Write(stream);
                Response.Headers["Access-Control-Expose-Headers"] = "Content-Disposition";
                Response.Headers.ContentDisposition = $"attachment; filename={fileName}";
                //  return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                return File(stream.ToArray(), "application/octet-stream");
            }
            // return Success(datas);
        }


        /// <summary>
        /// 订单创建人报表
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet(nameof(GetUserOwnOrderReport))]
        public async Task<IActionResult> GetUserOwnOrderReport([FromQuery] OrderCreaterQuery query)
        {
            var datas = await performanceService.GetUserOwnOrderReport(query);
            return Success(datas);
        }

        [HttpPost(nameof(UserOwnOrderReportExport))]
        public async Task<IActionResult> UserOwnOrderReportExport([FromBody] OrderCreaterExportQuery query)
        {
            var datas = await performanceService.GetUserOwnOrderReport(query.Query);
            var workbook = ExcelHelper.WritePartnerReportExcel(query.ExportColumns.ToArray(), datas.ToList());
            // 创建一个新的工作簿  
            using (var stream = new MemoryStream())
            {
                string fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xlsx";
                workbook.Write(stream);
                Response.Headers["Access-Control-Expose-Headers"] = "Content-Disposition";
                Response.Headers.ContentDisposition = $"attachment; filename={fileName}";
                //  return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                return File(stream.ToArray(), "application/octet-stream");
            }
            // return Success(datas);
        }

    }
}
