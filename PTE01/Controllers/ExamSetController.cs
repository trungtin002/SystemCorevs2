using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.View;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;
using System.IO;
using Newtonsoft.Json.Linq;

namespace PTE01.Controllers.TAM
{
    public class ExamSetController : BaseController
    {
        //
        // GET: /ExamSet/

        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ExamSetDao().ListAll1(searchString, page, pageSize,session.UserName);
            ViewBag.searchString = searchString;
            return View(model);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(ExamSet item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.EditBy = session.UserName;
            item.EditDate = DateTime.Now;
            item.Status = 1;
            item.ID = new ExamSetDao().Insert(item);
            return RedirectToAction("Edit/" + item.ID, "ExamSet");
        }
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamSetDao().ViewDetail(id);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {
                Session["FOLDERPATH_SESSION"] = "Exam/" + session.UserID;
                //var model = new ExamSetDao().ViewDetail(id);
                var ListQ = new ExamQuestionDao().ListBySet(id);
                var ListA = new List<ExamAnswer> { };
                foreach (var q in ListQ)
                {
                    ListA.AddRange(new ExamAnswerDao().ListBySet(q.ID));
                }
                ViewBag.ListQ = ListQ;
                ViewBag.ListA = ListA;
                return View(exam);
            }
            else { return Redirect(Session["CurrentLink"].ToString()); }
        }
        [HttpPost]
        public ActionResult Edit(ExamSet item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.EditBy = session.UserName;
            item.EditDate = DateTime.Now;
            new ExamSetDao().Update(item);
            return RedirectToAction("Index", "ExamSet");
        }
        [HttpPost]
        public long CreateQuestion(long IDSet)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamSetDao().ViewDetail(IDSet);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {
                var item = new ExamQuestion
                {
                    CreateBy = session.UserName,
                    CreateDate = DateTime.Now,
                    EditBy = session.UserName,
                    EditDate = DateTime.Now,
                    IDExam = IDSet,
                    Point = 1,
                    Level = 1,
                    Status = 1
                };
                return new ExamQuestionDao().Insert(item);
            }
            else
            {
                return 0;
            }           
        }
        [HttpPost]
        public long CreateAnswer(long IDQ)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamQuestionDao().ViewDetail(IDQ);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {
                var item = new ExamAnswer
                {
                    CreateBy = session.UserName,
                    CreateDate = DateTime.Now,
                    EditBy = session.UserName,
                    EditDate = DateTime.Now,
                    IDQuestion = IDQ,
                    Status = 1
                };
                return new ExamAnswerDao().Insert(item);
            }
            else
            {
                return 0;
            }
         
           
        }
       
        [HttpPost]
        public JsonResult UpdateNameQ(long id,string value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var examQ = new ExamQuestionDao().ViewDetail(id);
            var examS = new ExamSetDao().ViewDetail(examQ.IDExam);

            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            var result = false;
            if (check == true || session.UserName == examS.CreateBy)
            {
                result = new ExamQuestionDao().UpdateNameQ(id, value);
            }
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public JsonResult UpdatePointQ(long id, int value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var examQ = new ExamQuestionDao().ViewDetail(id);
            var examS = new ExamSetDao().ViewDetail(examQ.IDExam);

            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            var result = false;
            if (check == true || session.UserName == examS.CreateBy)
            {
                result = new ExamQuestionDao().UpdatePointQ(id, value);
            }
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public JsonResult UpdateImageQ(long id, string value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var examQ = new ExamQuestionDao().ViewDetail(id);
            var examS = new ExamSetDao().ViewDetail(examQ.IDExam);

            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            var result = false;
            if (check == true || session.UserName == examS.CreateBy)
            {
                result = new ExamQuestionDao().UpdateImageQ(id, value);
            }
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public JsonResult UpdateNameA(long id, string value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamAnswerDao().ViewDetail(id);

            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            var result = false;
            if (check == true || session.UserName == exam.CreateBy)
            {
                result = new ExamAnswerDao().UpdateNameA(id, value);
            }
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public JsonResult UpdateCorrectA(long id, string value)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamAnswerDao().ViewDetail(id);

            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            var result = false;
            if (check == true || session.UserName == exam.CreateBy)
            {
                int corr=0;
                if(value=="true")
                { corr = 1; }    
                result = new ExamAnswerDao().UpdateCorrectA(id, corr);
            }
            return Json(new
            {
                status = result
            });
        }
        [HttpPost]
        public int DelQ(long IDQ)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamQuestionDao().ViewDetail(IDQ);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {
                return new ExamQuestionDao().Del(IDQ);
            }
            else
            {
                return 0;
            }
        }
        [HttpPost]
        public int DelA(long IDA)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamAnswerDao().ViewDetail(IDA);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {
                return new ExamAnswerDao().Del(IDA);
            }
            else
            {
                return 0;
            }           
        }
        [HttpPost]
        public bool ChangeStatusExam(long id)
        {
            return new ExamSetDao().ChangeStatus(id);
        }
       
        //[HttpPost]
        //public string Upload(string baseData)
        //{
        //    if (HttpContext.Request.Form.AllKeys.Any())
        //    {
        //        var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //        var question = new ExamQuestion { EditBy = session.UserName, EditDate = DateTime.Now };
        //        question.Status = 1;
        //        question.Point = Int32.Parse(HttpContext.Request.Form["P"]);
        //        question.Level = Int32.Parse(HttpContext.Request.Form["L"]);
        //        question.Name = HttpContext.Request.Form["Q"];
        //        question.Img = HttpContext.Request.Form["I"];
        //        question.ID = long.Parse(HttpContext.Request.Form["ID"]);
        //        new ExamQuestionDao().Update(question);
        //        for (var i = 0; i < Int32.Parse(HttpContext.Request.Form["CountA"]); i++)
        //        {
        //            var Ans = new ExamAnswer { Status = 1, CreateBy = session.UserName, CreateDate = DateTime.Now, EditBy = session.UserName, EditDate = DateTime.Now };
        //            Ans.Correct = (HttpContext.Request.Form["C" + i] == "true") ? 1 : 0;
        //            Ans.Desciption = HttpContext.Request.Form["A" + i];
        //            Ans.ID = long.Parse(HttpContext.Request.Form["IDA" + i]);
        //            new ExamAnswerDao().Update(Ans);
        //        }
        //    }
        //    return "";
        //}
    }
}
