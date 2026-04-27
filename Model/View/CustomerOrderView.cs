using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class CustomerOrderIndex
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Reason { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Approval1 { get; set; }
        public string Status { get; set; }
        public string CustomerName { get; set; }

    }
    public class COtoDOView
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

    public class FullCO
    {
        public CustomerOrder item { get; set; }
        public List<DetailCO> detail { get; set; }
        public FullCO(CustomerOrder fitem, List<DetailCO> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullCO()
        {
            item = null;
            detail = null;
        }
        public FullCO GetDetail(long id)
        {
            var full = new FullCO();
            var dao1 = new CustomerOrderDao();
            var dao2 = new DetailCODao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);
            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }



}
