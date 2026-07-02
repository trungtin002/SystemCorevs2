using Model.EF;
using Model.View;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static iTextSharp.text.pdf.AcroFields;

namespace Model.Dao
{
    public class ExamAchievementDao
    {
        DataAccess db = null;
        public ExamAchievementDao()
        {
            db = new DataAccess();
        }
        public bool UpdatePoint(long id, int diem, bool pass, int solan)
        {
            try {
                var cate = db.ExamAchievements.Find(id);
                cate.Score = diem;
                cate.isPass = pass;
                cate.Times = solan;
                db.SaveChanges();

                // Cập nhật trạng thái kế hoạch thi trong TrainingExamPlan
                new TrainingExamPlanDao().MarkCompleted(cate.CreateBy, cate.IDExam);

                return true; 
            }
            catch { return false; }   
        }
        public int LastTimeAction(long idexam,string username)
        {
            try
            {             
                return db.ExamAchievements.Where(x => x.IDExam == idexam && x.CreateBy==username).Count();
            }
            catch { return 0; }
        }
        public int CountActionInDay(long idexam, string username,DateTime day1)
        {
            try
            {
                DateTime day2 = day1.AddDays(1);
                return db.ExamAchievements.Where(x => x.IDExam == idexam && x.CreateBy == username && day1<= x.CreateDate&& x.CreateDate<=day2).Count();
            }
            catch { return 0; }
        }
        public List<ExamAchievement> ListAll()
        {
            return db.ExamAchievements.ToList();
        }
        public ExamAchievement ViewDetail(long id)
        {
            return db.ExamAchievements.Find(id);
        }
        public IEnumerable<ExamAchievementRanking> ViewListPage(long idexam,string searchString, string status, int page, int pageSize)
        {
            var model = (from t in db.ExamAchievements
                         join u in db.Users
                             on t.CreateBy equals u.Username
                        where t.IDExam==idexam
                         orderby t.CreateDate descending
                         select new ExamAchievementRanking
                         {
                             ID = t.ID,
                             CreateDate = t.CreateDate,
                             CreateBy = t.CreateBy,                             
                             EmpCode = u.CodeID,
                             ExecutionTime=t.ExecutionTime,
                             IDExam = t.IDExam,
                             isPass=t.isPass,
                             Score=t.Score,
                             Name=u.FullName,
                             Times=t.Times,
                         });
            if (!string.IsNullOrEmpty(status))
            {
                if(status=="true")
                {
                    model = model.Where(x => x.isPass == true);
                }
                if (status == "else")
                {
                    model = model.Where(x => x.isPass == false);
                }
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CreateBy.Contains(searchString) || x.EmpCode.Contains(searchString) || x.Name.Contains(searchString) );
            }
            return model.ToPagedList(page, pageSize);

        }
        //public ExamAchievement CheckPass(long IDExam, string User)
        //{
        //    return db.ExamAchievements.SingleOrDefault(x => x.IDExam == IDExam && x.UserName == User);
        //}
        public List<int> GetRecordList(long IDE)
        {
            List<int> ListInt = new List<int> { };
            ListInt.Add(db.ExamAchievements.Where(x => x.IDExam == IDE).Count());
            ListInt.Add(db.ExamAchievements.Where(x => x.IDExam == IDE && x.isPass == true).Count());
            return ListInt;
        }
        public List<ExamAchievementRanking> GetRanking(long IDE)
        {
            try
            {
                var temp1 = (from a in db.ExamAchievements
                             join u in db.Users
                                on a.CreateBy equals u.Username
                             join p in db.Personals
                             on u.CodeID equals p.ID
                             join pg in db.PersonalGroups
                            on p.GroupID equals pg.ID
                             where a.IDExam == IDE && a.Times > 0
                             orderby a.CreateDate descending
                             select new ExamAchievementRanking
                             {
                                 ID = a.ID,
                                 DeptName = pg.Name,
                                 EmpCode = p.ID,
                                 ExecutionTime = a.ExecutionTime,
                                 IDExam = a.IDExam,
                                 Score = a.Score,
                                 Img = p.Image,
                                 isPass = a.isPass,
                                 Name = p.Name,
                                 Times = a.Times,
                             }).ToList();
                var temp2 = temp1.GroupBy(p => new { p.EmpCode }).Select(g => g.First()).OrderByDescending(x => x.Score).ThenBy(y => y.Times).ThenBy(y => y.ExecutionTime).ToList();
                return temp2;
            }
            catch { return null; }
        }
        //public bool CheckExit(string username, long IDExam)
        //{
        //    return db.ExamAchievements.Any(x => x.UserName == username && x.IDExam == IDExam);
        //}
        //public bool CheckNewRecord(string username, long IDExam, int score, int time)
        //{
        //    var item = db.ExamAchievements.FirstOrDefault(x => x.UserName == username && x.IDExam == IDExam);

        //    if (item == null)
        //    {
        //        return false; // Handle the case where no matching record is found
        //    }

        //    return (item.Score < score) || (item.Score == score && item.ExecutionTime > time);
        //}
        //public long Update(ExamAchievement item)
        //{
        //    var cate = db.ExamAchievements.SingleOrDefault(x => x.UserName == item.UserName && x.IDExam == item.IDExam);
        //    if (cate != null)
        //    {
        //        cate.Score = item.Score;
        //        cate.ExecutionTime = item.ExecutionTime;
        //        cate.isPass = item.isPass;
        //        cate.Times = item.Times;
        //        db.SaveChanges();
        //        return cate.ID;
        //    }
        //    else { return 0; }
        //}
        public long Insert(ExamAchievement item)
        {
            db.ExamAchievements.Add(item);
            db.SaveChanges();
            return item.ID;
        }
    }
}
