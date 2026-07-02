using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class TimeInterval
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string InTime { get; set; }
        public int Duration { get; set; }
    }
}
