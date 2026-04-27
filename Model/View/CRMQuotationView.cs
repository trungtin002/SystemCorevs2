using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class CRMQuotation1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
        public string Note { get; set; }
        public string ImageOwner { get; set; }
        public DateTime? FinishDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PIC { get; set; }
        public long IDCus { get; set; }
        public string CusName { get; set; }
        public int Count1 { get; set; }
        public int Count2 { get; set; }
        public DateTime? Doper1 { get; set; }
        public bool Foper1 { get; set; }
        public bool Warning { get; set; }
    }
    public class CRMQuoReport4
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }       
        public DateTime? FinishDate { get; set; }
        public DateTime? FinishAccountDate { get; set; }
        public DateTime? StartDatePlan { get; set; }
        public DateTime? EndDatePlan { get; set; }
        public long IDCus { get; set; }
        public string CusName { get; set; }
        public int? OpMold { get; set; }
        public int? OpCF { get; set; }
        public int? OpResin { get; set; }
        public int? OpPaint { get; set; }
        public int? OpPlat { get; set; }
        public int? OpPrint { get; set; }
        public int? OpAssem { get; set; }
        public int? OpCompo { get; set; }
        public int? OpPack { get; set; }
        public int? OpInsp { get; set; }
        public bool? OpTest { get; set; }
        public string OpTran { get; set; }
        public string ReasonStatus { get; set; }
    }
    public class CRMQuotation2
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
        public int Process0 { get; set; }
        public DateTime? Deadline0 { get; set; }
        public DateTime? FinishDate0 { get; set; }
        public string Note0 { get; set; }
        public string Idea0 { get; set; }
        public int Quantity0 { get; set; }
        public string Owner0 { get; set; }
    }
    public class CRMQuotationFile1
    {
        public long ID { get; set; }
        public long IDQuo { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string FileEncrypt { get; set; }
        public string Version { get; set; }
        public string QuoName { get; set; }
        public string CusName { get; set; }
        public bool quyenxem { get; set; }
        public bool quyensua { get; set; }
    }

    public class FullRFQ
    {
        public CRMQuotation item { get; set; }
        public List<DetailRFQ> detail { get; set; }
        public FullRFQ(CRMQuotation fitem, List<DetailRFQ> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullRFQ()
        {
            item = null;
            detail = null;
        }
        public FullRFQ GetDetail(long id)
        {
            var full = new FullRFQ();
            var fitem = new CRMQuotationDao().ViewDetail(id);
            var fdetail = new DetailRFQDao().ListQuotation(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;

            return full;
        }


    }
    public class FullRFQ4
    {
        public CRMQuotationP item { get; set; }
        public List<CRMQuotationDetail> detail { get; set; }
        //public List<Task> ltask { get; set; }
        public FullRFQ4(CRMQuotationP fitem, List<CRMQuotationDetail> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullRFQ4()
        {
            item = null;
            detail = null;
        }
        public FullRFQ4 GetDetail(long id)
        {
            var full = new FullRFQ4();
            var fitem = new CRMQuotationPDao().ViewDetail(id);
            var fdetail = new CRMQuotationDetailDao().ListQuotation(id);
            //var Ltask = new List<Task>();
            //foreach(var item in fdetail)
            //{
            //    if(item.IdTask != null)
            //    {
            //        var task = new TaskDao().ViewDetail(item.IdTask.Value);
            //        Ltask.Add(task);
            //    }                    
            //}    
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            //full.ltask = Ltask;

            return full;
        }


    }
    public class FullRFQ2
    {
        public CRMQuotation item { get; set; }
        public List<DetailRFQ> detail { get; set; }
        public List<TaskView1> task { get; set; }
        public FullRFQ2(CRMQuotation fitem, List<DetailRFQ> fdetail, List<TaskView1> ftask)
        {
            item = fitem;
            detail = fdetail;
            task = ftask;
        }
        public FullRFQ2()
        {
            item = null;
            detail = null;
            task = null;
        }
        public FullRFQ2 GetDetail(long id)
        {
            var full = new FullRFQ2();
            var fitem = new CRMQuotationDao().ViewDetail(id);
            var fdetail = new DetailRFQDao().ListQuotation(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            var dao3 = new List<TaskView1>();      

            foreach (var item in fdetail)
            {
                var task2 = new TaskDao().ListLinkType1("DRFQ",item.ID);
                task2.ImageO = new UserDao().GetImage(task2.Owner);
                task2.ImageC = new UserDao().GetImage(task2.CreateBy);
                dao3.Add(task2);
            }
            full.task = dao3;
            return full;
        }


    }

}

