using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class PurchaseOrderIndex
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Reason { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Approval1 { get; set; }
        public string Status { get; set; }
        public string VendorName { get; set; }
        public string ERPID { get; set; }
        public bool ERPCheckAvailble { get; set; }
        public string History { get; set; }
        public int SLPOLine { get; set; }
        public int SLPOLineERP { get; set; }
    }
    public class POtoGRNView
    {
        public long POID { get; set; }
        public int POLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double QtyPOLine { get; set; }
        public double QtyGRNLine { get; set; }
        public List<Dropdownlist5> listGRN { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string VendorID { get; set; }
    }

    public class FullPO
    {
        public PurchaseOrder item { get; set; }
        public List<DetailPO> detail { get; set; }
        public FullPO(PurchaseOrder fitem, List<DetailPO> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullPO()
        {
            item = null;
            detail = null;
        }
        public FullPO GetDetail(long id)
        {
            var full = new FullPO();
            var dao1 = new PurchaseOrderDao();
            var dao2 = new DetailPODao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }



}
