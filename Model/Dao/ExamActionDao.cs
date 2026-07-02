using Model.EF;
using Model.View;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.Dao
{
    public class ExamActionDao
    {
        DataAccess db = null;
        public ExamActionDao()
        {
            db = new DataAccess();
        }
        public List<BaseView4> GetListAns(long timeid)
        {
            var temp1 = (from a in db.ExamActions
                         where a.TimeID == timeid                         
                         select new BaseView4
                         {
                             ID = a.IDQue,
                             Name=a.Answer.ToString(),
                         }).ToList();
          var temp2= temp1.GroupBy(g => new { g.ID }).Select(g => new BaseView4 {ID= g.Key.ID, Name = string.Join(",", g.Select(i => i.Name).ToArray()) });       
          return temp2.ToList();
        }
        public long Insert(ExamAction item)
        {
            db.ExamActions.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public List<ExamAction> ListAll(string user)
        {
            return db.ExamActions.ToList();
        }
        public ExamAction ViewDetail(long id)
        {
            return db.ExamActions.Find(id);
        }
        //public List<ExamActionUser> GetByUser(string user)
        //{
        //    var examAchievementDao = new ExamAchievementDao();
        //    var examDao = new ExamDao();
        //    var collection = db.ExamActions.Where(x => x.CreateBy == user).GroupBy(x => x.IDExam);
        //    var model = new List<ExamActionUser> { };
        //    foreach (var item in collection)
        //    {
        //        var check = examAchievementDao.CheckPass(item.Key, user);
        //        var temp = new ExamActionUser { IDExam = item.Key };
        //        temp.isPass = check.isPass;
        //        temp.CountAction = GetTimes(item.Key, user);
        //        temp.Score = check.Score;
        //        temp.NameExam = examDao.ViewDetail(item.Key).Name;
        //        temp.TimeID = check.IDTime;
        //        model.Add(temp);
        //    }
        //    return model;
        //}
        //public int GetTimes(long IDE, string user)
        //{
        //    return db.ExamActions.Where(x => x.IDExam == IDE && x.CreateBy == user).GroupBy(x => x.TimeID).Count();
        //}
        //public List<int> GetPointOnTime(long IDTime)
        //{
        //    List<int> ListInt = new List<int>(new int[] { 0, 0 });
        //    foreach (var item in db.ExamActions.Where(x => x.TimeID == IDTime).GroupBy(x => x.IDQue))
        //    {
        //        var ListATrue = new ExamAnswerDao().ListTrue(item.Key).Select(x => x.ID).ToList();
        //        ListATrue.Sort();
        //        var ListA = db.ExamActions.Where(x => x.IDQue == item.Key && x.TimeID == IDTime).Select(x => x.Answer).ToList();
        //        ListA.Sort();
        //        if (Enumerable.SequenceEqual(ListATrue, ListA))
        //        {
        //            ListInt[0] += new ExamQuestionDao().GetPoint(item.Key);
        //            ListInt[1] += item.FirstOrDefault(x => x.IDQue == item.Key).Time;
        //        }
        //    }
        //    return ListInt;
        //}

    }
}
