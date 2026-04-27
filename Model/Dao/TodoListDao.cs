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
    public class TodoListDao
    {
        DataAccess db = null;
        public TodoListDao()
        {
            db = new DataAccess();
        }
        public TodoList ViewDetail(long id)
        {
            return db.TodoLists.Find(id);
        }
        public IEnumerable<TodoList> ListAll(string SearchString, string Menu, string Tags, string username)
        {
            var model = new List<TodoList>();

            if (Menu == "Share")
            {
                model = db.TodoLists.Where(x => x.CreateBy != username && x.User.Contains(username) && x.Status == true).ToList();
            }
            else
            {
                model = db.TodoLists.Where(x => x.CreateBy == username).ToList();
                if (!string.IsNullOrEmpty(SearchString))
                {
                    model = model.Where(x => x.Name.Contains(SearchString) || x.Description.Contains(SearchString) || x.Tags.Contains(SearchString)).ToList();
                }
                if (!string.IsNullOrEmpty(Menu))
                {
                    if (Menu == "All")
                    {
                        model = model.Where(x => x.Status == true).ToList();
                    }
                    if (Menu == "Done")
                    {
                        model = model.Where(x => x.Done == true).ToList();
                    }
                    if (Menu == "Important")
                    {
                        model = model.Where(x => x.Status == true && x.Important == true).ToList();
                    }
                    if (Menu == "Trash")
                    {
                        model = model.Where(x => x.Status == false).ToList();
                    }
                }
                if (!string.IsNullOrEmpty(Tags))
                {
                    var listTag = Tags.Split(',').ToList();
                    model = model.Where(x => x.Status == true && (listTag.Contains(x.Tags) || x.Priority.Contains(x.Tags))).ToList();
                }
            }

            if (model != null)
            {
                foreach (var item in model)
                {
                    item.EditBy = new UserDao().GetImage(item.CreateBy);
                }
            }
            return model;
        }
        public IEnumerable<TodoListB> ListPersonal(string username)
        {           
            var model = (from a in db.TodoLists
                         where a.CreateBy == username &&  a.Status == true
                         orderby a.ID descending
                         select new TodoListB
                         {
                             ID = a.ID,
                             Description = a.Description,
                             Done = a.Done,
                             Important = a.Important,
                             Name = a.Name,
                             CreateBy = a.CreateBy,
                             CreateDate=a.CreateDate,
                         });
            return model.ToList();
        }
        public IEnumerable<TodoListB> ListLinkType(string stype, long idtype)
        {
            var model = (from a in db.TodoLists
                         where a.LinkID == idtype&& a.LinkType==stype && a.Status == true
                         orderby a.ID descending
                         select new TodoListB
                         {
                             ID = a.ID,
                             Description = a.Description,
                             Done = a.Done,
                             Important = a.Important,
                             Name = a.Name,
                             CreateBy = a.CreateBy,
                             CreateDate = a.CreateDate,
                         });
            return model.ToList();
        }
        public long Insert(TodoList item)
        {
            db.TodoLists.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(TodoList item)
        {
            try
            {
                var cate = db.TodoLists.Find(item.ID);
                cate.Name = item.Name;
                cate.Priority = item.Priority;
                cate.Tags = item.Tags;
                cate.User = item.User;
                cate.EditBy = item.EditBy;
                cate.Description = item.Description;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool Hidden(long id, string username, int type)
        {
            try
            {
                var cate = db.TodoLists.Find(id);
                if (type == 0)
                {
                    cate.Status = true;
                }
                else
                {
                    cate.Status = false;
                }
                cate.EditBy = username;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Important(long id, string username)
        {
            try
            {
                var cate = db.TodoLists.Find(id);
                if (cate.Important)
                {
                    cate.Important = false;
                }
                else
                {
                    cate.Important = true;
                }
                cate.EditBy = username;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return cate.Important;
            }
            catch
            {
                return false;
            }
        }
        public bool Done(long id, string username)
        {
            try
            {
                var cate = db.TodoLists.Find(id);
                if (cate.Done)
                {
                    cate.Done = false;
                }
                else
                {
                    cate.Done = true;
                }
                cate.EditBy = username;
                cate.EditDate = DateTime.Now;
                db.SaveChanges();
                return cate.Done;
            }
            catch
            {
                return false;
            }
        }
    }
}
