using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using PagedList;
using Model.View;
using static iTextSharp.text.pdf.AcroFields;

namespace Model.Dao
{
    public class ItemSimilarDao
    {
        DataAccess db = null;
        public ItemSimilarDao()
        {
            db = new DataAccess();
        }
 
        public List<string> ListItem2(string item)
        {
            return (item ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();
        }
        public IEnumerable<ItemSimilar> GetAll()
        {
            return db.ItemSimilars.Where(x=>x.Status == true && x.TypeS == "DocumentCore").ToList();
        }
        
        public bool Insert(ItemSimilar item)
        {
            try
            {
                item.Status = false;
                db.ItemSimilars.Add(item);
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
        public ItemSimilar GetItemMain(string itemID)
        {
            var itemSimilar = new ItemSimilarDao();
            var model = itemSimilar.GetAll().FirstOrDefault(x => (itemSimilar.ListItem2(x.ItemID2).Contains(itemID) || x.ItemID1 == itemID));
            if(model == null) return null;
            var itemMain = itemSimilar.GetAll().FirstOrDefault(x => x.ItemID1 == model.ItemID1 );
            return itemMain;
        }
        public ItemSimilar ViewDetail(string itemID1, string itemID2, string typeS)
        {
            try
            {
                return db.ItemSimilars.Find(itemID1, itemID2, typeS);
            }
            catch { return null; }
        }      
        public bool Update(ItemSimilar item)
        {
            try
            {
                var cate = db.ItemSimilars.Find(item.ItemID1, item.ItemID2,item.TypeS);
                if(cate.ApproveBy != null) return false;
                cate.DocGroupID = item.DocGroupID;
                cate.ItemID1 = item.ItemID1;
                cate.ItemID2 = item.ItemID2;
                cate.TypeS = item.TypeS;
                cate.Status = false;
                cate.ApproveBy = null;
                cate.ApproveDate = null;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        } 
        public bool Cancel(string id1,string id2,string types)
        {
            try
            {
                var cate = db.ItemSimilars.Find(id1, id2, types);
                db.ItemSimilars.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Approve(string id1, string id2, string types, string username)
        {
            try
            {
                var cate = db.ItemSimilars.Find(id1, id2, types);
                if(cate.Status == true)
                {
                    cate.Status = false;
                    cate.ApproveBy = null;
                    cate.ApproveDate = null;
                }
                else
                {
                    cate.Status = true;
                    cate.ApproveBy = username;
                    cate.ApproveDate = DateTime.Now;
                }
              
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public ItemSimilar GetItemSimilar(string item)
        {
            return GetAll().FirstOrDefault(x => ListItem2(x.ItemID2).Contains(item));
        }
        public ItemSimilar GetGroup(string item)
        {
            return GetAll().FirstOrDefault(x =>  ListItem2(x.ItemID2).Contains(item) );
        }
        public IEnumerable<ItemSimilarPending> ListAllPending(string searching, int page, int pageSize)
        {
            var model = (from i in db.ItemSimilars
                        join u in db.Users on i.ModifyBy equals u.Username
                        join p in db.Personals on u.CodeID equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        where i.TypeS == "DocumentCore" && i.Status == false
                        select new ItemSimilarPending
                        {
                            ApproveBy = i.ApproveBy,
                            ApproveDate = i.ApproveDate,
                            ModifyByName = p.Name,
                            ModifyBy = i.ModifyBy,
                            ModifyDate = i.ModifyDate,
                            ModifyByImage = p.Image,
                            ItemID1 = i.ItemID1,
                            ItemID2 = i.ItemID2,
                            TypeS = i.TypeS,
                            Status = i.Status,
                            ModifyByGroup = pg.Name
                        }).ToList();
            if(!string.IsNullOrEmpty(searching)){
                model = model.Where(x=>x.ItemID1.Contains(searching) || x.ItemID2.Contains(searching) || x.ModifyByGroup.Contains(searching) || x.ModifyByName.Contains(searching)).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ItemSimilarApprove> ListItemNoneApprove(string searching, int page , int pageSize)
        {
            var model = (from d in db.ItemSimilars
                         where d.Status == false && d.TypeS == "DocumentCore"
                         orderby d.ModifyDate descending
                         select new ItemSimilarApprove
                         {
                             ItemID1 = d.ItemID1,
                             ItemID2 = d.ItemID2,
                             TypeS = d.TypeS,
                             ModifyBy = d.ModifyBy,
                             ModifyDate = d.ModifyDate,
                             Status = d.Status,
                         }).ToList();
            if(!string.IsNullOrEmpty(searching))
            {
                model = model.Where(x=>x.ItemID1.Contains(searching) || x.ItemID2.Contains(searching)).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ItemSimilarList> ListNameWithType2(string type2)
        {
            var model = (from a in db.Items
                         where a.Status == true && (a.Type2 == type2)
                         select new ItemSimilarList
                         {
                             ID2 = a.ID2,
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<ItemSimilarIndex> ViewListPage(string searchString,string types, int page, int pageSize )
        {
            
            var model = (from a in db.ItemSimilars
                         join a1 in db.Items
                             on a.ItemID1 equals a1.ID
                        where a.Status == true
                         orderby a.ModifyDate descending
                         select new ItemSimilarIndex
                         {
                             ItemID1 = a.ItemID1,
                             ItemID2 = a.ItemID2,
                             ItemName1 = a1.Name +" "+ a1.ID2+" "+ a1.Name2,
                             ItemName2 = "",
                             ModifyBy = a.ModifyBy,
                             ModifyDate = a.ModifyDate,
                             TypeS =a.TypeS,
                         });
            if (!string.IsNullOrEmpty(types))
            {
                model = model.Where(x => x.TypeS == types);
            }
            if (!string.IsNullOrEmpty(searchString))
            {               
               model = model.Where(x => x.ItemID1.Contains(searchString) || x.ItemID2.Contains(searchString) || x.ItemName1.Contains(searchString) || x.ItemName2.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }

    }
}
