using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.Dao
{
    public class ExamQuestionDao
    {
        DataAccess db = null;
        public ExamQuestionDao()
        {
            db = new DataAccess();
        }
        public List<ExamQuestion> ListAll()
        {
            return db.ExamQuestions.ToList();
        }
        public int GetPoint(long id)
        {
            return ViewDetail(id).Point;
        }
        public List<ExamQuestion> ListBySet(long IDSet)
        {
            return db.ExamQuestions.Where(x => x.IDExam == IDSet && x.Status == 1).ToList();
        }
        public ExamQuestion ViewDetail(long id)
        {
            return db.ExamQuestions.Find(id);
        }
        public bool CheckExit(long ID)
        {
            return db.ExamQuestions.Any(x => x.ID == ID);
        }
        public long Update(ExamQuestion item)
        {
            try
            {
                var cate = ViewDetail(item.ID);
                cate.Name = item.Name;
                cate.Point = item.Point;
                cate.Level = item.Level;
                cate.Img = item.Img;
                cate.Status = 1;
                cate.EditBy = item.EditBy;
                cate.EditDate = item.EditDate;
                db.SaveChanges();
                return cate.ID;
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public bool UpdateNameQ(long IDQ, string name)
        {
            try
            {
                var cate = ViewDetail(IDQ);
                cate.Name = name;
                db.SaveChanges();
                return true;
            }
            catch 
            {
                return false;
            }
        }
        public bool UpdatePointQ(long IDQ, int point)
        {
            try
            {
                var cate = ViewDetail(IDQ);
                cate.Point = point;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateImageQ(long IDQ, string img)
        {
            try
            {
                var cate = ViewDetail(IDQ);
                cate.Img = img;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public long Insert(ExamQuestion item)
        {
            db.ExamQuestions.Add(item);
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
