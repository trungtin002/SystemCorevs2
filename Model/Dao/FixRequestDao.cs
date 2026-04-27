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
    public class FixRequestDao
    {
        DataAccess db = null;
        public FixRequestDao()
        {
            db = new DataAccess();
        }
        public FixRequest ViewDetail(long id)
        {
            return db.FixRequests.Find(id);
        }
        public long Insert(FixRequest item)
        {
            item.Status = true;
            db.FixRequests.Add(item);
            db.SaveChanges();

            return item.ID;
        }
        public bool CreaterUpdate(FixRequest item)
        {
            try
            {
                var cate = db.FixRequests.Find(item.ID);
                cate.Comment = item.Comment;
                cate.CPK2 = item.CPK2;
                cate.PPK2 = item.PPK2;
                cate.Deadline = item.Deadline;
                cate.Image = item.Image;
                if(item.Finished==true && item.Comment!=null)
                { 
                    cate.Finished = item.Finished;
                    cate.FinishedDate = DateTime.Now;
                }                             
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool ReceiverUpdate(FixRequest item)
        {
            try
            {
                var cate = db.FixRequests.Find(item.ID);
                cate.Fixer = item.Fixer;
                cate.HowToFix = item.HowToFix;
                if (item.Completed == true && item.HowToFix!=null)
                {
                    cate.Completed = item.Completed;
                    cate.CompletedDate = DateTime.Now;
                }    
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool FixerUpdate(FixRequest item)
        {
            try
            {
                var cate = db.FixRequests.Find(item.ID);
                cate.HowToFix = item.HowToFix;
                if (item.Completed == true && item.HowToFix != null)
                {
                    cate.Completed = item.Completed;
                    cate.CompletedDate = DateTime.Now;
                }  
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool HODUpdate(FixRequest item)
        {
            try
            {
                var cate = db.FixRequests.Find(item.ID);
                if (item.HODApproval == true)
                {
                    cate.HODApproval = item.HODApproval;
                    cate.HODDate = DateTime.Now;
                }  
                cate.Urgent = item.Urgent;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public IEnumerable<FixRequest1> ViewListPage11(string searchString, int page, int pageSize)
        {

            var model = (from a in db.FixRequests
                         join b in db.Users
                             on a.CreateBy equals b.Username 
                         orderby a.CreateDate descending
                         select new FixRequest1
                         {
                             ID = a.ID,
                             CreateDate = a.CreateDate,
                             Completed= a.Completed,
                             CreateBy= b.FullName,
                             DeviceName =a.DeviceName,
                             HODApproval = a.HODApproval,
                             Fixer=a.Fixer,
                             Receiver=a.Receiver,
                             Finished=a.Finished,
                             Deadline=a.Deadline,
                             CompletedDate = a.CompletedDate,
                             Status=a.Status,
                             Urgent=a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                if(searchString=="chua sua chua")
                {  model = model.Where(x => x.Completed==false && x.HODApproval==true);}
                else
                {
                    if (searchString == "chua nghiem thu")
                    { model = model.Where(x => x.Finished == false && x.Completed == true); }
                    else
                    { model = model.Where(x => x.CreateBy.Contains(searchString) || x.Receiver.Contains(searchString) || x.Fixer.Contains(searchString) || x.DeviceName.Contains(searchString)); }
                }
               
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<FixRequest1> ViewListPage12(string searchString, string manv, int page, int pageSize)
        {
            var allGroups = db.PersonalGroups.ToList();
            var listGrp = allGroups
                .Where(a => a.Sep2 == manv || a.Sep3==manv|| a.Sep4==manv)
                .OrderBy(a => a.Name)
                .Select(a => a.ID);

            var model = (from a in db.FixRequests
                         join u in db.Users
                             on a.CreateBy equals u.Username
                         join pe in db.Personals
                       on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where listGrp.Contains(pg.ID) || pe.ID == manv
                         orderby a.CreateDate descending
                         select new FixRequest1
                         {
                             ID = a.ID,
                             CreateDate = a.CreateDate,
                             Completed = a.Completed,
                             CreateBy = pe.Name,
                             DeviceName = a.DeviceName,
                             HODApproval = a.HODApproval,
                             Fixer = a.Fixer,
                             Receiver = a.Receiver,
                             Finished = a.Finished,
                             Deadline = a.Deadline,
                             CompletedDate=a.CompletedDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString == "chua sua chua")
                { model = model.Where(x => x.Completed == false && x.HODApproval == true); }
                else
                {
                    if (searchString == "chua nghiem thu")
                    { model = model.Where(x => x.Finished == false && x.Completed == true); }
                    else
                    { model = model.Where(x => x.CreateBy.Contains(searchString) || x.Receiver.Contains(searchString) || x.Fixer.Contains(searchString)); }
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public bool ChangeStatus(long id)
        {
            var user = db.FixRequests.Find(id);
            user.Completed = !user.Completed;
            db.SaveChanges();
            return user.Completed;
        }
        public bool ChangeStatus2(long id)
        {
            var user = db.FixRequests.Find(id);
            user.Status = !user.Status;
            db.SaveChanges();
            return user.Status;
        }
        public bool Delete(long id)
        {
            try
            {
                var item = db.FixRequests.Find(id);
                db.FixRequests.Remove(item);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public int CountNotCompleted(string receiver)
        {
            return db.FixRequests.Where(x => x.Completed == false && x.Receiver== receiver).Count();
        }
        public int CountCompleted(string receiver)
        {
            return db.FixRequests.Where(x => x.Completed == true && x.Receiver == receiver).Count();
        }
        public int CountRequest(string receiver)
        {
            return db.FixRequests.Where(x =>  x.Receiver == receiver).Count();
        }
    }
}
