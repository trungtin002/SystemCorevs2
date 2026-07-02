using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class GroupSchedule
    {
        public string GroupID {  get; set; }
        public string ShiftID { get; set; }
        public string TimeIntervalID {  get; set; }
        public string StartDate {  get; set; }
        public string EndDate { get; set; }
    }
}
