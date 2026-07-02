using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;

namespace PTE01.Controllers
{
    public class SoftwareRequestController : BaseController
    {
        private readonly SoftwareRequestDao _dao;

        public SoftwareRequestController()
        {
            _dao = new SoftwareRequestDao();
        }

        /// <summary>
        /// Trang danh sách yêu cầu phần mềm có lọc và phân trang
        /// </summary>
        public ActionResult Index(string searchString, int? status, int page = 1, int pageSize = 15)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            
            var list = _dao.GetListPaged(searchString, status, page, pageSize);

            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.TotalRows = list.TotalItemCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(list);
        }

        /// <summary>
        /// Trang chi tiết yêu cầu phần mềm
        /// </summary>
        public ActionResult Details(long id)
        {
            var model = _dao.GetById(id);
            if (model == null)
            {
                return HttpNotFound();
            }
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.CurrentUser = session.UserName;
            ViewBag.UserLevel = session.Level;

            // Phân quyền được xử trị tại Controller và truyền xuống View (Separation of Concerns)
            ViewBag.IsCreator = model.CreateBy != null && model.CreateBy.Equals(session.UserName, StringComparison.OrdinalIgnoreCase);
            ViewBag.IsTBP = _dao.CheckIsTbp(model.CreateBy, session.UserName);
            ViewBag.IsITManager = _dao.CheckIsItManager(session.UserName);
            ViewBag.IsDev = _dao.CheckIsDev(model.Implementer, session.UserName);

            // Lấy danh sách Dev từ Permission "ListDEV"
            var devList = new PermissionDao().GetListPermissionPRO("ListDEV");
            ViewBag.DevList = new SelectList(devList, "ID", "Name");

            var checkApprove = new PermissionDao().CheckPermissionPRO("ApproveDev", session.UserName);
            ViewBag.CheckApp = checkApprove;

            // Tra cứu thông tin người yêu cầu (Mã số nhân viên -> Tên đầy đủ)
            string requesterCode = model.RequestedBy;
            if (string.IsNullOrEmpty(requesterCode))
            {
                var creatorUser = new UserDao().GetById(model.CreateBy);
                requesterCode = creatorUser != null ? creatorUser.CodeID : "";
            }

            if (!string.IsNullOrEmpty(requesterCode))
            {
                var personal = new PersonalDao().ViewDetail(requesterCode);
                ViewBag.RequesterName = personal != null ? personal.Name + " (" + requesterCode + ")" : requesterCode;
            }
            else
            {
                ViewBag.RequesterName = model.CreateBy;
            }

            // Lấy danh sách toàn bộ nhân viên để hiển thị select dropdown chọn người yêu cầu
            var personalList = new PersonalDao().DropdrowlistAllPersonal();
            string selectedVal = string.IsNullOrEmpty(model.RequestedBy) ? requesterCode : model.RequestedBy;
            ViewBag.PersonalList = new SelectList(personalList, "ID", "Name", selectedVal);

            return View(model);
        }

