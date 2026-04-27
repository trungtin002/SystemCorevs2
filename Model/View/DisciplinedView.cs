using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class DisciplinedView1
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string Depname { get; set; }
        public string Decision { get; set; }
        public DateTime ViolationDate { get; set; }

    }
    public class DisciplinedView2
    {
        public long GroupID { get; set; }
        public string PerID { get; set; }
        public string Decision { get; set; }

    }

}
