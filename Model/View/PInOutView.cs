using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class PInOut1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string Image1 { get; set; }
        public string Image2 { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string PerName { get; set; }
        public string PerID { get; set; }
        public string DepName { get; set; }
        public string Reason { get; set; }
        public bool Approval { get; set; }
        public int Type2 { get; set; }

    }
    public class PInOut2
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string PerID { get; set; }
        public DateTime Date { get; set; }
        public string Time1 { get; set; }
        public string Time2 { get; set; }
        public int Type1 { get; set; }
        public int Type2 { get; set; }
        public bool Goods { get; set; }
        public string GName { get; set; }
        public string GNote { get; set; }
        public string GImage { get; set; }
        public int GType { get; set; }
        public string Reason { get; set; }
        public bool Approval { get; set; }
        public string ApprovalName { get; set; }
        public string ApprovalImage { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public string Note { get; set; }
        public DateTime? GDate { get; set; }
        public PInOut2(PInOut item)
        {
            ID = item.ID;
            CreateBy = item.CreateBy;
            CreateDate = DateTime.Now;
            GImage = item.GImage;
            GName = item.GName;
            GNote = item.GNote;
            Goods = item.Goods;
            GType = item.GType;
            PerID = item.PerID;
            Reason = item.Reason;
            Type1 = item.Type1;
            Type2 = item.Type2;
            Approval = item.Approval;
            Date = Convert.ToDateTime(item.TimeFrom.ToString("MM/dd/yyyy"));
            Time1 = item.TimeFrom.ToString("HH:mm");
            Time2 = item.TimeTo.ToString("HH:mm");
            ApprovalTime = item.ApprovalTime;
            ApprovalName = item.ApprovalName;
            Note = item.Note;
            GDate = item.GDate;

            if (Approval==true && ApprovalName.Length > 4) { ApprovalImage = new UserDao().GetImage(ApprovalName); }
        }
        public PInOut2() { }
        
    }

    public class PInOut3
    {
        public long ID { get; set; }
        public string Image1 { get; set; }
        public string Image2 { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string PerName { get; set; }
        public string PerID { get; set; }
        public string PerTAG { get; set; }
        public string DepName { get; set; }
        public string Reason { get; set; }
        public bool Goods { get; set; }
        public string GName { get; set; }
        public string GNote { get; set; }
        public List<DePInOut1> detail{ get; set; }  
    }
    public class DePInOut1
    {
        public int Type { get; set; }
        public DateTime Time { get; set; }
        public string BV { get; set; }
    }
}
