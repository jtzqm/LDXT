using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkspaceManagement.Api.WorkspaceFilter;
using WorkspaceManagement.Models;
using WorkspaceManagement.Models.Entities.System;
using WorkspaceManagement.SqlRepository;

namespace WorkspaceManagement.Api.Controllers.System
{
    /// <summary>
    /// 操作审计日志查询（只读）。数据由 OperLogMiddleware 在每次写操作后自动写入。
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SysOperLogController : ApiBaseController
    {
        private readonly WorkspaceDbContext _db;

        public SysOperLogController(WorkspaceDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// 分页查询审计日志（按时间倒序）。需要“查看全部数据”权限（1904）。
        /// </summary>
        [WorkspacePermission(1904)]
        [HttpGet(nameof(GetList))]
        public async Task<IActionResult> GetList([FromQuery] int pageNum = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? userCode = null,
            [FromQuery] string? path = null,
            [FromQuery] string? beginTime = null,
            [FromQuery] string? endTime = null)
        {
            pageNum = Math.Max(1, pageNum);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var q = _db.Set<OperLogEntity>().AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(userCode))
                q = q.Where(x => x.UserCode != null && x.UserCode.Contains(userCode));
            if (!string.IsNullOrWhiteSpace(path))
                q = q.Where(x => x.Path.Contains(path));
            if (DateTime.TryParse(beginTime, out var begin))
                q = q.Where(x => x.CreateTime >= begin);
            if (DateTime.TryParse(endTime, out var end))
                q = q.Where(x => x.CreateTime <= end);

            int total = await q.CountAsync();
            var data = await q.OrderByDescending(x => x.Id)
                              .Skip((pageNum - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();

            return Success(new PageResult<OperLogEntity>
            {
                Data = data,
                DataTotal = total,
                PageNum = pageNum,
                PageTotal = (int)Math.Ceiling(total * 1.0 / pageSize)
            });
        }
    }
}
