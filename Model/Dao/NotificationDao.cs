using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.Code;
using Model.EF;
using Model.View;
using PagedList;

namespace Model.Dao
{
    public class NotificationDao
    {
        DataAccess db = null;
        public NotificationDao()
        {
            db = new DataAccess();
        }
        public Notification ViewDetail(long id)
        {
            return db.Notifications.Find(id);
        }
        public List<Notification> ListAll()
        {
            return db.Notifications.ToList();
        }

        //public bool Insert(Notification entity, string user)
        //{
        //    try
        //    {
        //        entity.CreateDate = DateTime.Now;
        //        entity.Status = true;
        //        entity.Readed = false;
        //        db.Notifications.Add(entity);
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
        public bool Insert(string userid, string subject, string detail, string linkact, int type)
        {
            try
            {
                var item = new Notification();
                item.UserID = userid;
                item.Detail = detail;
                item.LinkAct = linkact;
                item.Subject = subject;
                item.Type = type;
                item.CreateDate = DateTime.Now;
                item.Status = true;
                item.Readed = false;
                db.Notifications.Add(item);
                db.SaveChanges();

                if(item.Type == 1)
                {
                    var userT = new UserDao().GetInfoSendMailUser(userid);
                    var mail = new SendEmail();
                    mail.Send(userid,"system@pte.vn", userT.Email, "[SYSTEM TASK]" +item.Subject, item.Detail);
                }
                if (item.Type == 4)
                {
                    var userT = new UserDao().GetInfoSendMailUser(userid);
                    var mail = new SendEmail();
                    mail.Send(userid, "system@pte.vn", userT.Email, "[SYSTEM SUA CHUA]" + item.Subject, item.Detail);
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Update(Notification en)
        {
            try
            {
                var item = db.Notifications.Find(en.ID);
                item.UserID = en.UserID;
                item.Subject = en.Subject;
                item.Detail = en.Detail;
                item.LinkAct = en.LinkAct;
                item.Type = en.Type;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public int Count(string user, int type)
        {
            try
            {
                var model = db.Notifications.Where(x=>x.UserID == user && x.Status==true && x.Readed == false);
                if(type ==0)
                {
                   return model.Count();
                }
                else
                {
                    return model.Where(x => x.Type == type).Count();
                }
            }
            catch (Exception)
            {
                return 0;
            }

        }
        public void ChangeStatus(long id, string user)
        {
            try
            {
                var temp = db.Notifications.Find(id);
                if (temp.UserID == user)
                {
                    temp.Status = !temp.Status;
                    db.SaveChanges();
                }
            }
            catch
            {
            }
        }
        public void ChangeReaded(long id, string user)
        {
            try
            {
                var temp = db.Notifications.Find(id);
                if (temp.UserID == user)
                {
                    temp.Readed = !temp.Readed;
                    db.SaveChanges();
                }
            }
            catch
            {
            }
        }
        public void ReadAll(int id, string user)
        {
            try
            {
                if(id>0)
                {
                    db.Notifications.Where(x => x.UserID == user && x.Type == id).ToList().ForEach(u => u.Readed = true);
                }
                else
                {
                    db.Notifications.Where(x => x.UserID == user).ToList().ForEach(u => u.Readed = true);
                }

                db.SaveChanges();
            }
            catch
            {
            }
        }

        public IEnumerable<Notification1> ListAllPaging(string userid, string searchString, int page, int pageSize)
        {
            var model = (from a in db.Notifications
                         where a.UserID == userid && a.Status==true && a.Readed==false
                         orderby a.CreateDate descending
                         select new Notification1
                         {
                             ID = a.ID,
                             CreateDate = a.CreateDate,
                             LinkAct = a.LinkAct,
                             Readed = a.Readed,
                             Status = a.Status,
                             Subject = a.Subject,
                             Detail = a.Detail,
                             Type = a.Type,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Subject.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Notification1> ListAllPaging2(string userid, string searchString, int page, int pageSize)
        {
            var model = (from a in db.Notifications
                         where a.UserID == userid && a.Status == true
                         orderby a.CreateDate descending
                         select new Notification1
                         {
                             ID = a.ID,
                             CreateDate = a.CreateDate,
                             LinkAct = a.LinkAct,
                             Readed = a.Readed,
                             Status = a.Status,
                             Subject = a.Subject,
                             Detail = a.Detail,
                             Type = a.Type,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Subject.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Notification1> ListAllPaging3(string userid,int type, string searchString, int page, int pageSize)
        {
            var model = (from a in db.Notifications
                         where a.UserID == userid && a.Status == true && a.Type==type && a.Readed == false
                         orderby a.CreateDate descending
                         select new Notification1
                         {
                             ID = a.ID,
                             CreateDate = a.CreateDate,
                             LinkAct = a.LinkAct,
                             Readed = a.Readed,
                             Status = a.Status,
                             Subject = a.Subject,
                             Detail = a.Detail,
                             Type = a.Type,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Subject.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }

    }
}
