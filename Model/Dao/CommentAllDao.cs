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
    public class CommentAllDao
    {
        DataAccess db = null;
        public CommentAllDao()
        {
            db = new DataAccess();
        }
        //public IEnumerable<ViewMore> ViewMore(long ID, string username)
        //{
        //    string link = db.CommentAlls.Find(ID).LinkAddress;
        //    var model = db.CommentAlls.Where(x => x.ID < ID && x.LinkAddress == link && x.Status == true).OrderByDescending(y => y.ID).Take(5).ToList();
        //    var model1 = from a in model
        //                 select new ViewMore
        //                 {
        //                     ID = a.ID,
        //                     CreateDate = a.CreateDate,
        //                     UserName = a.UserName,
        //                     Status = a.Status,
        //                     EditDate = a.EditDate,
        //                     CreateBy = a.CreateBy,
        //                     Text = a.Text,
        //                     UserLike = a.UserLike,
        //                     CountLike = 0,
        //                     Like = false,
        //                 };
        //    model1 = model1.ToList();
        //    foreach (var item in model1)
        //    {

        //        try
        //        {
        //            item.CountLike = item.UserLike.Split(',').Length - 1;
        //            item.Like = item.UserLike.Contains(username);
        //        }
        //        catch { }

        //    }
        //    return model1.ToList();

        //}
        public IEnumerable<CommentAll> ListAll(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return db.CommentAlls;
            }
            else
            {
                return db.CommentAlls.Where(x => x.UserName.Contains(searchString) || x.Text.Contains(searchString) && x.Status == true);
            }
        }
        public int Count(string type, string id)
        {
            try
            {
                var model = db.CommentAlls.Where(x => x.Type == type && x.TypeID == id && x.Status == true);
                return model.Count();
            }
            catch
            { return 0; }

        }
        public IEnumerable<CommentView> ListView(string type, string id)
        {
           var model= db.CommentAlls.Where(x => x.Type == type && x.TypeID==id && x.Status == true).OrderByDescending(x => x.ID);
            var model1 = from a in model
                         select new CommentView
                         {
                             ID = a.ID,
                             UserName = a.UserName,
                             Status = a.Status,
                             EditDate = a.EditDate,
                             CreateBy = a.CreateBy,
                             Text = a.Text,
                             UserLike = a.UserLike,
                             CreateDate=a.CreateDate,
                             Image = "",
                         };
            return model1.ToList();
        }
        public CommentAll ViewDetail(long id)
        {
            return db.CommentAlls.Find(id);
        }
        public bool Like(long id, string username, int type)
        {
            try
            {
                var cate = db.CommentAlls.Find(id);
                if (type == 1)
                {
                    if (string.IsNullOrEmpty(cate.UserLike) || !cate.UserLike.Contains(username))
                    {
                        cate.UserLike = cate.UserLike + username + ",";
                    }
                }
                else
                {
                    cate.UserLike = cate.UserLike.Replace(username + ",", "");
                }
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
        public long Insert(CommentAll item)
        {
            db.CommentAlls.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(long id, string text)
        {
            try
            {
                var cate = db.CommentAlls.Find(id);
                cate.Text = text;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool Hidden(long id)
        {
            try
            {
                var cate = db.CommentAlls.Find(id);
                cate.Status = false;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
