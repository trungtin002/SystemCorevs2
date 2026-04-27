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
    public class TagDao
    {
        DataAccess db = null;
        public TagDao()
        {
            db = new DataAccess();
        }
        public IEnumerable<Tag> ListByType(int type, string username)
        {
            return db.Tags.Where(x => x.Type == type && (x.UserName == username || x.UserName == "All") && x.Status == true);
        }
        public Tag ViewDetail(long id)
        {
            return db.Tags.Find(id);
        }
        public long Insert(Tag item)
        {
            db.Tags.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(Tag item)
        {
            try
            {
                var cate = db.Tags.Find(item.ID);
                cate.Name = item.Name;
                cate.Color = item.Color;
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
        public bool Hidden(long id)
        {
            try
            {
                var cate = db.Tags.Find(id);
                cate.Status = false;
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
    }
}
