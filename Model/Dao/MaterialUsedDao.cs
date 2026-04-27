using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;

namespace Model.Dao
{
    public class MaterialUsedDao
    {
        DataAccess db = null;
        public MaterialUsedDao()
        {
            db = new DataAccess();
        }
        public long Insert(MaterialUsed item)
        {
            item.CreateDate = DateTime.Today;
            db.MaterialUseds.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public MaterialUsed ViewDetail(long id)
        {
            try
            {
                return db.MaterialUseds.Find(id);
            }
            catch { return null; }
        }
        public List<MaterialUsed> ListDetail(string type, string id)
        {
            try
            {
                return db.MaterialUseds.Where(x=>x.LinkType==type && x.LinkID==id).ToList();
            }
            catch { return null; }
        }
        public List<MaterialUsed> ListDetail2(string type, string id2)
        {
            try
            {
                return db.MaterialUseds.Where(x => x.LinkType == type && x.LinkID2 == id2).ToList();
            }
            catch { return null; }
        }
        public List<MaterialUsed> ListDetail(List<string> perid, DateTime d1,DateTime d2)
        {
            try
            {
                return db.MaterialUseds.Where(x => x.CreateDate>=d1 && x.CreateDate<=d2 && perid.Contains(x.CreateBy)).ToList();
            }
            catch { return null; }
        }
        public bool UpdateBase(MaterialUsed item)
        {
            try
            {
                var cate = db.MaterialUseds.Find(item.ID);
                cate.Qty = item.Qty;
                cate.Note = item.Note;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Disabled(long id)
        {
            try
            {
                var cate = db.MaterialUseds.Find(id);
                cate.Status = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        //public decimal? GetItemCost(string ids, int? no)
        //{
        //    try
        //    {
        //        if (no == null)
        //        { return null; }
        //        else
        //        {
        //            long id = Convert.ToInt64(ids);
        //            var cate = db.MaterialUseds.Find(id, no);
        //            return cate.Price;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return null;
        //    }
        //}
        //public bool UpdateCost(long id, int No, string linktype, string cost1, string cost2)
        //{
        //    try
        //    {
        //        var cate = db.MaterialUseds.Find(id, No);
        //        cate.LinkType1 = linktype;
        //        cate.ID01 = cost1;
        //        cate.ID02 = cost2;
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}
       
    }
}
