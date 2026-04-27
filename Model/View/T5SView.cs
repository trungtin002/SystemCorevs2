using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class T5SView1
    {
        public long ID { get; set; }
        public string PIC { get; set; }
        public string PICImage { get; set; }
        public string CreateBy { get; set; }
        public string CreateImage { get; set; }
        public string ZoneName { get; set; }
        public string AreaName { get; set; }
        public string DefectName { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? Deadline { get; set; }
        public bool Soluted { get; set; }
        public bool Fixed { get; set; }
        public bool Checked { get; set; }
        public bool Status { get; set; }
    }
    public class T5SView2
    {
        public long ID { get; set; }
        public string Image1 { get; set; }
        public string Image2 { get; set; }
        public string ZoneName { get; set; }
        public string AreaName { get; set; }
        public string DefectName { get; set; }
        public string Solution { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? Deadline { get; set; }
        public int Progress { get; set; }
        public bool Type1 { get; set; }
        public bool Type2 { get; set; }
        public bool Type3 { get; set; }
        public bool Type4 { get; set; }
    }
    public class T5SReportItem1
    {
        public string Time { get; set; }
        public string ZoneName { get; set; }
        public int CDefect { get; set; }
        public int CChecked { get; set; }
        public double? Point { get; set; }
    }
    public class T5SReport1
    {
        public List<T5SReportItem1> item { get; set; }
    }
  



}

