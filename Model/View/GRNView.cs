using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class GRNIndex
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Reason { get; set; }
        public DateTime ShipDate { get; set; }
        public string VendorName { get; set; }
        public int SumCost { get; set; }
        public bool Status { get; set; }
        public string ERPID { get; set; }
        public bool ERPCheckAvailble { get; set; }
        public string History { get; set; }
        public string Stat { get; set; }
        public int SLLine { get; set; }
        public int SLLineERP { get; set; }

    }
    public class GRNToWHView
    {
        public long GRNID { get; set; }
        public int GRNLine { get; set; }
        public string VendorID { get; set; }
        public string VendorName { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public double QtyShip { get; set; }
        public double QtyReceived { get; set; }
        public DateTime ShipDate { get; set; }
        public string Status { get; set; }
        public string CreateBy { get; set; }
        public string Note { get; set; }

    }
    public class FullGRN
    {
        public GRN item { get; set; }
        public List<DetailGRN> detail { get; set; }
        public FullGRN(GRN fitem, List<DetailGRN> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullGRN()
        {
            item = null;
            detail = null;
        }
        public FullGRN GetDetail(long id)
        {
            var full = new FullGRN();
            var dao1 = new GRNDao();
            var dao2 = new DetailGRNDao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }



}
