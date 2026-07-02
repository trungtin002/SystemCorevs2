using Model.Code;
using Model.Dao;
using Model.EF;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace PTE01.Controllers
{
    public class M4MRequestController : Controller
    {
        //
        // GET: /M4MRequest/
        public ActionResult Index(string pendingTBP, string pendingTBPC,string searchString, string type, string type1, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            ViewBag.SearchString = searchString; ViewBag.Type = type; ViewBag.Type1 = type1;
            ViewBag.pendingTBP = pendingTBP; ViewBag.PendingTBPC = pendingTBPC;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove2", session.UserName);
            ViewBag.check = check;
            var request = new M4MRequestDao();
            IEnumerable<M4MRequest1> model = null;
            if (!string.IsNullOrEmpty(pendingTBP))
            {
                model = request.GetTBPPending(pendingTBP, page, pageSize);
                return View(model);
            }
            if (!string.IsNullOrEmpty(pendingTBPC))
            {
                model = request.GetTBPCPending(pendingTBPC, page, pageSize);
                return View(model);
            }
            model = request.GetAllIndex(searchString, type, type1, page, pageSize, session.UserID, session.UserName);
            if (model != null)
            {
                foreach (var item in model)
                {
                    item.TotalCompleteTask = new TaskDao().CountDoneType("4M", item.ID);
                    item.TotalTask = new TaskDao().CountAllType("4M", item.ID);
                    item.ApproveTBPs = request.TBPsChecked(item.PerGroup,item.ID);
                }
            }
            return View(model);
        }
        public ActionResult IndexShow( string searchString ,int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            ViewBag.SearchString = searchString; 
            var request = new M4MRequestDao();
            IEnumerable<M4MRequest1> model = null;
           
            model = request.GetAllIndexShow(searchString,page, pageSize);
            if (model != null)
            {
                foreach (var item in model)
                {
                    item.TotalCompleteTask = new TaskDao().CountDoneType("4M", item.ID);
                    item.TotalTask = new TaskDao().CountAllType("4M", item.ID);
                    item.ApproveTBPs = request.TBPsChecked(item.PerGroup, item.ID);
                }
            }
            return View(model);
        }
        public ActionResult IndexSendMail(string searching, int page = 1, int pageSize = 20)
        {
            var model = new M4MRequestDao().GetSendNotification(page,pageSize);
            var group = new PersonalGroupDao().ListAll();
            ViewBag.Group = group.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            return View(model);
        }
        [HttpPost]
        public ActionResult PublishList(string listDep, List<long> docsID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove2", session.UserName);
            if (check)
            {
                var result = new M4MRequestDao().SendMailPublish(listDep, docsID, session.UserName, "[SYSTEM CORE] THÔNG BÁO THAY ĐỔI 4M");
                TempData["Message"] = "1:Gửi thông báo thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thực hiện thao tác này";
            }
            return Redirect("/DocumentCoreOfficial/Index2");
        }
        public ActionResult Create()
        {

            var items = new ItemDao().ListNameProduct();
            ViewBag.Items = items.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var cus = new CRMCustomerDao().ListAllFullName();
            ViewBag.Cus = cus.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var model = new M4MRequestCreate();
            model.ExpectedDate = DateTime.Now;
            return View(model);


        }
        [HttpPost]
        public ActionResult Create(M4MRequestCreate model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var request = new M4MRequestDao();
            var result = request.Create(model, session.UserID);
            request.SendMailTBP(result.Item1, "Tạo phiếu thay đổi 4M");
            return RedirectToAction("Index", "M4MRequest");

        }
        //chỉnh sửa Detail
        [HttpGet]
        public ActionResult Detail(long id)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var group = new PersonalGroupDao().ListAll();
            ViewBag.Group = group.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var userGroup = new PersonalDao().ViewDetail(session.UserID).GroupID;
            var permission = new PermissionDao().CheckPermissionPRO("4MQuestionQMS", session.UserName);
            var cus = new CRMCustomerDao().ListAllFullName();
            ViewBag.Cus = cus.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            var model = new M4MRequestDao().FindM4MRequest(id);

            var selectedGroupItems = new M4MRequestDao().ListPerGroup(model.PerGroup);
            var selectedPerGroup = new List<string>();
            if (permission || session.UserID == model.CreateBy)
            {
                selectedPerGroup = selectedGroupItems;
            }
            else
            {
                var matchedGroups = new List<string>();
                foreach (var groupId in selectedGroupItems)
                {
                    var groupDetail = new PersonalGroupDao().ViewDetail(long.Parse(groupId));
                    if (groupDetail != null && groupDetail.Sep2 == session.UserID)
                    {
                        matchedGroups.Add(groupId);
                    }
                }

                if (matchedGroups.Any())
                {
                    selectedPerGroup = matchedGroups;
                }
                else
                {
                    selectedPerGroup = new List<string>();
                }
            }
            ViewBag.SelectedPerGroup = selectedPerGroup;

            var list = new ItemDao().FindFullName(model.ItemID);
            ViewBag.Products = list.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name,
                Selected = x.ID == model.ItemID
            }).ToList();

            ViewBag.RequestCreateBy = model.CreateBy;
            ViewBag.App3 = model.Approve3;
            var questions = new M4MQuestionDao().GetQuestionsByRequestPergroup(id);
            ViewBag.Questions = questions;
            var propose = new M4MProposeDao().GetAll(id, session.UserName, userGroup);
            ViewBag.Propose = propose;

            return View(model);

        }
        [HttpPost]
        public ActionResult Edit(M4MRequestDetail model, long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var request = new M4MRequestDao().FindM4MRequest(id);
            if (session.UserID == request.CreateBy)
            {
                var result = new M4MRequestDao().UpdateM4MRequest(model, id);
                if (result)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Đã được duyệt không thể sửa"; }
                return RedirectToAction("Index", "M4MRequest");
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpPost]
        public ActionResult CreatePer(string Pergroup, long id)
        {
            var result = new M4MRequestDao().CreatePer(Pergroup, id);
            return Json(new { status = true });

        }
        [HttpPost]
        public ActionResult FileMeeting(HttpPostedFileBase FileMeeting, long id)
        {
            var request = new M4MRequestDao().FileMeeting(id, FileMeeting);
            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpPost]
        public ActionResult FileProof(HttpPostedFileBase FileRecord, HttpPostedFileBase File3Lot, long id)
        {
            var request = new M4MRequestDao().FileProof(FileRecord, File3Lot, id);
            return Redirect(Session["CurrentLink"].ToString());

        }
        [HttpPost]
        public ActionResult DeleteRequest(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var request = new M4MRequestDao().FindM4MRequest(id);
            if(session.UserID == request.CreateBy)
            {
                var result = new M4MRequestDao().Delete(id);
                if (result)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Không thể xóa đã có người duyệt";
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không phải người tạo phiếu này";
            }
            return RedirectToAction("Index", "M4MRequest");
        }
        [HttpPost]
        public ActionResult CheckAudit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove2", session.UserName);
            if (check)
            {
                new M4MRequestDao().CheckAudit(id);
                TempData["Message"] = "1: Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thực hiện thao tác này";
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult ChangeStageChart(string selectedStage = "Tất cả", int? year = null)
        {
            int selectedYear = year ?? DateTime.Now.Year;

            var model = new M4MRequestDao().GetStageReports(selectedYear, selectedStage);
            var model1 = new M4MRequestDao().GetMonthlyApprovalReports(year);
            ViewBag.Year = year;
            ViewBag.StageReports = model;
            ViewBag.SelectedStage = selectedStage;
            ViewBag.SelectedYear = selectedYear;

            return View(model1);
        }
        [HttpPost]
        public ActionResult Approve1(long id, string AdditionalInfo, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string createby = new M4MRequestDao().ViewDetail(id).CreateBy;      
            var createbygroup = new PersonalDao().ViewDetail(createby).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var createrBGD = new PersonalGroupDao().ViewDetail(createbygroup).Sep3;           
            if (session.UserID == createrTBP || session.UserID==createrBGD)
            {
                var model = new M4MRequestDao().Approve1(session.UserName, id, type);
                if (model)
                {
                    new M4MRequestDao().AdditionalInfo(AdditionalInfo, id);
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:QA đã duyệt hoặc chưa ghi chú khi từ chối";
                }                
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này ";                
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public JsonResult NoteApprove1(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            string createby = new M4MRequestDao().ViewDetail(id).CreateBy;
            var createbygroup = new PersonalDao().ViewDetail(createby).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var createrBGD = new PersonalGroupDao().ViewDetail(createbygroup).Sep3;
            if (session.UserID == createrTBP || session.UserID == createrBGD)
            {
                var model = new M4MRequestDao().NoteApprove1(id, note);
                
                    TempData["Message"] = "1:Thao tác thành công";

            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult Approve2(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove2", session.UserName);
            if (check)
            {
                var model = new M4MRequestDao().Approve2(session.UserName, id, type);
                if (model)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Cấp sau đã duyệt hoặc chưa ghi chú khi từ chối";
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này hoặc chưa ghi chú khi từ chối";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public JsonResult NoteApprove2(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove2", session.UserName);
            if (check)
            {
                new M4MRequestDao().NoteApprove2(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult Approve3(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove3", session.UserName);
            if (check)
            {
                var model = new M4MRequestDao().Approve3(session.UserName, id, type);
                if (model)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0: Cấp sau đã duyệt hoặc chưa ghi chú khi từ chối";
                }               
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này hoặc chưa ghi chú khi từ chối";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult NoteApprove3(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove3", session.UserName);
            if (check)
            {
                new M4MRequestDao().NoteApprove3(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return RedirectToAction("Detail", new { id = id });

        }
        [HttpPost]
        public ActionResult Approve4(long id, string judge1, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove4", session.UserName);
            var resquest = new M4MRequestDao();
            if (check)
            {
                var model = resquest.Approve4(session.UserName, id, type);
                if (model)
                {
                    var judge = resquest.Judge(id, judge1);
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Cấp sau đã duyệt, cấp trước chưa duyệt hoặc chưa ghi chú khi từ chối";
                }               
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này hoặc chưa ghi chú khi từ chối";
            }
            return Json(new
            {
                status = true
            });
        }

        [HttpPost]
        public JsonResult UpdateAddEvidence(long id, bool addEvidence)
        {
            var result = new M4MRequestDao().UpdateAddEvidence(id, addEvidence);
            return Json(new { success = result });
        }
        [HttpPost]
        public JsonResult UpdateAdd3Lot(long id, bool add3Lot)
        {
            var result = new M4MRequestDao().UpdateAdd3Lot(id, add3Lot);
            return Json(new { success = result });
        }
        [HttpPost]
        public ActionResult NoteApprove4(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove4", session.UserName);
            if (check)
            {
                new M4MRequestDao().NoteApprove4(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return RedirectToAction("Detail", new { id = id });

        }
        [HttpPost]
        public ActionResult Approve5(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove5", session.UserName);
            if (check)
            {
                var model = new M4MRequestDao().Approve5(session.UserName, id, type);
                if (model)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0: Cấp sau đã duyệt hoặc chưa ghi chú khi từ chối";
                }               
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này hoặc chưa ghi chú khi từ chối";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult NoteApprove5(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove5", session.UserName);
            if (check)
            {
                new M4MRequestDao().NoteApprove5(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return RedirectToAction("Detail", new { id = id });

        }
        [HttpPost]
        public ActionResult Approve6(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove6", session.UserName);
            if (check)
            {
                var model = new M4MRequestDao().Approve6(session.UserName, id, type);
                if (model)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Bạn không có quyền này hoặc chưa ghi chú khi từ chối";
                }               
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";               
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult NoteApprove6(long id, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("4MApprove6", session.UserName);
            if (check)
            {
                new M4MRequestDao().NoteApprove6(id, note);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
            }
            return RedirectToAction("Detail", new { id = id });
        }
        [HttpPost]
        public JsonResult FindFullNameVT(string name)
        {
            List<Model.View.Dropdownlist2> model = new ItemDao().FindFullName(name).ToList();
            return Json(new
            {
                status = new JavaScriptSerializer().Serialize(model)
            });

        }
        [HttpGet]
        public ActionResult ListTbpsPending()
        {

            var m4MRequest = new M4MRequestDao().GetListM4M();
            var TBPs = new DocumentCoreDao().GetListTBP();
            var model = new M4MRequestDao().CountPendingTBPs(TBPs, m4MRequest);
            var result = new M4MRequestDao().TbpPending(TBPs,model);
            return View(result);
        }
        public ActionResult Unfinish(string DepId, int? type)
        {
            var model = new M4MRequestDao();
            ViewBag.listGroup = new PersonalGroupDao().ListAllBP();
            ViewBag.listUser = new PersonalDao().ListAllUser();
            ViewBag.DepId = DepId; ViewBag.Type = type;
            return View();
        }
        public ActionResult PendingCreateBy(string searching, int page = 1, int pageSize = 40)
        {
            var model = new M4MRequestDao().GetCreatePending(searching,page,pageSize);
            ViewBag.searching = searching;
            return View(model);
        }
    }
}
