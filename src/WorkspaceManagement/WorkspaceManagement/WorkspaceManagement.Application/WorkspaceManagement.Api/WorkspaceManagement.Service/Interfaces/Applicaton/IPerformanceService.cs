using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Dtos.Performance;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IPerformanceService
    {
        Task<IEnumerable<EmpPerformanceTopChartData>> GetEmpPerformanceChartDatasAsync(EmpPerformanceChartQuery query);

        Task<IEnumerable<DepartmentPerformanceChartData>> GetDeptPerformanceChartDatasAsync();

        Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query);

        Task<IEnumerable<PersonalPerformanceView>> GetPersonalReport(PersonalQuery query);

        Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query);



        Task<IEnumerable<OrderDetailView>> GetUserOwnOrderReport(OrderCreaterQuery query);


        //Task<PersonalCharts> GetPersonalCharts(PersonalQuery query);
    }
}
