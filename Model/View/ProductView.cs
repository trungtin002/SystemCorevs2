using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ProductView1
    {
        public string ID { get; set; }
        public string Code1 { get; set; }
        public string Code2 { get; set; }
        public string TypeName { get; set; }
        public int TypeID { get; set; }
        public string Name { get; set; }
    }
    public class ProductView2
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string Group { get; set; }
    }
    public class Product2
    {
        public string ID { get; set; }
        public int IDType { get; set; }
    }
    public class Product3
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
    }
    public class ProductPro
    {
        public string Code1 { get; set; }
        public string Code2 { get; set; }
        public string IDCus { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public List<Product2> Listitem { get; set; }
        public ProductPro(string code1, string code2, string idCus, string name, string note, List<Product2> listitem)
        {
            Code1 = code1;
            Code2 = code2;
            IDCus = idCus;
            Name = name;
            Note = note;
            Listitem = listitem;
        }
        public ProductPro()
        {
            Code1 = null;
            Code2 = null;
            IDCus = null;
            Name = null;
            Note = null;
            Listitem = null;
        }
        //public FullPTB GetDetail(long id)
        //{
        //    var full = new FullPTB();
        //    var dao1 = new ProposalToBuyDao();
        //    var dao2 = new DetailPTBDao();

        //    var fitem = dao1.ViewDetail(id);
        //    var fdetail = dao2.ListID(id);

        //    full.item = fitem;
        //    full.item.ID = id;
        //    full.detail = fdetail;
        //    var dao3 = new List<Model.View.Vendor3>();

        //    foreach (var item in fdetail)
        //    {
        //        var temp = new ItemPriceDao().FindVendor(item.ItemID);
        //        foreach (var it in temp)
        //        {
        //            dao3.Add(it);
        //        }
        //    }
        //    full.listvendor = dao3;
        //    return full;
        //}

    }

}
