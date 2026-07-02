using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Emgu.CV;
using Model.EF;
using Model.View;
using PagedList;

namespace Model.Dao
{
    public class TaskDao
    {
        DataAccess db = null;
        public TaskDao()
        {
            db = new DataAccess();
        }
        public List<Task> GetListTaskByType(string type, long IDProblem)
        {
            return db.Tasks.Where(x => x.LinkType == type && x.LinkID == IDProblem).ToList();
        }
        public List<Task> GetListTaskByType(string type, long IDProblem, DateTime day1)
        {
            DateTime day2 = day1.AddDays(2);
            return db.Tasks.Where(x => x.LinkType == type && x.LinkID == IDProblem && x.Deadline >= day1 && x.Deadline <= day2).ToList();
        }
        public List<Task> GetListTaskByType(string type, string line, DateTime day1)
        {
            DateTime day2 = day1.AddDays(1);
            return db.Tasks.Where(x => x.LinkType == type && x.Tag == line && x.Deadline >= day1 && x.Deadline <= day2).ToList();
        }
        public IEnumerable<TaskView1> ListAllPagingDDSLines(string searchString, string type, int page, int pageSize, string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.LinkType == "DDSLine" && a.Tag == type
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             LogDL = a.LogDL,
                             Rate = a.Rate,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "filterC-4")
                    {
                        model = model.Where(x => x.Paused == true);
                    }
                    else
                    {
                        if (searchString == "filterC-1")
                        {
                            model = model.Where(x => x.Canceled == true);
                        }
                        else
                        {
                            if (searchString == "filterC-2")
                            { model = model.Where(x => x.Refuse == true); }
                            else
                            {
                                if (searchString == "filterC-3")
                                { model = model.Where(x => x.Imqualified == 1); }
                                else
                                {
                                    if (searchString == "filterC0")
                                    {
                                        model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                                    }
                                    else
                                    {
                                        if (searchString == "filterC1")
                                        {
                                            model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                                        }
                                        else
                                        {
                                            if (searchString == "filterC2")
                                            {
                                                model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                                            }
                                            else
                                            {
                                                if (searchString == "filterC3")
                                                {
                                                    model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                                                }
                                                else
                                                {
                                                    if (searchString == "filterCA")
                                                    {

                                                    }
                                                    else
                                                    {
                                                        model = model.Where(x => x.Subject.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Owner.Contains(searchString));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }
            return model.ToPagedList(page, pageSize);
        }
        public bool UpdateDDSLine(long IDTask, int type)
        {
            try
            {
                var task = db.Tasks.Find(IDTask);
                //Next24
                if (type == 0)
                {
                    task.Deadline = DateTime.Now.Date.AddDays(1).AddMilliseconds(-1);
                }
                //Next to FollowUp
                else
                {
                    task.LinkType2 = "FL";
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool Insert(Task item)
        {
            try
            {
                if (item.StartDate == null)
                { item.StartDate = item.CreateDate; }
                item.Paused = false;
                db.Tasks.Add(item);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public long? Insert2(Task item)
        {
            try
            {
                if (item.StartDate == null)
                { item.StartDate = item.CreateDate; }
                if (item.Paused != true)
                { item.Paused = false; }

                db.Tasks.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch (Exception)
            {
                return null;
            }
        }
       
        public bool InsertFollowUp(Task item)
        {
            try
            {
                item.Refuse = false;
                item.Finish = false;
                item.Canceled = false;
                item.Paused = false;
                item.Rate = 0;
                item.StartDate = null;
                db.Tasks.Add(item);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool Update(Task item, string user)
        {
            try
            {
                var cate = db.Tasks.Find(item.ID);
                if (user == cate.CreateBy || user == cate.Owner)
                {
                    if (user == cate.CreateBy)
                    {
                        cate.Subject = item.Subject;
                        cate.StartDate = item.StartDate;
                        cate.Tag = item.Tag;
                        cate.Owner = item.Owner;
                        cate.Description = item.Description;
                        cate.Canceled = item.Canceled;
                        cate.Paused = item.Paused;
                        cate.Type = item.Type;
                        cate.Proportion = item.Proportion;
                        cate.File1 = item.File1;
                        cate.Review = item.Review;
                        cate.Imqualified = item.Imqualified;
                    }
                    if (user == cate.Owner && cate.Finish == false)
                    {
                        cate.StartDate = item.StartDate;
                        cate.Refuse = item.Refuse;
                        cate.Note = item.Note;
                        cate.File2 = item.File2;
                    }

                    if ((cate.Finish == false || cate.Imqualified == 0) && (item.Finish == true || item.Rate == 100))
                    {
                        cate.Imqualified = 3;
                        cate.Review = "Mặc định là đạt yêu cầu (3đ) nếu đã hoàn thành công việc mà người giao không đánh giá";
                    }
                    cate.Finish = item.Finish;
                    cate.Rate = item.Rate;
                    if (cate.Finish == true || cate.Rate == 100)
                    {
                        cate.Finish = true;
                        cate.Rate = 100;
                        if (item.FinishDate == null)
                        {
                            cate.FinishDate = DateTime.Now;
                        }
                        else
                        {
                            cate.FinishDate = item.FinishDate;
                        }

                    }
                    if (cate.LinkType == "YCBG" && cate.LinkID != null)
                    {
                        new CRMQuotationDetailDao().UpdatefromTask(cate.LinkID.Value, cate.FinishDate, cate.Finish, cate.Owner);

                    }

                    db.SaveChanges();
                    return true;
                }
                else
                { return false; }
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool UpdateDeadline(long idtask, string newDL, string lydo, string user)
        {
            try
            {
                var cate = db.Tasks.Find(idtask);
                if (user == cate.CreateBy)
                {
                    DateTime ngaycu = cate.Deadline;
                    DateTime ngaymoi = Convert.ToDateTime(newDL);
                    cate.Deadline = ngaymoi;
                    cate.LogDL = cate.LogDL + "Ngày " + DateTime.Now.ToShortDateString() + " - " + user + " đã sửa deadline từ " + ngaycu.ToShortDateString() + " thành " + ngaymoi.ToShortDateString() + " với lý do:" + lydo + ".";
                    db.SaveChanges();
                    return true;
                }
                else
                { return false; }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateOwer(long idtask, string newOwner, string modifyby)
        {
            try
            {
                var cate = db.Tasks.Find(idtask);
                string oldowner = cate.Owner;
                cate.Owner = newOwner;
                cate.LogDL = cate.LogDL + "Ngày " + DateTime.Now.ToShortDateString() + " - " + modifyby + " đã sửa OWNER từ " + oldowner + " thành " + newOwner + ".";
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void StopPause(long idtask, DateTime stime, DateTime etime)
        {
            try
            {
                var cate = db.Tasks.Find(idtask);
                cate.Paused = false;
                cate.StartDate = stime;
                cate.Deadline = etime;
                db.SaveChanges();
            }
            catch (Exception)
            { }
        }
        public void YCBGUpdateTime(long idtask, DateTime stime, DateTime etime)
        {
            try
            {
                var cate = db.Tasks.Find(idtask);
                DateTime ngaycu = cate.Deadline;
                cate.StartDate = stime;
                cate.Deadline = etime;
                cate.LogDL = cate.LogDL + "Ngày " + DateTime.Now.ToShortDateString() + " - Module YCBG đã sửa deadline từ " + ngaycu.ToShortDateString() + " thành " + etime.ToShortDateString() + " .";
                db.SaveChanges();
            }
            catch
            { }
        }
        public List<Task> ListAll()
        {
            return db.Tasks.ToList();
        }
        public Task ViewDetail(long id)
        {
            return db.Tasks.Find(id);
        }
        public string GetName(long id)
        {
            try { return db.Tasks.Find(id).Subject; }
            catch { return ""; }           
        }
        public IEnumerable<TaskView1> ListAllPaging(string searchString, int page, int pageSize, string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.CreateBy == user || a.Owner == user
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Rate = a.Rate,
                             Imqualified = a.Imqualified,
                             LogDL = a.LogDL,
                             Status = (a.Canceled == true ? -1 : (a.Refuse == true ? -2 : (a.Imqualified == 1 ? -3 : (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3))))),
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "filterC-1")
                    {
                        model = model.Where(x => x.Canceled == true);
                    }
                    else
                    {
                        if (searchString == "filterC-2")
                        { model = model.Where(x => x.Refuse == true); }
                        else
                        {
                            if (searchString == "filterC-3")
                            { model = model.Where(x => x.Imqualified == 1); }
                            else
                            {
                                if (searchString == "filterC0")
                                {
                                    model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                                }
                                else
                                {
                                    if (searchString == "filterC1")
                                    {
                                        model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                                    }
                                    else
                                    {
                                        if (searchString == "filterC2")
                                        {
                                            model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                                        }
                                        else
                                        {
                                            if (searchString == "filterC3")
                                            {
                                                model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                                            }
                                            else
                                            {
                                                if (searchString == "filterCA")
                                                {

                                                }
                                                else
                                                {
                                                    model = model.Where(x => x.Subject.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Owner.Contains(searchString));
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<TaskView1> ListAllDelay(string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where (a.CreateBy == user || a.Owner == user) && (a.Finish == false && a.Deadline < homnay && a.Canceled==false && a.Paused==false)
                         orderby a.Deadline 
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Proportion= a.Proportion,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         }); 
            return model.ToList();
        }
        public IEnumerable<TaskView1> ListTOPOpen(string user,int sl)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where (a.CreateBy == user || a.Owner == user) && (a.Finish == false && a.Deadline > homnay && a.Canceled == false && a.Paused == false)
                         orderby a.Deadline 
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Proportion = a.Proportion,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         }).Take(sl);
            return model.ToList();
        }
        public IEnumerable<TaskView1> ListTOPNotGood(string user,int sl)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where (a.CreateBy == user || a.Owner == user) && (a.Imqualified == 1)
                         orderby a.ID 
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Proportion = a.Proportion,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         }).Take(sl);
            return model.ToList();
        }
        public IEnumerable<TaskView1> ListTOPDone(string user, int sl)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where (a.CreateBy == user || a.Owner == user) && (a.Finish == true)
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Proportion = a.Proportion,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         }).Take(sl);
            return model.ToList();
        }
        public IEnumerable<TaskView1> ListAllPaging2(string searchString, string status, int page, int pageSize, string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.CreateBy == user || a.Owner == user
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Proportion = a.Proportion,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "filterC-4")
                {
                    model = model.Where(x => x.Paused == true);
                }
                if (status == "filterC-1")
                {
                    model = model.Where(x => x.Canceled == true);
                }
                if (status == "filterC-2")
                { model = model.Where(x => x.Refuse == true); }
                if (status == "filterC-3")
                { model = model.Where(x => x.Imqualified == 1); }
                if (status == "filterC0")
                {
                    model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                }
                if (status == "filterC1")
                {
                    model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                }
                if (status == "filterC2")
                {
                    model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                }
                if (status == "filterC3")
                {
                    model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                }
               
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Subject.Contains(searchString));
              
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<TaskView1> ListAllPagingDDS(string fac, string searchString, int page, int pageSize)
        {
            DateTime homnay = DateTime.Now;
            IEnumerable<TaskView1> model = null;
            if (string.IsNullOrEmpty(fac))
            {
                model = (from a in db.Tasks
                         where a.LinkType == "DDS"
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                             LinkID = a.LinkID,
                         });
            }
            else
            {
                model = (from a in db.Tasks
                         where a.LinkType == "DDS" && a.LinkType2 == fac
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                             LinkID = a.LinkID,
                         });
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "filterC-4")
                    {
                        model = model.Where(x => x.Paused == true);
                    }
                    else
                    {
                        if (searchString == "filterC-1")
                        {
                            model = model.Where(x => x.Canceled == true);
                        }
                        else
                        {
                            if (searchString == "filterC-2")
                            { model = model.Where(x => x.Refuse == true); }
                            else
                            {
                                if (searchString == "filterC-3")
                                { model = model.Where(x => x.Imqualified == 1); }
                                else
                                {
                                    if (searchString == "filterC0")
                                    {
                                        model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                                    }
                                    else
                                    {
                                        if (searchString == "filterC1")
                                        {
                                            model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                                        }
                                        else
                                        {
                                            if (searchString == "filterC2")
                                            {
                                                model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                                            }
                                            else
                                            {
                                                if (searchString == "filterC3")
                                                {
                                                    model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                                                }
                                                else
                                                {
                                                    if (searchString == "filterCA")
                                                    {

                                                    }
                                                    else
                                                    {
                                                        model = model.Where(x => x.Subject.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Owner.Contains(searchString));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }
            return model.ToPagedList(page, pageSize);
        }
        public TaskView1 ListLinkType1(string type, long idlink)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.LinkType == type && a.LinkID == idlink
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             Imqualified = a.Imqualified,
                             LinkID = a.LinkID,
                             LogDL = a.LogDL,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });

            return model.FirstOrDefault();
        }
        public int CountStatust(string username, int status)
        {
            if (status == -1)
            { return db.Tasks.Where(x => x.Canceled == true && (x.CreateBy == username || x.Owner == username)).Count(); }
            else
            {
                if (status == -2)
                { return db.Tasks.Where(x => x.Refuse == true && (x.CreateBy == username || x.Owner == username)).Count(); }
                else
                {
                    if (status == -3)
                    { return db.Tasks.Where(x => x.Imqualified == 1 && (x.CreateBy == username || x.Owner == username)).Count(); }
                    else
                    {

                    }
                }
            }


            return -1;
        }
        public IEnumerable<TaskView4> ListinProject(long idPro, string searchString)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.IDPro == idPro
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         orderby a.Deadline, a.StartDate descending
                         select new TaskView4
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject.Substring(0, 45),
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             IDKey = a.IDKey,
                             IDPar = a.IDPar,
                             IDPro = a.IDPro,
                             Rate = a.Rate,
                             StartDate = a.StartDate,
                             Imqualified = a.Imqualified,
                             LogDL = a.LogDL,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "filterC-4")
                    {
                        model = model.Where(x => x.Paused == true);
                    }
                    else
                    {
                        if (searchString == "filterC-1")
                        {
                            model = model.Where(x => x.Canceled == true);
                        }
                        else
                        {
                            if (searchString == "filterC-2")
                            { model = model.Where(x => x.Refuse == true); }
                            else
                            {
                                if (searchString == "filterC-3")
                                { model = model.Where(x => x.Imqualified == 1); }
                                else
                                {
                                    if (searchString == "filterC0")
                                    {
                                        model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                                    }
                                    else
                                    {
                                        if (searchString == "filterC1")
                                        {
                                            model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                                        }
                                        else
                                        {
                                            if (searchString == "filterC2")
                                            {
                                                model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                                            }
                                            else
                                            {
                                                if (searchString == "filterC3")
                                                {
                                                    model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                                                }
                                                else
                                                {
                                                    if (searchString == "filterCA")
                                                    {

                                                    }
                                                    else
                                                    {
                                                        model = model.Where(x => x.Subject.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Owner.Contains(searchString));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }

            return model.ToList();
        }
        public List<TaskView1> ListinProject(long idPro)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.IDPro == idPro
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             LogDL = a.LogDL,
                             Rate = a.Rate,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });

            return model.ToList();
        }
        public IEnumerable<TaskView3> ListAllPagingSpec()
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         orderby a.ID descending
                         select new TaskView3
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Rate = a.Rate,
                         });


            return model.ToList();
        }
        public IEnumerable<TaskView5> ListinProblem(long idP)
        {
            var model = (from a in db.Tasks
                         orderby a.ID descending
                         where a.LinkID == idP && a.LinkType == "DDS" && a.LinkID != null
                         select new TaskView5
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             LinkID = a.LinkID,
                         });


            return model.ToList();
        }
        public int SumOnline(string username)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && (x.CreateBy == username || x.Owner == username)).Count();
        }
        public int SumSuccess(string username)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && (x.CreateBy == username || x.Owner == username) && x.Finish == true && x.FinishDate < x.Deadline).Count();
        }
        public int SumDanger(string username)
        {
            DateTime homnay = DateTime.Now;
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && (x.CreateBy == username || x.Owner == username) && ((x.Finish == true && x.FinishDate > x.Deadline) || (x.Finish == false && x.Deadline < homnay))).Count();
        }
        public int SumWarning(string username)
        {
            DateTime homnay = DateTime.Now;
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && (x.CreateBy == username || x.Owner == username) && (x.Finish == false && x.Deadline > homnay)).Count();
        }
        public int SumOnlineCreate(string username)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.CreateBy == username).Count();
        }
        public int SumOnlineOwner(string username)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.Owner == username).Count();
        }
        public int CountAllProject(long idpro)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.IDPro == idpro).Count();
        }
        public int CountCompleatProject(long idpro)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.IDPro == idpro && x.Finish == true).Count();
        }
        public int CountAllType(string type, long idtype)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.LinkType == type && x.LinkID2 == idtype).Count();
        }
        public int CountDoneType(string type, long idtype)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.LinkType == type && x.LinkID2 == idtype && x.Finish == true).Count();
        }
        public int CountAllLinkType(long idpro, string type)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.LinkID == idpro && x.LinkType == type).Count();
        }
        public int CountAllLinkType2(long idpro, string type)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.LinkID2 == idpro && x.LinkType == type).Count();
        }
        public int CountCompleatLinkType2(long idpro, string type)
        {
            return db.Tasks.Where(x => x.Refuse == false && x.Canceled == false && x.LinkID == idpro && x.LinkType == type && x.Finish == true).Count();
        }

        public bool GetResult(long idlink, string type)
        {
            try
            {
                return db.Tasks.Where(x => x.LinkID == idlink && x.LinkType == type).FirstOrDefault().Finish;
            }
            catch
            {
                return false;
            }
        }
        public IEnumerable<TaskView2> Report1(string username, int month, int year)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.Owner == username && (a.FinishDate.Value.Month == month || a.Deadline.Month == month) && (a.FinishDate.Value.Year == year || a.Deadline.Year == year) && a.Refuse == false && a.Canceled == false
                         orderby a.ID descending
                         select new TaskView2
                         {
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Description = a.Description,
                             Note = a.Note,
                         });

            return model.ToList();
        }
        public IEnumerable<TaskView1> Report2(string username, string status, string ngay1, string ngay2)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.Owner == username
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Description = a.Description,
                             Subject = a.Subject,
                             CreateDate = a.StartDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Rate = a.Rate,
                             Proportion = a.Proportion,
                             Imqualified = a.Imqualified,
                             LogDL = a.LogDL,
                             Status = (a.Canceled == true ? -1 : (a.Refuse == true ? -2 : (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)))),
                         });
            if (status != null && status != "null")
            {
                switch (status)
                {
                    case "0":
                        model = model.Where(a => a.FinishDate == null && a.Deadline < homnay);
                        break;
                    case "1":
                        model = model.Where(a => a.FinishDate == null && a.Deadline > homnay);
                        break;
                    case "2":
                        model = model.Where(a => a.FinishDate != null && a.FinishDate > a.Deadline);
                        break;
                    case "3":
                        model = model.Where(a => a.FinishDate != null && a.FinishDate < a.Deadline);
                        break;
                    case "-1":
                        model = model.Where(a => a.Canceled == true);
                        break;
                    case "-2":
                        model = model.Where(a => a.Refuse == true);
                        break;
                }

            }
            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.Deadline >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.Deadline <= temp);
            }

            return model.ToList();
        }
        public IEnumerable<TaskView1> Report21(string username, DateTime ngay1, DateTime ngay2)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.Owner == username && a.Deadline>=ngay1 && a.Deadline<=ngay2
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Description = a.Description,
                             Subject = a.Subject,
                             CreateDate = a.StartDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Rate = a.Rate,
                             Proportion = a.Proportion,
                             Imqualified = a.Imqualified,
                             LogDL = a.LogDL,
                             Status = (a.Canceled == true ? -1 : (a.Refuse == true ? -2 : (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)))),
                         });           
          
            return model.ToList();
        }

        public IEnumerable<PersonalCalendar> GetCalendar(string user)
        {
            var model = (from a in db.Tasks
                         where a.Canceled == false && a.Owner == user && a.StartDate != null
                         orderby a.ID descending
                         select new PersonalCalendar
                         {
                             ID = a.ID,
                             Reason = "task " + a.ID,
                             TimeFrom = a.StartDate.Value,
                             TimeTo = a.Deadline,
                             Type = 1,
                         });

            return model.ToList();
        }

        public IEnumerable<TaskView4> GetUserTaskinProject(long idPro, string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.IDPro == idPro && a.Owner == user
                         orderby a.Deadline, a.StartDate descending
                         select new TaskView4
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject.Substring(0, 45),
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             IDKey = a.IDKey,
                             IDPar = a.IDPar,
                             IDPro = a.IDPro,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             StartDate = a.StartDate,
                             Status = (a.Canceled == true ? -1 : (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3))),
                         });

            return model.ToList();
        }

        public bool ChangeUserTaskinProject(long idPro, string user1, string user2)
        {
            try
            {
                db.Tasks.Where(x => x.IDPro == idPro && x.Owner == user1).ToList().ForEach(c => c.Owner = user2);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public IEnumerable<TaskView1> ListChildTask(long id)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.IDPar == id
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            return model.ToList();
        }

        public List<Task> GetListTaskDDS(long IDProblem)
        {
            return db.Tasks.Where(x => x.LinkID == IDProblem && x.LinkType == "DDSLine").ToList();
        }
        public long Insert1(Task task)
        {
            try
            {
                db.Tasks.Add(task);
                db.SaveChanges();
                return task.ID;
            }
            catch
            {
                return 0;
            }
        }
        public IEnumerable<TaskView1> ListAllPagingDDS(string searchString, int page, int pageSize, string user)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where (a.CreateBy == user || a.Owner == user) && a.LinkType == "DDS"
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "filterC-4")
                    {
                        model = model.Where(x => x.Paused == true);
                    }
                    else
                    {
                        if (searchString == "filterC-1")
                        {
                            model = model.Where(x => x.Canceled == true);
                        }
                        else
                        {
                            if (searchString == "filterC-2")
                            { model = model.Where(x => x.Refuse == true); }
                            else
                            {
                                if (searchString == "filterC-3")
                                { model = model.Where(x => x.Imqualified == 1); }
                                else
                                {
                                    if (searchString == "filterC0")
                                    {
                                        model = model.Where(x => x.FinishDate == null && x.Deadline < homnay && x.Canceled == false && x.Refuse == false);
                                    }
                                    else
                                    {
                                        if (searchString == "filterC1")
                                        {
                                            model = model.Where(x => x.FinishDate == null && x.Deadline > homnay && x.Canceled == false && x.Refuse == false);
                                        }
                                        else
                                        {
                                            if (searchString == "filterC2")
                                            {
                                                model = model.Where(x => x.FinishDate != null && x.FinishDate > x.Deadline && x.Canceled == false && x.Refuse == false);
                                            }
                                            else
                                            {
                                                if (searchString == "filterC3")
                                                {
                                                    model = model.Where(x => x.FinishDate != null && x.FinishDate < x.Deadline && x.Canceled == false && x.Refuse == false);
                                                }
                                                else
                                                {
                                                    if (searchString == "filterCA")
                                                    {

                                                    }
                                                    else
                                                    {
                                                        model = model.Where(x => x.Subject.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Owner.Contains(searchString));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                model = model.Where(x => x.Canceled == false);
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<TaskView1> GetListTaskDDS2(long IDProblem)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.LinkID == IDProblem && a.LinkType == "DDS"
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                             LinkID = a.LinkID,
                         });

            return model.ToList();
        }


        //Bắt đầu từ đây
        public object CreateParent(string user, long idPro, long idKey, string key)
        {
            var task = new Task
            {
                IDPar = null,
                Subject = "",
                Owner = user,
                CreateBy = user,
                StartDate = null,
                Deadline = DateTime.Now.Date.AddDays(1).AddMilliseconds(-1),
                Finish = false,
                CreateDate = DateTime.Now,
                IDPro = idPro,
                IDKey = idKey
            };
            if (!string.IsNullOrEmpty(key) && key == "Key")
            {
                task.LinkType = "KDK";
            }
            db.Tasks.Add(task);
            db.SaveChanges();
           
            int count = db.Tasks.Count(x => x.IDPar == null);

            return new
            {
                id = task.ID,
                stt = count,
                taskName = "",
                assigned = user,
                startDate = "",
                endDate = "",
                linkType = task.LinkType,
            };
        }
        public object CreateChild(long parentId, string user, long idKey, long idPro, string key)
        {
            var task = new Task
            {
                IDPar = parentId,
                Subject = "",
                Owner = user,
                CreateBy = user,
                StartDate = null,
                Deadline = DateTime.Now.Date.AddDays(1).AddMilliseconds(-1),
                Finish = false,
                CreateDate = DateTime.Now,
                IDKey = idKey,
                IDPro = idPro
                
            };
            if (!string.IsNullOrEmpty(key) && key == "Key")
            {
                task.LinkType = "KDK";
            }
            db.Tasks.Add(task);
            db.SaveChanges();
            
            var parent = db.Tasks.Find(parentId);
            int count = db.Tasks.Count(x => x.IDPar == parentId);
            return new
            {
                id = task.ID,
                taskName = "",
                assigned = user,
                startDate = "",
                endDate = "",
                linkType = task.LinkType
            };
        }
        public bool DeleteTask(long id)
        {
            var model = db.Tasks.Find(id);
            if(model.IDPar == null)
            {
                var listChild = db.Tasks.Where(x => x.IDPar == id).ToList();
                db.Tasks.RemoveRange(listChild);
            }
            db.Tasks.Remove(model);
            db.SaveChanges();
            return true;
        }
        public IEnumerable<TaskView4> ListinProjectKD(long idPro)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.IDPro == idPro
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         orderby a.Deadline, a.StartDate descending
                         select new TaskView4
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             LinkType = a.LinkType,
                             IDKey = a.IDKey,
                             IDPar = a.IDPar,
                             IDPro = a.IDPro,
                             Rate = a.Rate,
                             IDDep = a.IDDep,
                             StartDate = a.StartDate,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });


            return model.ToList();
        }
    }
}
