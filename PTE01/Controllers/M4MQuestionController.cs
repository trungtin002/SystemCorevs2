using Model.Code;
using Model.Dao;
using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class M4MQuestionController : Controller
    {
        //
        // GET: /M4MQuestion/

        public ActionResult Index(string searching,long? type, int page=1, int pageSize=20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;

                var group = new PersonalGroupDao().ListAll();
                ViewBag.Group = group.Select(x => new SelectListItem
                {
                    Value = x.ID.ToString(),
                    Text = x.Name
                });
                ViewBag.Type = type.ToString(); 
                ViewBag.Searching = searching;  
                var model = new M4MQuestionDao().GetAllQuestions(searching, type,page, pageSize);
                return View(model);

        }
        [HttpPost]
        public ActionResult Create(long perid, string content)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var permission = new PermissionDao().CheckPermissionPRO("4MQuestionQMS", session.UserName);
            if (permission)
            {
                var model = new M4MQuestionDao().CreateQuestion(perid, content, session.UserName);
                if (model)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Bạn không có quyền này!!!"; }
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return Redirect(Session["CurrentLink"].ToString());
            }

        }
       
        [HttpPost]
        public ActionResult StopDate(long questionId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var permission = new PermissionDao().CheckPermissionPRO("4MQuestionQMS", session.UserName);
            if (permission) 
            {
                var model = new M4MQuestionDao().StopDate(questionId);
                if (model)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Thao tác lỗi!!!"; }
            }
            else
            { TempData["Message"] = "0:Không có quyền thao tác này"; }
            return Redirect(Session["CurrentLink"].ToString());
        }
    }
}
