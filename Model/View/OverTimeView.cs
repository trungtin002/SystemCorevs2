using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class OverTimeView1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string DeName { get; set; }
        public string Reason { get; set; }
        public string Type { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime Date { get; set; }
        public double SumTime { get; set; }
        public int SumPersonal { get; set; }
        public bool Approval1 { get; set; }
        public bool Approval2 { get; set; }
        public bool Approval3 { get; set; }
    }
    public class OverTimeView2
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public long DeID { get; set; }
        public string DeName { get; set; }
        public string Type { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }
        public DateTime Date1 { get; set; }
        public DateTime Date2 { get; set; }
        public double Time { get; set; }
        public bool Approval1 { get; set; }
        public bool Approval2 { get; set; }
        public bool Approval3 { get; set; }
    }
    public class OverTimeView3
    {
        public string PerID { get; set; }
        public string PerName { get; set; }
        public long DeID { get; set; }
        public string DeName { get; set; }
        public double SumTime { get; set; }
    }
    public class OverTimeViewGroup
    {
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string DeName { get; set; }
        public DateTime Day { get; set; }
    }


    public class FullOverTime
    {
        public OverTime item { get; set; }
        public List<DetailOT> detail { get; set; }
        public FullOverTime(OverTime fitem, List<DetailOT> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullOverTime()
        {
            item = null;
            detail = null;
        }
        public FullOverTime GetDetail(long id)
        {
            var full = new FullOverTime();
            var fitem = new OverTimeDao().ViewDetail(id);
            var fdetail = new DetailOTDao().ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }
    }
    public class FullOverTime2
    {
        public string Type { get; set; }
        public string Reason { get; set; }
        public DateTime date { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        public List<string> PerID { get; set; }
    }

}
