using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.FrontModels;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Service.Interfaces.Applicaton
{
    public interface IOrderReportService : IBaseService<OrderReportEntity>
    {
   


        Task<OrderReprotDto> GetOrderReproyByOrderIdUserIdAsync(Guid orderId, Guid userId);

        Task<OrderReportEntity?> CreateUpdateOrderReportAsync(CreateUpdateOrderReport report,Guid userId);

        Task<OrderReportEntity?> SubmitReportAsync(SubmitOrderReport report, Guid userId);

        Task<bool> DeleteAttachmentAsync(DeleteOrderAttachment data);


    }
}
