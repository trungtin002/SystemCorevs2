using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class EmpolyeeSchedule
    {
        public string EmpCode { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string TimeIntervalId { get; set; }
    }
}
