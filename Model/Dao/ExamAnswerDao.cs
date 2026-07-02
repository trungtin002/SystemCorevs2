using Model.EF;
using Model.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Model.Dao
{
    public class ExamAnswerDao
    {
        DataAccess db = null;
        public ExamAnswerDao()
        {
            db = new DataAccess();
        }
        public List<BaseView4> GetListAns(long examid)
        {
            var temp1 = (from a in db.ExamAnswers
                         join b in db.ExamQuestions
                            on a.IDQuestion equals b.ID
                         where b.IDExam == examid && b.Status==1 && a.Status==1 && a.Correct==1                        
                         select new BaseView4
                         {
                             ID = b.ID,  
                             Name=a.ID.ToString(),
                             Value= b.Point,
                         }).ToList();
            var temp2 = temp1.GroupBy(g => new { g.ID,g.Value }).Select(g => new BaseView4 { ID = g.Key.ID,Value=g.Key.Value, Name = string.Join(",", g.Select(i => i.Name)) });

            return temp2.ToList();
        }
        public List<ExamAnswer> ListAll(string user)
        {
            return db.ExamAnswers.ToList();
        }
        public List<ExamAnswer> ListBySet(long IDQ)
        {
            return db.ExamAnswers.Where(x => x.IDQuestion == IDQ && x.Status == 1).ToList();
        }
        public List<ExamAnswer> ListTrue(long IDQ)
        {
            return db.ExamAnswers.Where(x => x.IDQuestion == IDQ && x.Status == 1 && x.Correct == 1).ToList();
        }
        public ExamAnswer ViewDetail(long id)
        {
            return db.ExamAnswers.Find(id);
        }
        public bool UpdateNameA(long id, string value)
        {
            try
            {
                var cate = ViewDetail(id);
                cate.Desciption = value;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateCorrectA(long id, int value)
        {
            try
            {
                var cate = ViewDetail(id);
                cate.Correct = value;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Update(ExamAnswer item)
        {
            try
            {
                var cate = ViewDetail(item.ID);
                cate.Desciption = item.Desciption;
                cate.Correct = item.Correct;
                cate.Status = 1;
                cate.EditBy = item.EditBy;
                cate.EditDate = item.EditDate;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public long Insert(ExamAnswer item)
        {
            db.ExamAnswers.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public int Del(long ID)
        {
            try
            {
                var cate = ViewDetail(ID);
                cate.Status = 0;
                db.SaveChanges();
                return 1;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
