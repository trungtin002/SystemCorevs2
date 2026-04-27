using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ResignationView1
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string Depname { get; set; }
        public string Position { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime SignDate1 { get; set; }
        public DateTime SignDate4 { get; set; }

    }

}
