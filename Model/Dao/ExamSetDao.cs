using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.Dao
{
    public class ExamSetDao
    {
        DataAccess db = null;
        public ExamSetDao()
        {
            db = new DataAccess();
        }
        public List<ExamSet> ListAll()
        {
            return db.ExamSets.ToList();
        }
        public List<ExamSet> ListAllByUser(string user)
        {
            return db.ExamSets.Where(x => x.CreateBy == user && x.Status == 1).ToList();
        }
        public IEnumerable<ExamSet1> ListAll1(string SearchString, int page, int pageSize,string username)
        {
            var model = new List<ExamSet1> { };
            var listSet = db.ExamSets.Where(x => x.Status == 1 && x.CreateBy==username);
            if (!string.IsNullOrEmpty(SearchString))
            {
                listSet = listSet.Where(x => x.Name.Contains(SearchString) || x.Desciption.Contains(SearchString));
            }
            foreach (var item in listSet)
            {
                var temp = new ExamSet1 { ID = item.ID, Name = item.Name, Desciption = item.Desciption };
                temp.CountQ = db.ExamQuestions.Where(x => x.IDExam == item.ID).Count();
                model.Add(temp);
            }
            return model.ToPagedList(page, pageSize);
        }
        public ExamSet ViewDetail(long id)
        {
            return db.ExamSets.Find(id);
        }
        public bool Update(ExamSet item)
        {
            try
            {
                var cate = ViewDetail(item.ID);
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
        public long Insert(ExamSet item)
        {
            db.ExamSets.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool ChangeStatus(long id)
        {
            try
            {
                var cate = db.ExamSets.Find(id);
                if (cate.Status == 0)
                {
                    cate.Status = 1;
                }
                else
                {
                    cate.Status = 0;
                }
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
