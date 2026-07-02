using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class AttDepartmentSchedule 
    {
        public string TimeIntervalID { get; set; }
        public int Department { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }
}
