using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class PersonalCalendar
    {
        public long ID { get; set; }
        public int Type { get; set; }
        public string Reason { get; set; }
        public string User { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
    }
}