        /// <summary>
        /// Trang tạo mới yêu cầu phần mềm (GET)
        /// </summary>
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ViewBag.Creator = new PersonalDao().ViewDetail(session.UserID);
            return View();
        }

        /// <summary>
        /// POST: Tạo yêu cầu phần mềm (BƯỚC 1)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SoftwareRequest model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            
            if (ModelState.IsValid)
            {
                long id = _dao.CreateRequest(model, session.UserName);
                if (id > 0)
                {
                    TempData["Message"] = "1:Lưu thành công";
                    return RedirectToAction("Index");
                }
            }

            TempData["Message"] = "0:Lưu thất bại";
            ViewBag.Creator = new PersonalDao().ViewDetail(session.UserID);
            return View(model);
        }

        /// <summary>
        /// POST: TBP Duyệt (BƯỚC 2)
        /// </summary>
        [HttpPost]
        public ActionResult ApproveStep2(long id, bool isApproved, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.ApproveStep2(id, isApproved, note, session.UserName);
            
            if (result)
            {
                TempData["Message"] = isApproved ? "1:Đã phê duyệt yêu cầu" : "1:Đã từ chối yêu cầu";
            }
            else
            {
                TempData["Message"] = "0:Phê duyệt thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: TBP IT Duyệt, Giao Dev & Chốt ước tính (BƯỚC 3 - tích hợp từ bước 4 cũ)
        /// </summary>
        [HttpPost]
        public ActionResult ApproveStep3(long id, bool isFeasible, string devId, string note,
            int? estimateHour, decimal? totalCost, string costDesc,
            HttpPostedFileBase requirementFile, DateTime? definiteDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            // Gọi DAO xử lý phê duyệt và lưu ước tính cùng lúc (nếu khả thi)
            bool result = _dao.ApproveStep3WithEstimate(id, isFeasible, devId, note,
                estimateHour, totalCost, costDesc, requirementFile, definiteDate, session.UserName);

            if (result)
            {
                TempData["Message"] = isFeasible ? "1:Xác nhận khả thi, giao Dev & chốt ước tính thành công" : "1:Xác nhận không khả thi (Hủy yêu cầu)";
            }
            else
            {
                TempData["Message"] = "0:Phê duyệt thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: Lưu khảo sát và thông số ước tính (BƯỚC 3)
        /// </summary>
        [HttpPost]
        public ActionResult SaveEvaluationStep3(long id, string devId, int? estimateHour, decimal? totalCost, string costDesc, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.SaveEvaluationStep3(id, devId, estimateHour, totalCost, costDesc, note, session.UserName);

            if (result)
            {
                TempData["Message"] = "1:Ghi nhận khảo sát và ước tính thành công";
            }
            else
            {
                TempData["Message"] = "0:Ghi nhận khảo sát thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: IT Manager phê duyệt thực hiện (BƯỚC 4)
        /// </summary>
        [HttpPost]
        public ActionResult ApproveStep4(long id, bool isFeasible, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.ApproveStep4(id, isFeasible, note, session.UserName);

            if (result)
            {
                TempData["Message"] = isFeasible ? "1:Đã phê duyệt yêu cầu thực hiện thành công" : "1:Đã từ chối thực hiện yêu cầu (Không khả thi)";
            }
            else
            {
                TempData["Message"] = "0:Phê duyệt thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }


        /// <summary>
        /// POST: Dev cập nhật khảo sát & ước tính chốt Ngày dự kiến (BƯỚC 4) (không ép buộc nhập hết và hỗ trợ đính kèm file)
        /// </summary>
        [HttpPost]
        public ActionResult UpdateEstimateStep4(long id, int? estimateHour, decimal? totalCost, string costDesc, HttpPostedFileBase requirementFile, DateTime? definiteDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.UpdateEstimateStep4(id, estimateHour, totalCost, costDesc, requirementFile, definiteDate, session.UserName);

            if (result)
            {
                TempData["Message"] = "1:Cập nhật thông số khảo sát thành công";
            }
            else
            {
                TempData["Message"] = "0:Cập nhật thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: Ký phê duyệt song phương (BƯỚC 4 - tích hợp cập nhật file và ngày dự kiến hoàn thành)
        /// </summary>
        [HttpPost]
        public ActionResult ApproveStep5(long id, bool isApproved, string note,
            HttpPostedFileBase requirementFile, DateTime? definiteDate)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            // Gọi DAO xử lý ký song phương và cập nhật file/ngày dự kiến (nếu có)
            bool result = _dao.ApproveStep5WithFileDate(id, isApproved, note,
                requirementFile, definiteDate, session.UserName);

            if (result)
            {
                TempData["Message"] = isApproved ? "1:Đã xác nhận đồng ý" : "1:Đã từ chối (Chuyển về Hủy/Sửa)";
            }
            else
            {
                TempData["Message"] = "0:Xác nhận thất bại hoặc bạn không có quyền duyệt ở bước này";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: Dev thực hiện xong & cập nhật chi phí thực tế (BƯỚC 6)
        /// </summary>
        [HttpPost]
        public ActionResult ImplementStep6(long id, int actualTime, decimal actualMoney, DateTime datePublish)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.ImplementStep6(id, actualTime, actualMoney, datePublish, session.UserName);

            if (result)
            {
                TempData["Message"] = "1:Cập nhật thông tin thực tế & hoàn thành thành công";
            }
            else
            {
                TempData["Message"] = "0:Cập nhật thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// POST: IT Manager Duyệt hoàn thành Close (BƯỚC 7)
        /// </summary>
        [HttpPost]
        public ActionResult CloseStep7(long id, bool isClosed, string note)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.CloseStep7(id, isClosed, note, session.UserName);

            if (result)
            {
                TempData["Message"] = isClosed ? "1:Đã Close yêu cầu thành công" : "1:Đã gửi trả yêu cầu bắt buộc Dev thực hiện lại";
            }
            else
            {
                TempData["Message"] = "0:Cập nhật thất bại";
            }

            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// GET: Trang chỉnh sửa yêu cầu (chỉ khi bị Từ chối ở Bước 2/Bước 5)
        /// </summary>
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var model = _dao.GetById(id);
            if (model == null)
            {
                return HttpNotFound();
            }

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            // Chỉ người tạo mới được chỉnh sửa và trạng thái yêu cầu phải đang là Từ chối (-1)
            if (model.Status != -1 || !model.CreateBy.Equals(session.UserName, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Message"] = "0:Bạn không có quyền sửa yêu cầu này hoặc trạng thái yêu cầu không hợp lệ";
                return RedirectToAction("Details", new { id = id });
            }

            ViewBag.Creator = new PersonalDao().ViewDetail(session.UserID);
            return View(model);
        }

        /// <summary>
        /// POST: Thực hiện lưu chỉnh sửa yêu cầu và đưa về trạng thái chờ TBP duyệt
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SoftwareRequest model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            
            if (ModelState.IsValid)
            {
                bool result = _dao.EditRequest(model, session.UserName);
                if (result)
                {
                    TempData["Message"] = "1:Cập nhật và gửi lại yêu cầu thành công";
                    return RedirectToAction("Details", new { id = model.ID });
                }
            }

            TempData["Message"] = "0:Cập nhật thất bại";
            ViewBag.Creator = new PersonalDao().ViewDetail(session.UserID);
            return View(model);
        }

        /// <summary>
        /// POST: Hủy yêu cầu (chỉ khi bị Từ chối ở Bước 2/Bước 5)
        /// </summary>
        [HttpPost]
        public ActionResult Cancel(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.CancelRequest(id, session.UserName);

            if (result)
            {
                TempData["Message"] = "1:Đã hủy yêu cầu thành công";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "0:Hủy yêu cầu thất bại";
            return RedirectToAction("Details", new { id = id });
        }

        /// <summary>
        /// Trang báo cáo yêu cầu cải tiến phần mềm với bộ lọc và thống kê
        /// </summary>
        public ActionResult Report(int? status, int? month, int? year, long? departmentId, string devId, int page = 1, int pageSize = 15)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;

            // Lấy dữ liệu báo cáo phân trang từ DAO
            var list = _dao.GetReportPaged(status, month, year, departmentId, devId, page, pageSize);

            // Lấy số liệu thống kê từ DAO
            var stats = _dao.GetReportStatistics(status, month, year, departmentId, devId);

            // Lấy danh sách bộ phận phục vụ bộ lọc dropdown (Tất cả bộ phận)
            var groupDao = new PersonalGroupDao();
            var departmentList = groupDao.ListAll2();

            // Lấy danh sách Dev từ Permission "ListDEV" phục vụ bộ lọc dropdown Developer
            var devList = new PermissionDao().GetListPermissionPRO("ListDEV");

            // Gán giá trị lọc vào ViewBag để hiển thị trên UI
            ViewBag.Status = status;
            ViewBag.Month = month;
            ViewBag.Year = year;
            ViewBag.DepartmentId = departmentId;
            ViewBag.DevId = devId;
            ViewBag.TotalRows = list.TotalItemCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Stats = stats;

            ViewBag.DepartmentList = new SelectList(departmentList, "ID", "Name");
            ViewBag.DevList = new SelectList(devList, "ID", "Name");

            return View(list);
        }

        /// <summary>
        /// Export báo cáo ra file Excel/CSV
        /// </summary>
        public ActionResult ExportReport(int? status, int? month, int? year, long? departmentId, string devId)
        {
            byte[] fileBytes = _dao.ExportReportToCsv(status, month, year, departmentId, devId);
            return File(fileBytes, "text/csv", $"BaoCao_YeuCauPhanMem_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }

        /// <summary>
        /// POST: Cập nhật người yêu cầu (chỉ dành cho người tạo)
        /// </summary>
        [HttpPost]
        public ActionResult UpdateRequestedBy(long id, string requestedBy)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool result = _dao.UpdateRequestedBy(id, requestedBy, session.UserName);

            if (result)
            {
                TempData["Message"] = "1:Cập nhật người yêu cầu thành công";
            }
            else
            {
                TempData["Message"] = "0:Cập nhật người yêu cầu thất bại hoặc bạn không có quyền";
            }

            return RedirectToAction("Details", new { id = id });
        }
    }
}
