using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkspaceManagement.Models.QueryModel;

namespace WorkspaceManagement.Models
{
    public class PageResult<T>
    {
        /// <summary>
        /// 当前页数
        /// </summary>
        public int PageNum { get; set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        public int DataTotal { get; set; }
        /// <summary>
        /// 总页数
        /// </summary>
        public int PageTotal { get; set; }
        /// <summary>
        /// 当前页数据
        /// </summary>
        public IEnumerable<T> Data { get; set; }
        public PageResult()
        {

        }
        public PageResult(BaseQuery query, int count, IEnumerable<T> datas)
        {
            this.PageNum = query.PageNum;
            this.DataTotal = count;
            this.PageTotal = (int)Math.Ceiling(count * 1.0 / query.PageSize);
            this.Data = datas;
        }

    }
}
