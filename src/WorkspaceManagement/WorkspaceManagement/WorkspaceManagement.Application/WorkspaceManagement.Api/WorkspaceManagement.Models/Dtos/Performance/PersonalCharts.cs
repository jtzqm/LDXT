using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkspaceManagement.Models.Dtos.Performance
{
    public class PersonalCharts
    {

        public List<DateTime> XAxis { get; set; }
        public List<YSeries> Series { get; set; }
    }
    public class YSeries
    {
        public YSeries( string  name)
        {
            Name=name;
            Type = "line";
            Stack = "Total";
            Data = new List<float>();
        }
        public YSeries( )
        {
            
        }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Stack { get; set; }
        public List<float> Data { get; set; }
    }
}
