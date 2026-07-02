using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class OverTime
    {
        public int workflowinstance_id { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
        public string employee_id { get; set; }
        public string employee_name { get; set; }
        public string dept_name { get; set; }
    }
}
