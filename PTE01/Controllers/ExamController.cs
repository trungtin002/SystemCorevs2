using iTextSharp.text;
using Model.Code;
using Model.Dao;
using Model.EF;
using Model.View;
using PagedList;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Mvc;
using static iTextSharp.text.pdf.AcroFields;

namespace PTE01.Controllers
{
    public class ExamController : BaseController
    {
        //
        // GET: /Exam/

        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new ExamDao().ListAllPaging(searchString, page, pageSize, session.UserName);
            ViewBag.searchString = searchString;
            ViewBag.username = session.UserName;
            return View(model);
        }
        public ActionResult IndexAchievement(long idexam, string searchString, string status, int page = 1, int pageSize = 100)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new ExamAchievementDao().ViewListPage(idexam, searchString, status, page, pageSize);
            ViewBag.SearchString = searchString;
            ViewBag.Idexam = idexam;
            ViewBag.Status = status;
            return View(model);
        }

        public ActionResult Rankings(long id)
        {
            var model = new ExamAchievementDao().GetRanking(id);
            ViewBag.Idexam = id;
            return View(model);
        }
        [HttpPost]
        public ActionResult Action1(ListString strArrayOne, long keyid, int counttime)
        {
            long idbaithi = 0;
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                int countindate = new ExamAchievementDao().CountActionInDay(keyid, session.UserName, DateTime.Today);
                if (countindate < 3)
                {
                    var daoAction = new ExamActionDao();
                    var daoAch = new ExamAchievementDao();
                    List<DetailPO> dspoline = new List<DetailPO>();
                    var baithi = new ExamAchievement();
                    baithi.IDExam = keyid;
                    baithi.CreateBy = session.UserName;
                    baithi.CreateDate = DateTime.Now;
                    baithi.Score = 0;
                    baithi.isPass = false;
                    baithi.Times = 0;
                    baithi.ExecutionTime = counttime;
                    idbaithi = daoAch.Insert(baithi);
                    foreach (var kh in strArrayOne.chuoi)
                    {
                        string[] arrListStr = kh.Split('$');
                        long idQue = Convert.ToInt64(arrListStr[0]);
                        long idAns = Convert.ToInt32(arrListStr[1]);

                        var cautraloi = new ExamAction();
                        cautraloi.IDExam = keyid;
                        cautraloi.IDQue = idQue;
                        cautraloi.Answer = idAns;
                        cautraloi.TimeID = idbaithi;
                        daoAction.Insert(cautraloi);
                    }
                    int diemthi = 0;
                    bool passed = false;
                    int lanthi = daoAch.LastTimeAction(keyid, session.UserName);
                    var dethi = new ExamDao().ViewDetail(keyid);
                    var listA = daoAction.GetListAns(idbaithi);
                    var listB = new ExamAnswerDao().GetListAns(dethi.IDExamSet);
                    foreach (var item in listB)
                    {
                        var temp = listA.Where(x => x.ID == item.ID).FirstOrDefault();
                        if (temp != null && temp.Name == item.Name)
                        { diemthi = diemthi + item.Value; }
                    }
                    if (diemthi >= dethi.Benchmark)
                    { passed = true; }
                    daoAch.UpdatePoint(idbaithi, diemthi, passed, lanthi);
                    TempData["Message"] = "1:Lưu thành công";
                }
                else
                {
                    TempData["Message"] = "0:Bạn đã thực hiện 3 lần trong 1 ngày. Hãy thử lại vào ngày mai nhé";
                    return Redirect(Session["CurrentLink"].ToString());
                }
            }
            catch
            {
                TempData["Message"] = "0:Lưu thất bại";
            }
            return RedirectToAction("Ketqua", "Exam", new { @id = idbaithi });
        }


        public ActionResult Action1(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            int countindate = new ExamAchievementDao().CountActionInDay(id, session.UserName, DateTime.Today);
            if (countindate < 3)
            {
                if (new ExamDao().CheckTimeToTake(id, session.UserName))
                {
                    // Kiểm tra phía Server xem người dùng đã xem hết tài liệu chưa
                    var examDao = new ExamDao();
                    if (!examDao.CheckAllDocumentsRead(id, session.UserName))
                    {
                        TempData["Message"] = "0:Bạn chưa đọc hết các tài liệu hoặc video yêu cầu của bài thi này!";
                        return Redirect(Session["CurrentLink"]?.ToString() ?? "/Exam/Index");
                    }

                   
                    var exam = examDao.ViewDetail(id);
                    var ListQ = new ExamQuestionDao().ListBySet(exam.IDExamSet);
                    var ListA = new List<ExamAnswer> { };
                    foreach (var q in ListQ)
                    {
                        ListA.AddRange(new ExamAnswerDao().ListBySet(q.ID));
                    }
                    ViewBag.exam = exam;
                    ViewBag.ListQ = ListQ;
                    ViewBag.ListA = ListA;
                    return View();
                }
                else
                {
                    return Redirect(Session["CurrentLink"].ToString());
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn đã thực hiện 3 lần trong 1 ngày. Hãy thử lại vào ngày mai nhé";
                return Redirect(Session["CurrentLink"].ToString());
            }

        }

        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            ViewBag.quyenPublic = check;
            ViewBag.listDoc = new DocumentDao().ListAll();
            try
            {
                ViewBag.ListSet = new ExamSetDao().ListAllByUser(session.UserName);
            }
            catch
            {
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(Exam item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            item.CreateBy = session.UserName;
            item.CreateDate = DateTime.Now;
            item.EditBy = session.UserName;
            item.EditDate = DateTime.Now;
            if (item.StartDate.Year == 1)
            {
                item.StartDate = DateTime.Now;
            }
            if (item.EndDate.Year == 1)
            {
                item.EndDate = DateTime.Now;
            }
            new ExamDao().Insert(item);
            return Redirect(Session["CurrentLink"].ToString());
        }
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamDao().ViewDetail(id);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            ViewBag.quyenPublic = check;
            ViewBag.listDoc = new DocumentDao().ListAll();
            if (check == true || session.UserName == exam.CreateBy)
            {
                try
                {
                    ViewBag.ListSet = new ExamSetDao().ListAllByUser(session.UserName);

                }
                catch
                {
                }
                var model = new ExamDao().ViewDetail(id);
                return View(model);
            }
            else { return Redirect(Session["CurrentLink"].ToString()); }

        }

        [HttpPost]
        public ActionResult Edit(Exam item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var exam = new ExamDao().ViewDetail(item.ID);
            var check = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (check == true || session.UserName == exam.CreateBy)
            {


                item.EditBy = session.UserName;
                item.EditDate = DateTime.Now;
                new ExamDao().Update(item);
                TempData["Message"] = "1:Câu Hỏi đã Lưu thành công";
                return Redirect(Session["CurrentLink"].ToString());
            }
            else { return Redirect(Session["CurrentLink"].ToString()); }
        }
        public ActionResult KetQua(long id)
        {
            ViewBag.info = new ExamAchievementDao().ViewDetail(id);
            return View();

        }

    }
}
