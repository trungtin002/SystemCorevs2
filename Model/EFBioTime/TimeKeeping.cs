using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class TimeKeeping
    {
        public string Id { get; set; }
        public DateTime WorkDay { get; set; }
        public string CheckIn { get; set; }
        public string CheckOut { get; set; }
        public string Shift {  get; set; }
        public string TotalOT { get; set; }
        public string TotalOTT { get; set; }

       
    }
}
