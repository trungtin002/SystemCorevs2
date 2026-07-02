using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ProposalToBuyView1
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Type { get; set; }
        public string IDItem { get; set; }
        public string Reason { get; set; }
        public string Department { get; set; }
        public string Sep1 { get; set; }
        public string Sep2 { get; set; }
        public DateTime CreateDate { get; set; }
        public bool HODApproval { get; set; }
        public bool BGDApproval { get; set; }
        public bool BOSSApproval { get; set; }
        public bool BOSSApproval1 { get; set; }
        public bool PDApproval { get; set; }
        public bool Status { get; set; }
        public string nvMH { get; set; }
        public bool Urgent { get; set; }

    }
    public class PRViewStatus2
    {
        public long PRID { get; set; }
        public int PRLine { get; set; }        
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public bool PRApprove { get; set; }
        public double QtyPR { get; set; }
        public string nvMHPIC { get; set; }
        public DateTime PRCreateDate { get; set; }
        public DateTime PRDeadline { get; set; }
        public string PRCreateBy { get; set; }
        public List<POBase1> POinfo { get; set; }
        

    }
    public class ProposalToBuyView2
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string FullName { get; set; }
        public string Department { get; set; }
       public string MaterialName { get; set; }
       public string Unit { get; set; }
       public double Quantity { get; set; }
       public string Note { get; set; }
       public bool Bought { get; set; }
       public bool Imported { get; set; }
       public DateTime? ImportDate { get; set; }
       public bool Recived { get; set; }
       public DateTime LimitedDate { get; set; }
       public DateTime LimitedDate2 { get; set; }
       public DateTime CreateDate { get; set; }
       public string MaterialID { get; set; }
       public string NvMH { get; set; }
    }
    public class ProposalToBuyView3
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string VendorName { get; set; }
        public decimal? Price { get; set; }
        public string MaterialName { get; set; }
        public string ItemID { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public bool Bought { get; set; }
        public bool Imported { get; set; }
        public DateTime? ImportDate { get; set; }
        public bool Recived { get; set; }
        public DateTime? ExpectDate { get; set; }

    }
    public class ProposalToBuyView5
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string MaterialID { get; set; }
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string TypeC { get; set; }
        public string Cost1 { get; set; }
        public string Cost2 { get; set; }
        public Decimal? Price { get; set; }
        

    }
    public class DetailPTB1
    {
        public string CreateBy { get; set; }
        public string MaterialName { get; set; }
    }
    public class soluong
    {
        public int no { get; set; }
    }
    //public class FullPTB
    //{
    //    public ProposalToBuy item { get; set; }
    //    public List<DetailPTB> detail { get; set; }
    //    public List<Vendor3> listvendor { get; set; }
    //    public FullPTB(ProposalToBuy fitem, List<DetailPTB> fdetail, List<Model.View.Vendor3> flistvendor)
    //    {
    //        item = fitem;
    //        detail = fdetail;
    //        listvendor = flistvendor;
    //    }
    //    public FullPTB()
    //    {
    //        item = null;
    //        detail = null;
    //        listvendor = null;
    //    }
    //    public FullPTB GetDetail(long id)
    //    {
    //        var full = new FullPTB();
    //        var dao1 = new ProposalToBuyDao();
    //        var dao2 = new DetailPTBDao();
            
    //        var fitem = dao1.ViewDetail(id);
    //        var fdetail = dao2.ListID(id);
           
    //        full.item = fitem;
    //        full.item.ID = id;
    //        full.detail = fdetail;
    //        var dao3 = new List<Model.View.Vendor3>();
            
    //        foreach(var item in fdetail)
    //        {
    //            var temp = new ItemPriceDao().FindVendor2(item.ItemID);
    //            foreach(var it in temp)
    //            {
    //                dao3.Add(it);
    //            }                
    //        }
    //        full.listvendor = dao3;
    //        return  full;
    //    }
        
    //}
    public class ReportBuy1
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string MaterialName { get; set; }
        public DateTime? ImportDate { get; set; }
        public DateTime LimitedDate { get; set; }
        public string NvMH { get; set; }
    }
    public class ProposalToBuyView4
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string CreateBy { get; set; }
        public string MaterialID { get; set; }
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public string VendorID { get; set; }
        public string VendorName { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public Decimal? Price { get; set; }
        public DateTime LimitedDate { get; set; }
    }
    public class ERPPTB1
    {
        public long PRID { get; set; }
        public long PRLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public Decimal? Price { get; set; }
        public DateTime? PromiseDate { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string VendorID { get; set; }
        public bool Sep1 { get; set; }
        public bool Sep2 { get; set; }
    }
    public class PRtoPOView
    {
        public long PRID { get; set; }
        public int PRLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public Decimal? Price { get; set; }
        public List<Dropdownlist5> listPO { get; set; }
        public int countPO { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string VendorID { get; set; }
        public bool Sep1 { get; set; }
        public bool Sep2 { get; set; }
    }
    //public class DetailPTB3
    //{
    //    public long ID { get; set; }
    //    public int No { get; set; }
    //    public string Reason { get; set; }
    //    public string CreateBy { get; set; }
    //    public DateTime CreateDate { get; set; }
    //    public bool Status { get; set; }
    //    public string MaterialName { get; set; }
    //    public string Unit { get; set; }
    //    public double Quantity { get; set; }
    //    public string Note { get; set; }
    //    public string NoteMH { get; set; }
    //    public string VendorID { get; set; }
    //    public string ItemID { get; set; }
    //    public Decimal? Price { get; set; }
    //    public string NvMH { get; set; }
    //    public IEnumerable<Vendor3> listvendor { get; set; }
    //    public IEnumerable<ItemPrice2> historyprice { get; set; }

    //}
    public class DetailPTBProject
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public Decimal? Price { get; set; }
        public string NvMH { get; set; }
        public bool Approve1 { get; set; }
        public string Approve1N { get; set; }
        public DateTime? Approve1D { get; set; }

        // Bổ sung các trường liên quan đến đơn mua hàng (PO) và giá ước lượng
        public long? POID { get; set; } // Mã đơn mua hàng (PO ID)
        public int? POLine { get; set; } // Dòng của đơn mua hàng (PO Line)
        public Decimal? EstimatePrice { get; set; } // Giá ước lượng (Estimate Price)
        public Decimal? PricePO { get; set; } // Giá của đơn mua hàng (Price PO)
    }

}
