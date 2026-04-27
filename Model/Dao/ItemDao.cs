using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

using PagedList;
using Model.View;
namespace Model.Dao
{
    public class ItemDao
    {
        DataAccess db = null;
        public ItemDao()
        {
            db = new DataAccess();
        }
        public IEnumerable<string> GetListGroupID(List<string> listitem)
        {
            return db.Items.Where(x => x.Status == true && listitem.Contains(x.ID)).Select(x => x.Type2);
        }
        public IEnumerable<ItemView1> ListNameMold()
        {
            var model = (from a in db.Items
                         where a.Status && (a.Type2 == "T00" || a.Type2 == "T99")
                         orderby a.Name
                         select new ItemView1
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public IEnumerable<Item> ListAll()
        {
            return null;
        }
        //public List<ItemMinMax> GetListItemMinMax(List<string> listItemID)
        //{
        //    var model = (from a in db.Items
        //                 where listItemID.Contains(a.ID)
        //                 select new ItemMinMax
        //                 {
        //                     ItemID = a.ID,
        //                     Min = a.Min,
        //                     Max = a.Max,
        //                 });
        //    return model.ToList();
        //}
        public string GetLastIDByType(string type)
        {
            return db.Items.Where(x => x.ID.StartsWith(type)).OrderByDescending(x => x.ID).FirstOrDefault().ID;
        }
        public string GetUMdefault(string itemid)
        {
            try
            {
                return db.Items.Find(itemid).UM;
            }
            catch { return "error"; }
        }
        public bool Insert(Item item)
        {
            try
            {
                item.Status = true;
                db.Items.Add(item);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public string Insert2(Item item)
        {
            try
            {
                item.Status = true;
                db.Items.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch
            {
                return "newnotok";
            }
        }

        //public bool Update(Item item)
        //{
        //    try
        //    {
        //        var cate = db.Items.Find(item.ID);
        //        cate.Name = item.Name;
        //        cate.Type = item.Type;
        //        cate.Min = item.Min;
        //        cate.Max = item.Max;
        //        cate.LeadTime = item.LeadTime;
        //        cate.MOQ = item.MOQ;
        //        cate.Img = item.Img;
        //        cate.Note = item.Note;
        //        cate.ProductCode = item.ProductCode;
        //        cate.UM = item.UM;
        //        cate.Type2 = item.Type2;
        //        //cate.Status = item.Status;
        //        cate.ID2 = item.ID2;
        //        cate.Name2 = item.Name2;
        //        cate.Name3 = item.Name3;
        //        cate.Resource = item.Resource;
        //        cate.ModifyBy = item.ModifyBy;
        //        cate.ModifyDate = item.ModifyDate;
        //        cate.QtyInLot1 = item.QtyInLot1;
        //        cate.QtyInLot2 = item.QtyInLot2;
        //        cate.Uf_Color = item.Uf_Color;
        //        cate.Uf_Thickness1 = item.Uf_Thickness1;
        //        cate.Uf_Thickness2 = item.Uf_Thickness2;
        //        cate.Uf_Thickness3 = item.Uf_Thickness3;
        //        cate.Uf_Thickness4 = item.Uf_Thickness4;
        //        cate.Uf_ThicknessUnit = item.Uf_ThicknessUnit;
        //        cate.Uf_CoverageArea = item.Uf_CoverageArea;
        //        cate.Uf_CoverageAreaUnit = item.Uf_CoverageAreaUnit;
        //        cate.Uf_Mold = item.Uf_Mold;
        //        cate.Uf_ProcessNum = item.Uf_ProcessNum;
        //        cate.Uf_RunnerWeight = item.Uf_RunnerWeight;
        //        cate.Uf_Size = item.Uf_Size;
        //        cate.unit_weight = item.unit_weight;
        //        cate.weight_units = item.weight_units;
        //        cate.TaskTime = item.TaskTime;
        //        cate.QCTime = item.QCTime;
        //        cate.Uf_EdgeProtectorPerPallet = item.Uf_EdgeProtectorPerPallet;
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }

        //}
        public string UpdateLinkProjecttoItem(string idpro, string iditem)
        {
            string thongbao = "";
            try
            {
                var cate = db.Items.Find(iditem);
                cate.Uf_ProjectNum = idpro;
                db.SaveChanges();
                thongbao = "Cập nhật thành công";
            }
            catch
            {
                thongbao = "error";
            }
            return thongbao;
        }
        //public bool UpdateInfoQC(Item item)
        //{
        //    try
        //    {
        //        var cate = db.Items.Find(item.ID);
        //        cate.QCTime = item.QCTime;
        //        cate.QtyInLot1 = item.QtyInLot1;
        //        cate.QtyInLot2 = item.QtyInLot2;
        //        cate.Img = item.Img;
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }

        //}
        public void UpdateHistory(string iditem, string his)
        {
            try
            {
                var cate = db.Items.Find(iditem);
                cate.History = his;
                db.SaveChanges();
            }
            catch { }
        }
        public void DisableItem(string iditem, string reason)
        {
            try
            {
                var cate = db.Items.Find(iditem);
                cate.Status = false;
                cate.History = cate.History + ";" + reason;
                db.SaveChanges();
            }
            catch { }
        }
        public void EnableItem(string iditem, string reason)
        {
            try
            {
                var cate = db.Items.Find(iditem);
                cate.Status = true;
                cate.History = cate.History + ";" + reason;
                db.SaveChanges();
            }
            catch { }
        }
        public void UpdateModifyF(string iditem)
        {
            try
            {
                var cate = db.Items.Find(iditem);
                cate.ModifyDateF = DateTime.Now;
                db.SaveChanges();
            }
            catch { }
        }
        public bool CheckID(string iditem)
        {
            try
            {
                var cate = db.Items.Find(iditem).ID.Length;
                return true;
            }
            catch { return false; }
        }
        public string GetImg(string iditem)
        {
            try
            {
                return db.Items.Find(iditem).Img;
            }
            catch { return null; }
        }
        public double GetQtyInSlot(string iditem)
        {
            try
            {
                return db.Items.Find(iditem).QtyInLot1.Value;
            }
            catch { return 1; }
        }
        public double GetQtyInBox(string iditem)
        {
            try
            {
                return db.Items.Find(iditem).QtyInLot2.Value;
            }
            catch { return 1; }
        }
        public string GetStatus(string iditem)
        {
            try
            {
                return db.Items.Find(iditem).Status.ToString();
            }
            catch { return null; }
        }

        public Item ViewDetail(string id)
        {
            try
            {
                return db.Items.Find(id);
            }
            catch
            {
                return null;
            }
        }
        public string GetName(string id)
        {
            try
            {
                return db.Items.Find(id).Name;
            }
            catch
            {
                return null;
            }
        }
        public IEnumerable<ItemView1> ListItem()
        {
            var model = (from a in db.Items
                         orderby a.Name
                         select new ItemView1
                         {
                             ID = a.ID,
                             Name = a.Name + "-" + a.UM,
                         });

            return model.ToList();
        }
        //public IEnumerable<Item> ListAll()
        //{
        //    return db.Items.ToList();
        //}
        public IEnumerable<Dropdownlist2> ListNameProduct()
        {
            var model = (from a in db.Items
                         join g in db.ItemGroups
                        on a.Type2 equals g.ID
                         where a.Status == true && (a.Type == "T")
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListNameAll()
        {
            var model = (from a in db.Items
                         join g in db.ItemGroups
                        on a.Type2 equals g.ID
                         where a.Status == true
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListNameWithType2(string type2)
        {
            var model = (from a in db.Items
                         where a.Status == true && (a.Type2 == type2)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListNameWithType2(List<string> dstype2)
        {
            var model = (from a in db.Items
                         where a.Status == true && dstype2.Contains(a.Type2)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListName(List<string> dsitemid)
        {
            var model = (from a in db.Items
                         where dsitemid.Contains(a.ID)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListItemType(string type)
        {
            var model = (from a in db.Items
                         where a.Status == true && (a.Type == type)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name,
                         });
            return model.ToList();
        }
        //public IEnumerable<ItemIndex> ViewListPage(string searchString, int page, int pageSize)
        //{

        //    var model = (from a in db.Items
        //                 join t in db.ItemTypes
        //                 on a.Type equals t.ID
        //                 join g in db.ItemGroups
        //                 on a.Type2 equals g.ID
        //                 orderby a.CreateDate descending
        //                 select new ItemIndex
        //                 {
        //                     ItemId = a.ID,
        //                     ItemId2 = a.ID2,
        //                     ItemName = a.Name,
        //                     UnitId = a.UM,
        //                     Type2 = t.Name,
        //                     Group = g.Name,
        //                     Status = a.Status.ToString(),
        //                     Img = a.Img,
        //                     Note = a.Note,
        //                     CreateBy = a.CreateBy,
        //                     CreateDate = a.CreateDate,
        //                 }); ;
        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.ItemId.Contains(searchString) || x.ItemId2.Contains(searchString) || x.ItemName.Contains(searchString));
        //    }
        //    return model.ToPagedList(page, pageSize);

        //}
        public IEnumerable<ItemIndexDoc> ViewListPageDoc(string searchString, string loaigroup, int page, int pageSize)
        {

            var model = (from a in db.Items
                         join g in db.ItemGroups
                         on a.Type2 equals g.ID
                         orderby a.CreateDate descending
                         select new ItemIndexDoc
                         {
                             ItemId = a.ID,
                             ItemName = a.Name,
                             Type2 = a.Type2,
                             Group = g.Name,
                             Status = a.Status.ToString(),
                             Img = a.Img,
                             ItemId2 = a.ID2,
                             ItemName2 = a.Name2,
                             SLDoc = 0,

                         });
            if (!string.IsNullOrEmpty(loaigroup))
            {
                model = model.Where(x => x.Type2 == loaigroup);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ItemId.Contains(searchString) || x.ItemName.Contains(searchString) || x.ItemId2.Contains(searchString) || x.ItemName2.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<Item> Search(string name)
        {
            return db.Items.Where(x => x.ID.Contains(name) || x.Name.Contains(name)).Take(50);
        }
        public IEnumerable<Dropdownlist6> FindNameByProductCode(string name, string code)
        {
            var model = (from a in db.Items
                         where (a.ID.Contains(name) || a.Name.Contains(name)) && a.ProductCode == code
                         orderby a.ID descending
                         select new Dropdownlist6
                         {
                             ItemId = a.ID,
                             ItemName = a.Name,
                             UnitId = a.UM,
                         }).Take(100);
            return model.ToList();
        }
        public IEnumerable<Dropdownlist6> FindName(string name)
        {
            var model = (from a in db.Items
                         where a.Status == true && (a.ID.Contains(name) || a.Name.Contains(name))
                         orderby a.ID descending
                         select new Dropdownlist6
                         {
                             ItemId = a.ID,
                             ItemName = a.Name,
                             UnitId = a.UM,
                         }).Take(100);
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> FindFullName(string name)
        {

            var model = (from a in db.Items
                         join g in db.ItemGroups
                         on a.Type2 equals g.ID
                         where a.Status == true && (a.ID.Contains(name) || a.Name.Contains(name) || a.ID2.Contains(name) || a.Name2.Contains(name))
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();

        }
        //public IEnumerable<ProductBase1> FindProduct(string searchstring)
        //{
        //    var model = (from a in db.Items
        //                 join g in db.ItemGroups
        //                 on a.Type2 equals g.ID
        //                 where a.Status == true && a.Type == "T" && (a.ID.Contains(searchstring) || a.Name.Contains(searchstring) || a.ID2.Contains(searchstring) || a.Name2.Contains(searchstring) || g.Name.Contains(searchstring))
        //                 select new ProductBase1
        //                 {
        //                     ProductID = a.ID,
        //                     ProductName = a.Name,
        //                     ProductID2 = a.ID2,
        //                     ProductName2 = a.Name2,
        //                     ProductImg = a.Img,
        //                     ProductGroup = g.Name,
        //                 });
        //    return model.ToList();

        //}
        public Item GetID2(string iditem)
        {
            try
            {
                return db.Items.Find(iditem);
            }
            catch { return null; }
        }

        public List<ProductView2> GetBaseInfo(List<string> list)
        {
            var model = (from i in db.Items
                         join g in db.ItemGroups
                        on i.Type2 equals g.ID
                         where list.Contains(i.ID)
                         select new ProductView2
                         {
                             ID = i.ID,
                             Group = g.Name,
                             Name = i.Name,
                             Img = i.Img,
                         });
            return model.ToList();
        }

    }
}
