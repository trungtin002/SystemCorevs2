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
    public class PositionDao
    {
        DataAccess db = null;
        public PositionDao()
        {
            db = new DataAccess();
        }
        public long Insert(Position item)
        {
            db.Positions.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(Position item)
        {
            try
            {
                var cate = db.Positions.Find(item.ID);
                cate.Name = item.Name;
                cate.IDParent = item.IDParent;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public Position ViewDetail(long id)
        {
            return db.Positions.Find(id);
        }
        public List<Position> ListAll()
        {
            return db.Positions.ToList();
        }
        //public bool Delete(long id)
        //{
        //    try
        //    {
        //        var cate = db.Positions.Find(id);
        //        db.Positions.Remove(cate);
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }

        //}
        public IEnumerable<Position> ViewListPage(string searchString, int page, int pageSize)
        {

            var model = (from a in db.Positions
                         orderby a.Name descending
                         select new Position
                         {
                             ID = a.ID,
                             Name=a.Name,
                             IDParent=a.IDParent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString));

            }
            return model.ToPagedList(page, pageSize);

        }


    }
}
