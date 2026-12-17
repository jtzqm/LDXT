using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using WorkspaceManagement.Models.Dtos;
using WorkspaceManagement.Models.Views;

namespace WorkspaceManagement.Api.Tools
{
    public class ExcelHelper
    {
        public static void WriteTitle(List<string> titles)
        {
            // 创建一个新的工作簿
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            // 创建一行
            IRow row = sheet.CreateRow(0);
            for (int i = 0; i < titles.Count(); i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellValue(titles[i]);
            }
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            using (FileStream fs = new FileStream(path+"/example.xlsx", FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
        }

        public static IWorkbook WriteDeptReportExcel(string[] titles,List<OrderDetailView> datas)
        {
            // 创建一个新的工作簿
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            // 创建一行
            IRow titleRow = sheet.CreateRow(0);
            for (int i = 0; i < titles.Length; i++)
            {
                ICell cell = titleRow.CreateCell(i);
                #region 前段传进来的列名字
                //        { key: 'seq', label: `序号` },
                //{ key: 'orderNo', label: `订单号`, visible: true },
                //{ key: 'customerName', label: `客户名称`, visible: true },
                //{ key: 'orderName', label: `订单名称`, visible: true },
                //{ key: 'departmentName', label: `所属部门`, visible: true },
                //{ key: 'orderSrc', label: `客户来源`, visible: true },
                //{ key: 'createTime', label: `创建时间`, visible: true },
                //{ key: 'createUserName', label: `创建人员`, visible: true },
                //{ key: 'totalAmount', label: `总业绩`, visible: true },
                //{ key: 'payAmount', label: `发放提成`, visible: true },
                //{ key: 'remarks', label: `备注`, visible: true },
                //{ key: 'orderStatus', label: `订单状态`, visible: true }, 
                #endregion
                #region 设置标题
                if (titles[i] == "seq")
                {
                    sheet.SetColumnWidth(i, 7*256);
                    cell.SetCellValue("序号");
                }
                else if (titles[i] == "orderNo")
                {
                    sheet.SetColumnWidth(i, 15*256);
                    cell.SetCellValue("订单号");
                }
                else if (titles[i] == "customerName")
                {
                    sheet.SetColumnWidth(i, 15 * 256);
                    cell.SetCellValue("客户名称");
                }
                else if (titles[i] == "orderName")
                {
                    sheet.SetColumnWidth(i, 25*256);
                    cell.SetCellValue("订单名称");
                }
                else if (titles[i] == "departmentName")
                {
                    sheet.SetColumnWidth(i, 13*256);
                    cell.SetCellValue("所属部门");
                }
                else if (titles[i] == "partnerName")
                {
                    sheet.SetColumnWidth(i, 10*256);
                    cell.SetCellValue("客户来源");
                }
                else if (titles[i] == "createTime")
                {
                    sheet.SetColumnWidth(i, 20*256);
                    cell.SetCellValue("创建时间");
                }
                else if (titles[i] == "createUserName")
                {
                    sheet.SetColumnWidth(i, 16*256);
                    cell.SetCellValue("创建人员");
                }
                else if (titles[i] == "totalAmount")
                {
                    sheet.SetColumnWidth(i, 12*256);
                    cell.SetCellValue("总业绩");
                }
                else if (titles[i] == "payAmount")
                {
                    sheet.SetColumnWidth(i, 12*256);
                    cell.SetCellValue("发放提成");
                }
                else if (titles[i] == "remarks")
                {
                    sheet.SetColumnWidth(i, 24*256);
                    cell.SetCellValue("备注");
                }
                else if (titles[i] == "orderStatus")
                {
                    sheet.SetColumnWidth(i, 12*256);
                    cell.SetCellValue("订单状态");
                }
             
                #endregion
            }
            //创建数据行
            for (int i = 0; i < datas.Count(); i++)
            {
                var data=datas[i];
              
                IRow row = sheet.CreateRow(1+i);
                for (int j = 0; j < titles.Length; j++)
                {
                    ICell cell = row.CreateCell(j);
                    if (titles[j] == "seq")
                    {
                        cell.SetCellValue(data.Seq);
                    }
                    else if (titles[j] == "orderNo")
                    {
                        cell.SetCellValue(data.OrderNo ?? "");
                    }
                    else if (titles[j] == "customerName")
                    {
                        cell.SetCellValue(data.CustomerName ?? "");
                    }
                    else if (titles[j] == "departmentName")
                    {
                        cell.SetCellValue(data.DepartmentName ?? "");
                    }
                    else if (titles[j] == "orderName")
                    {
                        cell.SetCellValue(data.OrderName ?? "");
                    }
                    else if (titles[j] == "partnerName")
                    {
                        cell.SetCellValue(data.PartnerName??"");
                    }
                    else if (titles[j] == "createTime")
                    {
                        cell.SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    else if (titles[j] == "createUserName")
                    {
                        cell.SetCellValue(data.CreateUserName??"");
                    }
                    else if (titles[j] == "totalAmount")
                    {
                        if (data.TotalAmount == null)
                        {
                            cell.SetCellValue(0);
                        }
                        else
                        {
                            cell.SetCellValue(Convert.ToDouble((decimal)data.TotalAmount));
                        }
                      
                    }
                    else if (titles[j] == "payAmount")
                    {
                        if (data.PayAmount == null)
                        {
                            cell.SetCellValue(0);
                        }
                        else
                        {
                            cell.SetCellValue(Convert.ToDouble((decimal)data.PayAmount));
                        }
                    }
                    else if (titles[j] == "remarks")
                    {
                        cell.SetCellValue(data.Remarks);
                    }
                    else if (titles[j] == "orderStatus")
                    {
                        var status = data.OrderStatus == Models.Entities.Application.OrderStatusEnum.UnFinish ? "未完成" : "已完成";
                        cell.SetCellValue(status);
                    }
                }
            
            }
            IRow totalRow = sheet.CreateRow(1+datas.Count());
            //统计行
            for (int i = 0; i < titles.Count(); i++)
            {
                ICell cell = totalRow.CreateCell(i);
                if (i==0)
                {
                    cell.SetCellValue("合计");
                    continue;
                }
                #region 
                if (titles[i] == "seq")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderNo")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "customerName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "departmentName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "partnerName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "createTime")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "createUserName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "totalAmount")
                {
                    cell.SetCellValue(Convert.ToDouble( (decimal)datas.Sum(item=>item.TotalAmount)));
                }
                else if (titles[i] == "payAmount")
                {
                    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.PayAmount)));
                }
                else if (titles[i] == "remarks")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderStatus")
                {
                    cell.SetCellValue("N/A");
                }
                #endregion
            }
            return workbook;
        }

