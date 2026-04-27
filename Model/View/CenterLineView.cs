using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class CLIndexHeader
    {
        public long ID { get; set; }
        public string DevName { get; set; }
        public string DevGroup { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public bool Approved1 { get; set; }       
        public bool Approved2 { get; set; }
    }
    public class CLRecord1
    {
        public long ID { get; set; }
        public string DevName { get; set; }
        public string DevGroup { get; set; }
        public long DevID { get; set; }
        public string ItemID { get; set; }
        public string RecordName { get; set; }
        public Double RecordActual { get; set; }
        public string Result { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Note { get; set; }
        public string Unit { get; set; }
        public Double LSL { get; set; }
        public Double Target { get; set; }
        public Double USL { get; set; }
    }





}

