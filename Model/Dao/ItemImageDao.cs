using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using PagedList;

namespace Model.Dao
{
    public class ItemImageDao
    {
        DataAccess db = null;
        public ItemImageDao()
        {
            db = new DataAccess();
        }
        public ItemImage ViewDetail(long id)
        {
            return db.ItemImages.Find(id);
        }
        public long Insert(ItemImage entity, string user)
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            db.ItemImages.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public bool Update(ItemImage en, string user)
        {
            try
            {
                var item = db.ItemImages.Find(en.ID);
                item.Files = en.Files;
                item.Note = en.Note + ". Edit last by:" + user + "-" + DateTime.Now.ToString();
                item.ItemID = en.ItemID;
                item.Name = en.Name;
                item.Status = en.Status;
                item.Type = en.Type;
                item.Customer = en.Customer;
                item.ApplyDate = en.ApplyDate;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public List<ItemImage> ListType(string item, string type,int sl)
        {
            try
            {
                return db.ItemImages.Where(x=>x.ItemID==item && x.Type==type &&x.Status==1).OrderByDescending(x=>x.CreateDate).Take(sl).ToList();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public IEnumerable<ItemImageIndex> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = (from a in db.ItemImages
                         join p in db.Items
                         on a.ItemID equals p.ID
                         orderby a.ID descending
                         select new ItemImageIndex
                         {
                             ID = a.ID,
                             CreateBy=a.CreateBy,
                             CreateDate=a.CreateDate,
                             ItemId=a.ItemID,
                             ItemName=p.Name,
                             Files=a.Files,
                             Type=a.Type,
                             Name=a.Name,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ItemId.Contains(searchString) || x.ItemName.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }



    }
}
