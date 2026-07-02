using Model.Code;
using Model.Dao;
using Model.EF;
using System;
using System.Linq;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class M4MProposeController : Controller
    {
        //
        // GET: /M4MPropose/

        public ActionResult Index(long id, bool? isPartial)
        {

            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            ViewBag.IsPartial = isPartial ?? false;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var userGroup = new PersonalDao().ViewDetail(session.UserID).GroupID;
            ViewBag.Dep = userGroup;
            var user = new UserDao().ListAllUser2();
            ViewBag.Users = user;
            var request = new M4MRequestDao().FindAll(id);
            ViewBag.Request = request;
            var proposes = new M4MProposeDao().GetAllR(id);
            ViewBag.Proposes = proposes;
            var model = new M4MProposeDao().GetAllIndex(id);
            return View(model);
        }
        [HttpGet]
        public ActionResult ExperimentResult(long id, bool? isPartial)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = Session[CommonConstants.USER_SESSION];
            ViewBag.user = session;
            ViewBag.IsPartial = isPartial ?? false;
            var request = new M4MRequestDao().FindAll(id);
            ViewBag.request = request;
            var group = new PersonalGroupDao().ListAll();
            ViewBag.Group = group.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var model = new M4MProposeDao().GetExperiment(id);
            
            return View(model);
        }
        [HttpPost]
        public ActionResult CreatePropose(string contentPropose,long perGroup2, long requestId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var propose = new M4MProposeDao().CreatePropose(contentPropose, perGroup2, requestId, session.UserName);
            if (propose)
            { TempData["Message"] = "1:Thao tác thành công"; }
            else
            { TempData["Message"] = "0:Thao tác thất bại!!!"; }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult DeletePropose(long proposeId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var propose = new M4MProposeDao().FindPropose(proposeId);
            if (propose.CreateBy == session.UserName)
            {
                var propose1 = new M4MProposeDao().DeletePropose(proposeId);
                if (propose1)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Thao tác thất bại!!!"; }
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return Redirect(Session["CurrentLink"].ToString());
            }
        }
        [HttpPost]
        public ActionResult CreateTask(Task model, long proposeId, long requestId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("4MCreateTask",session.UserName);
            if (quyen)
            {
                var result = new M4MProposeDao().AddTask(model, proposeId, session.UserName, requestId);
                if (result)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại: đã được duyệt hoặc chưa xác nhận";
                }
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult DeleteTask(long taskId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var task = new TaskDao().ViewDetail(taskId);
            if (task.CreateBy == session.UserName)
            {
                var result = new M4MProposeDao().DeleteTask(taskId);
                if (result)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại: đã được duyệt hoặc chưa xác nhận";
                }
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult UpdateAcceptQA(bool acceptQA, long id)
        {
            var model = new M4MProposeDao().AccpectQA(id, acceptQA);
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult SendMail(long id, string perGroup8)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var permission = new PermissionDao().CheckPermissionPRO("4MQuestionQMS", session.UserName);
            if (permission)
            {
                var request = new M4MRequestDao().InsertPerGroup1(perGroup8, id);
                var model = new M4MProposeDao().SendMail(id, "[TEST SYSTEM] Thông báo thay đổi 4M");
                TempData["Message"] = "1:Thao tác thành công";
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return Redirect(Session["CurrentLink"].ToString());
            }
        }
    }
}
