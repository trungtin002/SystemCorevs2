using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{

    public class BOMIndex
    {
        public long ID { get; set; }
        public string IDItem { get; set; }
        public string ItemName { get; set; }
        public string Machine { get; set; }
        public string TypeName { get; set; }
        public string ModifyName { get; set; }
        public string Note { get; set; }
        public DateTime ModifyDate { get; set; }
        public string Oper { get; set; }
        public bool Approved { get; set; }
    }
    public class FullBOM
    {
        public BOMItem item { get; set; }
        public List<BOMItemDetail> detail { get; set; }
        public FullBOM(BOMItem fitem, List<BOMItemDetail> fdetail)
        {
            item = fitem;
            detail = fdetail;
        }
        public FullBOM()
        {
            item = null;
            detail = null;
        }
        public FullBOM GetDetail(long id)
        {
            var full = new FullBOM();
            var dao1 = new BOMItemDao();
            var dao2 = new BOMItemDetailDao();

            var fitem = dao1.ViewDetail(id);
            var fdetail = dao2.ListID(id);

            full.item = fitem;
            full.item.ID = id;
            full.detail = fdetail;
            return full;
        }

    }
  
}
