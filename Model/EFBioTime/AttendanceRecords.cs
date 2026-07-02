using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class AttendanceRecords
    {
        public int Id { get; set; }
        public string EmpCode { get; set; }
        public DateTime? DateWork { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public TimeSpan? TotalOT { get; set; }
        public DateTime? DateExport { get; set; }
    }
}
