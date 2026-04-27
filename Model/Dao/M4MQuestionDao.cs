using Model.EF;
using Model.View;
using Org.BouncyCastle.Asn1.Tsp;
using Org.BouncyCastle.Ocsp;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class M4MQuestionDao
    {
        DataAccess db = null;
        public M4MQuestionDao()
        {
            db = new DataAccess();
        }
        public M4MQuestion FindQuestion(long id)
        {
            return db.M4MQuestions.Find(id);
        }
        public bool CheckTBP(string user)
        {
            var check = db.PersonalGroups.FirstOrDefault(x=>x.Sep2 == user);
            if (check != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CreateQuestion(long perid, string content, string user)
        {
            var question = new M4MQuestion();
            question.Question = content;
            question.CreateDate = DateTime.Now;
            question.CreateBy = user;
            question.Status = true;
            question.PerGroupID = perid;
            db.M4MQuestions.Add(question);
            db.SaveChanges();
            return true;
        }
        public bool DeleteQuestion(long questionId)
        {
            var question = db.M4MQuestions.FirstOrDefault(x => x.ID == questionId);
            question.Status = false;
            db.SaveChanges();
            return true;
        }
        public bool StopDate(long questionId)
        {
            var question = FindQuestion(questionId);
            if(question.StopDate == null) {question.StopDate = DateTime.Now; }
            else { question.StopDate = null; }
            db.SaveChanges();
            return true;
        }
        public IEnumerable<M4MQuestionIndex> GetAllQuestions(string searching,long? type, int page, int pageSize) 
        {
            var question = (from q in db.M4MQuestions
                            join g in db.PersonalGroups on q.PerGroupID equals g.ID
                            join u in db.Users on q.CreateBy equals u.Username
                            join p in db.Personals on u.CodeID equals p.ID
                            orderby q.ID descending
                            select new M4MQuestionIndex
                            {
                                ID = q.ID,
                                Question = q.Question,
                                GroupName = g.Name,
                                GroupId = g.ID,
                                Status = q.Status,
                                CreateBy = q.CreateBy,
                                CreateDate = q.CreateDate,
                                CreateImage = p.Image,
                                CreateName = p.Name,
                                StopDate = q.StopDate,
                            }).ToList();
            if (!string.IsNullOrEmpty(searching)) 
            {
                question = question.Where(x=>x.Question.Trim().Contains(searching)).ToList();
            }
            if(type != null)
            {
                question = question.Where(x => x.GroupId == type).ToList();
            }
            return question.ToPagedList(page,pageSize);
        }
        public IEnumerable<M4MQuestion1> GetQuestionsByRequestPergroup(long requestId)
        {
            var request = db.M4MRequests.FirstOrDefault(r => r.ID == requestId );
            if (request == null || string.IsNullOrWhiteSpace(request.PerGroup))
                return new List<M4MQuestion1>();
            var groupIds = request.PerGroup.Split(',').Select(long.Parse).ToList();
            var questions = (from q in db.M4MQuestions
                        join g in db.PersonalGroups on q.PerGroupID equals g.ID
                        let check = (from ck in db.M4MChecks
                                     where ck.QuestionID == q.ID && ck.RequestID == requestId
                                     select ck).FirstOrDefault()
                             where groupIds.Contains(q.PerGroupID)
                         && (q.StopDate == null || q.StopDate >= request.SaveDepDate)
                        && DbFunctions.TruncateTime(q.CreateDate) <= DbFunctions.TruncateTime(request.SaveDepDate.Value)
                             select new M4MQuestion1
                        {
                            RequestId = requestId,
                            ID = q.ID,
                            GroupName = g.Name,
                            Question = q.Question,
                            Status = q.Status,
                            PerGroupID = q.PerGroupID,
                            Check = check != null ? (bool?)check.CheckQuestion : null
                        }).ToList();
            return questions;
        }
    }
}
