using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using Model.Code;

namespace Model.Dao
{
    public class BOMItemDao
    {
        DataAccess db = null;
        public BOMItemDao()
        {
            db = new DataAccess();
        }
        public long Insert(BOMItem item, string user)
        {
            item.ModifyBy = user;
            item.ModifyDate = DateTime.Now;
            item.Approved = false;
            db.BOMItems.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public BOMItem ViewDetail(long id)
        {
            return db.BOMItems.Find(id);
        }
        public IEnumerable<BOMItem> ListBomJob(string jobid)
        {
            return db.BOMItems.Where(x => x.Note == jobid && x.TypeName == "J").ToList();
        }
        public bool Delete(long id)
        {
            try
            {
                var cate = db.BOMItems.Find(id);
                db.BOMItems.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Approved(long id, string userName)
        {
            try
            {
                var cate = db.BOMItems.Find(id);
                cate.Approved = !cate.Approved;
                cate.ApprovePer = userName;
                cate.ApproveDate = DateTime.Today;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public long CopyBomToJob(long idbom, string jobid, string user)
        {
            try
            {
                var bom = db.BOMItems.Find(idbom);
                BOMItem job = new BOMItem();
                job.IDMachine = bom.IDMachine;
                job.IDItem = bom.IDItem;
                job.LabourHour = bom.LabourHour;
                job.MachineHour = bom.MachineHour;
                job.Note = jobid;
                job.TypeName = "J";
                job.Yield = bom.Yield;
                job.Oper = bom.Oper;
                job.ModifyBy = user;
                job.ModifyDate = DateTime.Now;
                db.BOMItems.Add(job);
                db.SaveChanges();
                return job.ID;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public long CheckID(string mavt, string line)
        {
            try
            {
                return db.BOMItems.Where(x => x.IDItem == mavt && x.IDMachine == line && x.TypeName == "chuan").FirstOrDefault().ID;
            }
            catch
            { return 0; }
        }
        public long CheckJobBOM(string jobid, string oper)
        {
            try
            {
                return db.BOMItems.Where(x => x.Note == jobid && x.Oper == oper && x.TypeName == "J").FirstOrDefault().ID;
            }
            catch
            { return 0; }
        }
        public long CheckJobBOM(string jobid)
        {
            try
            {
                return db.BOMItems.Where(x => x.Note == jobid && x.TypeName == "J").FirstOrDefault().ID;
            }
            catch
            { return 0; }
        }
        public IEnumerable<Dropdownlist5> CheckBOM(string itemid, string wcid, string oper)
        {
            var model = (from a in db.BOMItems
                         where a.IDItem == itemid && a.IDMachine == wcid && a.Oper == oper && a.TypeName != "J" && a.TypeName != "C"
                         orderby a.TypeName descending
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.TypeName + " - " + a.Note,
                         });
            return model.ToList();
        }
        public bool Update(BOMItem item, string user)
        {
            try
            {
                var cate = db.BOMItems.Find(item.ID);
                cate.IDMachine = item.IDMachine;
                cate.LabourHour = item.LabourHour;
                cate.MachineHour = item.MachineHour;
                cate.Note = item.Note;
                cate.TypeName = item.TypeName;
                cate.Yield = item.Yield;
                cate.ModifyBy = user;
                cate.ModifyDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        //public IEnumerable<BOMIndex> ListAllPaging(string searchString, string type, int page, int pageSize)
        //{
        //    var model = (from a in db.BOMItems
        //                 join b in db.Items
        //                    on a.IDItem equals b.ID
        //                 orderby a.ID descending

        //                 select new BOMIndex
        //                 {
        //                     ID = a.ID,
        //                     ItemName = b.Name,
        //                     IDItem = a.IDItem,
        //                     Machine = a.IDMachine,
        //                     ModifyDate = a.ModifyDate,
        //                     ModifyName = a.ModifyBy,
        //                     TypeName = a.TypeName,
        //                     Note = a.Note,
        //                     Oper = a.Oper,
        //                     Approved = a.Approved,
        //                 });
        //    if (!string.IsNullOrEmpty(type))
        //    {
        //        model = model.Where(x => x.TypeName == type);
        //    }

        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.IDItem.Contains(searchString) || x.Machine.Contains(searchString) || x.ModifyName.Contains(searchString));
        //    }

        //    return model.ToPagedList(page, pageSize);
        //}
        //public IEnumerable<BOMIndex> ListAllPagingE(string searchString, string type, int page, int pageSize)
        //{
        //    var model = (from a in db.BOMItems
        //                 join b in db.Items
        //                    on a.IDItem equals b.ID
        //                 orderby a.ID descending

        //                 select new BOMIndex
        //                 {
        //                     ID = a.ID,
        //                     ItemName = b.Name,
        //                     IDItem = a.IDItem,
        //                     Machine = a.IDMachine,
        //                     ModifyDate = a.ModifyDate,
        //                     ModifyName = a.ModifyBy,
        //                     TypeName = a.TypeName,
        //                     Note = a.Note,
        //                     Oper = a.Oper,
        //                     Approved = a.Approved,
        //                 });
        //    if (!string.IsNullOrEmpty(type))
        //    {
        //        model = model.Where(x => x.TypeName == type);
        //    }
        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.IDItem.Contains(searchString) || x.Machine.Contains(searchString) || x.ModifyName.Contains(searchString));
        //    }

        //    return model.ToPagedList(page, pageSize);
        //}


    }
}
