using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.IRepository.Application;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.Application;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.Models.QueryModel;
using WorkspaceManagement.Models.QueryModel.Performance;
using WorkspaceManagement.Models.Views;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WorkspaceManagement.SqlRepository.Application
{
    public class OrderRepository : BaseRepository<OrderEntity>, IOrderRepository
    {
        public OrderRepository(WorkspaceDbContext context) : base(context) { }

        public async Task<bool> CreateOrder(OrderEntity order, OrderDetailEntity orderDetail, IEnumerable<UserOrderEntity> userOrders)
        {
            var dbContext = _context;
            {
                using ( var transaction= dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        dbContext.Orders.Add(order);
                        dbContext.OrderDetails.Add(orderDetail);
                        dbContext.UserOrders.AddRange(userOrders);
                        await dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                  
                }
            }
         
        }

        public async Task<IEnumerable<OrderDetailView>> GetDepartmentReport(DeptQuery query)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var dbContext = _context;
            {
                var orderQuery = dbContext.OrderDetailViews.Where(item => item.CreateTime >= query.Start && item.CreateTime <= query.End && item.DepartmentId==query.DepartmentId);
                if (query.OrderStatus!=null)
                {
                    orderQuery = orderQuery.Where(item => item.OrderStatus == query.OrderStatus);
                }
                return await orderQuery.OrderByDescending(data=>data.CreateTime).ToListAsync();
            }
        }

        public async Task<OrderDto> GetOrderViewAsync(Expression<Func<OrderDto, bool>> expression)
        {
            var context = _context;
            {
                return await context.OrderViews.FirstOrDefaultAsync(expression);
            }
        }

        public async Task<PageResult<OrderDto>> GetPageOrdersAsync(OrderQuery query)
        {
            // 结束日期补到当天 23:59:59（本地时间）后统一转 UTC，满足 Npgsql timestamptz 参数要求
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.EndOfDayToUtc(query.End);
            var dbContext = _context;
            {
                IQueryable<OrderDto> userQueryable = dbContext.OrderViews.Where(u => u.Deleted == false &&  u.CreateTime>=query.Start && u.CreateTime<=query.End);
                if (!string.IsNullOrEmpty(query.OrderNameOrNo))
                {
                    userQueryable = userQueryable.Where(o => o.OrderName.Contains(query.OrderNameOrNo) || o.OrderNo.Contains(query.OrderNameOrNo));
                }
                if (query.DepartmentId!=null && query.DepartmentId!=0)
                {
                    userQueryable = userQueryable.Where(o => o.DepartmentId== query.DepartmentId);
                }
                if (query.CustomerId != null && query.CustomerId !=Guid.Empty)
                {
                    userQueryable = userQueryable.Where(o => o.CustomerId == query.CustomerId);
                }
                if (query.OrderStatus != null)
                {
                    userQueryable = userQueryable.Where(o => o.OrderStatus == query.OrderStatus);
                }
                if (query.CompanyId!= null && query.CompanyId != 0)
                {
                    userQueryable = userQueryable.Where(o => o.CompanyId == query.CompanyId);
                }
                var cont = userQueryable.Count();
                var data = await userQueryable.OrderByDescending(item => item.CreateTime).Skip(query.PageSize * (query.PageNum - 1)).Take(query.PageSize).ToListAsync();
                var rst = new PageResult<OrderDto>();
                rst.Data = data;
                rst.DataTotal = cont;
                rst.PageNum = query.PageNum;
                rst.PageTotal = (int)Math.Ceiling(rst.DataTotal * 1.0 / query.PageSize * 1.0);
                return rst;
            }
        }

        public async Task<IEnumerable<OrderDetailView>> GetPartnerReport(PartnerQuery query)
        {
            query.Start = UtcTime.ToUtc(query.Start);
            query.End = UtcTime.ToUtc(query.End);
            var dbContext = _context;
            {
                var orderQuery = dbContext.OrderDetailViews.Where(item => item.CreateTime >= query.Start && item.CreateTime <= query.End );
                if (!string.IsNullOrEmpty( query.PartnerName) )
                {
                    orderQuery = orderQuery.Where(item => item.PartnerName .Contains(query.PartnerName));
                }
                if (query.OrderStatus!=null)
                {
                    orderQuery = orderQuery.Where(item => item.OrderStatus==query.OrderStatus);
                }
                return await orderQuery.OrderByDescending(data => data.CreateTime).ToListAsync();
            }
        }

        public async Task<bool> UpdateOrderDetail(OrderDetailEntity orderDetail, IEnumerable<UserOrderEntity> userOrders)
        {
            var dbContext = _context;
            {
                using (var transaction = dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        List<UserOrderEntity> newUserOrders = new List<UserOrderEntity>(); //新追加的
                        List<UserOrderEntity> alreadySelectedUserOrders = new List<UserOrderEntity>();//前面传进来的用户和数据库里面都有的
                        //旧的用户订单 修改时候，如果派给的人员已经派过这个订单，则不动，把追加的添加到用户订单，不用的从用户订单删除。
                        var  oldAllUserOrders =await dbContext.UserOrders.Where(item=>item.OrderId==orderDetail.OrderId).ToListAsync();
                 
                        foreach (var item in userOrders)
                        {
                            var uo = oldAllUserOrders.FirstOrDefault(o => o.UserId == item.UserId && o.OrderId == item.OrderId);
                            if (uo==null)    //新增的派单人员
                            {
                                newUserOrders.Add(item);
                            }
                            else
                            {
                                uo.Charges = item.Charges;
                                uo.ActualCharges = item.ActualCharges;
                                uo.PerformancePercent = item.PerformancePercent;
                                alreadySelectedUserOrders.Add(uo);
                            }
                        }
                        foreach (var item in alreadySelectedUserOrders)
                        {
                           var rst= oldAllUserOrders.Remove(item);
                        }
                        foreach (var oldUo in oldAllUserOrders)
                        {
                           var report=  dbContext.OrderReports.FirstOrDefault(or => or.UserId == oldUo.UserId && or.OrderId == oldUo.OrderId);
                            if (report != null)
                            {
                                dbContext.OrderReports.Remove(report);
                            }
                        }
                        dbContext.UserOrders.RemoveRange(oldAllUserOrders);
                        dbContext.OrderDetails.Update(orderDetail);
                        dbContext.UserOrders.AddRange(newUserOrders);
                        await dbContext.SaveChangesAsync();
                        await transaction.CommitAsync();
                        return true;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }

                }
            }

        }
    }
}