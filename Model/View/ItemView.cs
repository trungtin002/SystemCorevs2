using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ItemIndex
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string UnitId { get; set; }
        public string Type2 { get; set; }
        public string Group { get; set; }
        public string Status { get; set; }
        public string Img { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class ItemTechDocIndex
    {
        public long ID { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string WCID { get; set; }
        public string Type { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Files { get; set; }
        public string PathEncrypt { get; set; }
        public string Name { get; set; }
        public bool quyensua { get; set; }
    }
    public class ItemImageIndex
    {
        public long ID { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string Type { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Files { get; set; }
        public string Name { get; set; }
    }
    public class ListItemCheck
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
        public string Img { get; set; }
        public string Unit { get; set; }
    }
    public class BOMItemView1
    {
        public double Quantity { get; set; }
        public string ItemName { get; set; }
        public string Type { get; set; }
    }
    public class ItemView1
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string GroupItem { get; set; }
        public string NameItem { get; set; }
        public string ID2 { get; set; }
    }
    public class ItemPrice1
    {
        public string ItemID { get; set; }
        public string VendorID { get; set; }
        public string ItemName { get; set; }
        public string VendorName { get; set; }
        public decimal Price { get; set; }
    }
    public class ItemPriceKH1
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string CusName { get; set; }
        public string IDDocument { get; set; }
        public decimal Price { get; set; }
        public DateTime EffectiveDate { get; set; }
    }
 
    public class ItemPrice2
    {
        public string IDItem { get; set; }
        public string MaterialName { get; set; }
        public string VendorName { get; set; }
        public decimal? Price { get; set; }
        public DateTime? ImportDate { get; set; }
    }
    public class ItemRequest1
    {
        public long ID { get; set; }
        public string ItemCode { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string Type { get; set; }
        public int Status { get; set; }
        public string CreateBy { get; set; }
        public string EditBy { get; set; }
        public string Group { get; set; }
        public string Owner { get; set; }
    }




}
