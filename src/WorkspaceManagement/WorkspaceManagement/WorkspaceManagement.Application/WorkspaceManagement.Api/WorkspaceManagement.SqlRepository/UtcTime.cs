using System;

namespace WorkspaceManagement.SqlRepository
{
    /// <summary>
    /// 查询时间范围统一转 UTC 的工具。
    ///
    /// 背景：数据库中的时间列是 timestamp without time zone，而 EF/Npgsql 为 DateTime 生成的
    /// 参数类型是 timestamptz；Npgsql 只接受 Kind=Utc 的值写入 timestamptz 参数，
    /// 传入 Kind=Unspecified（例如前端日期选择器传 "yyyy-MM-dd" 反序列化得到的值）会直接抛
    /// "Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone'"。
    ///
    /// 换算口径（与写入口径一致：业务代码写库统一用 DateTime.Now，即服务器本地时间）：
    ///  - Kind=Utc    ：原样返回；
    ///  - Kind=Local  ：ToUniversalTime()；
    ///  - Unspecified ：视为服务器本地时间，先 SpecifyKind(Local) 再转 UTC。
    ///
    /// 所有查询对象（Start/End/BeginTime/EndTime）在拼 SQL 前都要经过这里。
    /// </summary>
    public static class UtcTime
    {
        public static DateTime ToUtc(DateTime value)
        {
            return value.Kind switch
            {
                DateTimeKind.Utc => value,
                DateTimeKind.Local => value.ToUniversalTime(),
                _ => DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime()
            };
        }

        /// <summary>
        /// 把日期值的"当天 23:59:59"（本地时间）转成 UTC。
        /// 保持原逻辑：取传入值年月日作为本地日期，结束时间补到当天最后一秒。
        /// </summary>
        public static DateTime EndOfDayToUtc(DateTime value)
        {
            var endOfDay = new DateTime(value.Year, value.Month, value.Day, 23, 59, 59, DateTimeKind.Local);
            return endOfDay.ToUniversalTime();
        }
    }
}
