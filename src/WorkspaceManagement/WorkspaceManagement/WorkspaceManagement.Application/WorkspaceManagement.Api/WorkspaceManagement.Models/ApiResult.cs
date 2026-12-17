using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models
{
    public class ApiResult
    {
        public ApiResult()
        {
           
        }
        public ApiResult(object data)
        {
            Code=200;
            Messages = "success";
            Data = data;
        }
        public string Messages { get; set; }
        public int Code { get; set; }
        public object Data { get; set; }
    }
}
