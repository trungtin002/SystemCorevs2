using Model.Code;
using Model.Dao;
using Model.EF;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class M4MCheckController : Controller
    {
        // GET: /M4MCheck/

        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CheckYesNo(long questionId, bool yesno, long requestId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var question = new M4MQuestionDao().CheckTBP(session.UserID);
            if (question)
            {
                var check = new M4MCheckDao().CheckYesNo(questionId, yesno, requestId, session.UserName);

                if (check)
                { 
                    return Json(new
                    {
                        status = true,
                        message = "Thao tác thành công"
                    });
                }
                else
                {
                    return Json(new
                    {
                        status = false,
                        message = "Thao tác thất bại"
                    });
                }

            }
            else
            {
                return Json(new
                {
                    status = false,
                    message = "Bạn không thuộc phòng ban này"
                });
            }
           
        }
        [HttpPost]
        public ActionResult SubmitAnswers(long requestId, List<M4MCheck1> answers)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var question = new M4MQuestionDao().CheckTBP(session.UserID);
            if (question)
            {
                try
                {
                    foreach (var a in answers)
                    {
                        new M4MCheckDao().CheckYesNo(a.QuestionId, a.YesNo, requestId, session.UserName);
                    }

                    return Json(new { status = true, message = "Đã lưu tất cả câu trả lời." });
                }
                catch (Exception ex)
                {
                    return Json(new { status = false, message = "Lỗi: " + ex.Message });
                }
            }
            else
            {
                return Json(new { status = false, message = "Lỗi"});
            }
        }
    }
}