        public static IWorkbook WritePersonalReportExcel(string[] titles, List<PersonalPerformanceView> datas)
        {
            // 创建一个新的工作簿
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            // 创建一行
            IRow titleRow = sheet.CreateRow(0);
            for (int i = 0; i < titles.Length; i++)
            {
                /*
                  { key: 'seq', label: `序号` },
        { key: 'orderNo', label: `订单号`, visible: true },
        { key: 'orderName', label: `订单名称`, visible: true },
        { key: 'reportUserName', label: `报单人`, visible: true },
        { key: 'submitTime', label: `提交时间`, visible: true },
        { key: 'totalCharges', label: `个人业绩`, visible: true },
        { key: 'actualCharges', label: `收收业绩`, visible: true },
        { key: 'reportStatus', label: `状态`, visible: true },
                 */
                ICell cell = titleRow.CreateCell(i);
                #region 设置标题
                if (titles[i] == "seq")
                {
                    sheet.SetColumnWidth(i, 8 * 256);
                    cell.SetCellValue("序号");
                }
                else if (titles[i] == "orderNo")
                {
                    sheet.SetColumnWidth(i, 18 * 256);
                    cell.SetCellValue("订单号");
                }
                else if (titles[i] == "orderName")
                {
                    sheet.SetColumnWidth(i, 36 * 256);
                    cell.SetCellValue("订单名称");
                }
                else if (titles[i] == "reportUserName")
                {
                    sheet.SetColumnWidth(i, 20 * 256);
                    cell.SetCellValue("报单人");
                }
                else if (titles[i] == "submitTime")
                {
                    sheet.SetColumnWidth(i, 22 * 256);
                    cell.SetCellValue("提交时间");
                }
                else if (titles[i] == "charges")
                {
                    sheet.SetColumnWidth(i, 14 * 256);
                    cell.SetCellValue("订单业绩");
                }
                else if (titles[i] == "actualCharges")
                {
                    sheet.SetColumnWidth(i, 14 * 256);
                    cell.SetCellValue("实收业绩");
                }
                else if (titles[i] == "reportStatus")
                {
                    sheet.SetColumnWidth(i, 10 * 256);
                    cell.SetCellValue("状态");
                }
                else if (titles[i] == "orderCreateTime")
                {
                    sheet.SetColumnWidth(i, 22 * 256);
                    cell.SetCellValue("订单创建时间");
                }

                #endregion
            }
            //创建数据行
            for (int i = 0; i < datas.Count(); i++)
            {
                var data = datas[i];

                IRow row = sheet.CreateRow(1 + i);
                for (int j = 0; j < titles.Length; j++)
                {
                    ICell cell = row.CreateCell(j);
                    if (titles[j] == "seq")
                    {
                        cell.SetCellValue(data.Seq);
                    }
                    else if (titles[j] == "orderNo")
                    {
                        cell.SetCellValue(data.OrderNo ?? "");
                    }
                    else if (titles[j] == "orderName")
                    {
                        cell.SetCellValue(data.OrderName ?? "");
                    }
                    else if (titles[j] == "reportUserName")
                    {
                        cell.SetCellValue(data.ReportUserName ?? "");
                    }
                    else if (titles[j] == "submitTime")
                    {
                        cell.SetCellValue(data.SubmitTime?.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    else if (titles[j] == "orderCreateTime")
                    {
                        cell.SetCellValue(data.OrderCreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    }

                    else if (titles[j] == "charges")
                    {
                        if (data.Charges == null)
                        {
                            cell.SetCellValue(0);
                        }
                        else
                        {
                            cell.SetCellValue(Convert.ToDouble((decimal)data.Charges));
                        }
                    }
                    //else if (titles[j] == "totalCharges")
                    //{
                    //    if (data.TotalCharges == null)
                    //    {
                    //        cell.SetCellValue(0);
                    //    }
                    //    else
                    //    {
                    //        cell.SetCellValue(Convert.ToDouble((decimal)data.TotalCharges));
                    //    }
                    //}
                    //else if (titles[j] == "actualCharges")
                    //{
                    //    if (data.ActualCharges == null)
                    //    {
                    //        cell.SetCellValue(0);
                    //    }
                    //    else
                    //    {
                    //        cell.SetCellValue(Convert.ToDouble((decimal)data.ActualCharges));
                    //    }
                    //}
                    else if (titles[j] == "reportStatus")
                    {
                        string status = "";
                        switch (data.UserOrderStatus)
                        {
                            case Models.Entities.Application.ReportStatusEnum.Edit:
                                status = "编辑中";
                                break;
                            case Models.Entities.Application.ReportStatusEnum.Submitted:
                                status = "已提交";
                                break;
                            case Models.Entities.Application.ReportStatusEnum.Approved:
                                status = "已同意";
                                break;
                            case Models.Entities.Application.ReportStatusEnum.Reject:
                                status = "已拒绝";
                                break;
                            case Models.Entities.Application.ReportStatusEnum.Approving:
                                status = "审批中";
                                break;
                            default:
                                break;
                        }
                        cell.SetCellValue(status);
                    }
                }

            }
            IRow totalRow = sheet.CreateRow(1 + datas.Count());
            //统计行
            for (int i = 0; i < titles.Count(); i++)
            {
                ICell cell = totalRow.CreateCell(i);
                if (i == 0)
                {
                    cell.SetCellValue("合计");
                    continue;
                }
                #region 
                if (titles[i] == "seq")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderNo")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "reportUserName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "submitTime")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "charges")
                {
                    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.Charges)));
                }
                //else if (titles[i] == "totalCharges")
                //{
                //    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.TotalCharges)));
                //}
                //else if (titles[i] == "actualCharges")
                //{
                //    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.ActualCharges)));
                //}
                else if (titles[i] == "reportStatus")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "reportStatus")
                {
                    cell.SetCellValue("N/A");
                }
                #endregion
            }
            return workbook;
        }



        public static IWorkbook WritePartnerReportExcel(string[] titles, List<OrderDetailView> datas)
        {
            // 创建一个新的工作簿
            IWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet("sheet1");
            // 创建一行
            IRow titleRow = sheet.CreateRow(0);
            for (int i = 0; i < titles.Length; i++)
            {
                ICell cell = titleRow.CreateCell(i);
                #region 前段传进来的列名字
                //        { key: 'seq', label: `序号` },
                //{ key: 'orderNo', label: `订单号`, visible: true },
                //{ key: 'customerName', label: `客户名称`, visible: true },
                //{ key: 'orderName', label: `订单名称`, visible: true },
                //{ key: 'departmentName', label: `所属部门`, visible: true },
                //{ key: 'orderSrc', label: `客户来源`, visible: true },
                //{ key: 'createTime', label: `创建时间`, visible: true },
                //{ key: 'createUserName', label: `创建人员`, visible: true },
                //{ key: 'totalAmount', label: `总业绩`, visible: true },
                //{ key: 'payAmount', label: `发放提成`, visible: true },
                //{ key: 'remarks', label: `备注`, visible: true },
                //{ key: 'orderStatus', label: `订单状态`, visible: true }, 
                #endregion
                #region 设置标题
                if (titles[i] == "seq")
                {
                    sheet.SetColumnWidth(i, 7 * 256);
                    cell.SetCellValue("序号");
                }
                else if (titles[i] == "orderNo")
                {
                    sheet.SetColumnWidth(i, 18 * 256);
                    cell.SetCellValue("订单号");
                }
                else if (titles[i] == "customerName")
                {
                    sheet.SetColumnWidth(i, 15 * 256);
                    cell.SetCellValue("客户名称");
                }
                else if (titles[i] == "orderName")
                {
                    sheet.SetColumnWidth(i, 25 * 256);
                    cell.SetCellValue("订单名称");
                }
                else if (titles[i] == "partnerName")
                {
                    sheet.SetColumnWidth(i, 13 * 256);
                    cell.SetCellValue("客户来源");
                }
                else if (titles[i] == "createUserName")
                {
                    sheet.SetColumnWidth(i, 15 * 256);
                    cell.SetCellValue("订单创建人");
                }
                else if (titles[i] == "createTime")
                {
                    sheet.SetColumnWidth(i, 20 * 256);
                    cell.SetCellValue("创建时间");
                }
                
                else if (titles[i] == "totalAmount")
                {
                    sheet.SetColumnWidth(i, 12 * 256);
                    cell.SetCellValue("总业绩");
                }
                else if (titles[i] == "payAmount")
                {
                    sheet.SetColumnWidth(i, 12 * 256);
                    cell.SetCellValue("发放提成");
                }
                else if (titles[i] == "remarks")
                {
                    sheet.SetColumnWidth(i, 24 * 256);
                    cell.SetCellValue("备注");
                }
                else if (titles[i] == "orderStatus")
                {
                    sheet.SetColumnWidth(i, 12 * 256);
                    cell.SetCellValue("订单状态");
                }

                #endregion
            }
            //创建数据行
            for (int i = 0; i < datas.Count(); i++)
            {
                var data = datas[i];

                IRow row = sheet.CreateRow(1 + i);
                for (int j = 0; j < titles.Length; j++)
                {
                    ICell cell = row.CreateCell(j);
                    if (titles[j] == "seq")
                    {
                        cell.SetCellValue(data.Seq);
                    }
                    else if (titles[j] == "orderNo")
                    {
                        cell.SetCellValue(data.OrderNo ?? "");
                    }
                    else if (titles[j] == "customerName")
                    {
                        cell.SetCellValue(data.CustomerName ?? "");
                    }
                    else if (titles[j] == "orderName")
                    {
                        cell.SetCellValue(data.OrderName ?? "");
                    }
                    else if (titles[j] == "partnerName")
                    {
                        cell.SetCellValue(data.PartnerName ?? "");
                    }
                    else if (titles[j] == "createUserName")
                    {
                        cell.SetCellValue(data.CreateUserName ?? "");
                    }
                    else if (titles[j] == "createTime")
                    {
                        cell.SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    }
                    else if (titles[j] == "totalAmount")
                    {
                        if (data.TotalAmount == null)
                        {
                            cell.SetCellValue(0);
                        }
                        else
                        {
                            cell.SetCellValue(Convert.ToDouble((decimal)data.TotalAmount));
                        }

                    }
                    else if (titles[j] == "payAmount")
                    {
                        if (data.PayAmount == null)
                        {
                            cell.SetCellValue(0);
                        }
                        else
                        {
                            cell.SetCellValue(Convert.ToDouble((decimal)data.PayAmount));
                        }
                    }
                    else if (titles[j] == "remarks")
                    {
                        cell.SetCellValue(data.Remarks);
                    }
                    else if (titles[j] == "orderStatus")
                    {
                        var status = data.OrderStatus == Models.Entities.Application.OrderStatusEnum.UnFinish ? "未完成" : "已完成";
                        cell.SetCellValue(status);
                    }
                }

            }
            IRow totalRow = sheet.CreateRow(1 + datas.Count());
            //统计行
            for (int i = 0; i < titles.Count(); i++)
            {
                ICell cell = totalRow.CreateCell(i);
                if (i == 0)
                {
                    cell.SetCellValue("合计");
                    continue;
                }
                #region 
                if (titles[i] == "seq")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderNo")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "customerName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderSrc")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "createUserName")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "createTime")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "totalAmount")
                {
                    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.TotalAmount)));
                }
                else if (titles[i] == "payAmount")
                {
                    cell.SetCellValue(Convert.ToDouble((decimal)datas.Sum(item => item.PayAmount)));
                }
                else if (titles[i] == "remarks")
                {
                    cell.SetCellValue("N/A");
                }
                else if (titles[i] == "orderStatus")
                {
                    cell.SetCellValue("N/A");
                }
                #endregion
            }
            return workbook;
        }
    }
}
