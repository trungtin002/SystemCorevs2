using Model.Code;
using Model.Dao;
using Model.EF;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class TrainingExamPlanController : BaseController
    {
        //
        // GET: /TrainingExamPlan/
        public ActionResult Index(string searchString, string status, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            // Tải danh sách phân trang tối ưu
            var model = new TrainingExamPlanDao().ListAllPaging(searchString, status, page, pageSize);

            ViewBag.SearchString = searchString;
            ViewBag.Status = status;
            ViewBag.Username = session.UserName;

            // Kiểm tra quyền quản lý để hiển thị các nút chức năng (Thêm, Xóa)
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            ViewBag.CanManage = checkPermission;

            return View(model);
        }

        //
        // GET: /TrainingExamPlan/Create
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);

            if (!checkPermission)
            {
                TempData["Message"] = "0:Bạn không có quyền quản lý kế hoạch thi!";
                return RedirectToAction("Index");
            }

            // Tải dữ liệu cần thiết phục vụ cho việc tạo form
            ViewBag.ExamList = new ExamDao().ListNameAll();
            ViewBag.DepartmentList = new PersonalGroupDao().ListAll2();
            ViewBag.PositionList = new PositionDao().ListAll();
            ViewBag.EmployeeList = new PersonalDao().ListUserOnline();

            return View();
        }

        //
        // POST: /TrainingExamPlan/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(long idExam, DateTime deadline, string targetType, 
            string[] selectedEmployees, List<long> selectedDepartments, List<long> selectedPositions)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);

            if (!checkPermission)
            {
                TempData["Message"] = "0:Bạn không có quyền thực hiện thao tác này!";
                return RedirectToAction("Index");
            }

            try
            {
                var dao = new TrainingExamPlanDao();
                var targetEmployeeCodes = new List<string>();

                // Xử lý mở rộng mục tiêu lưu trữ theo từng nhân viên (mã NV)
                if (targetType == "Employee" && selectedEmployees != null)
                {
                    targetEmployeeCodes.AddRange(selectedEmployees);
                }
                else if (targetType == "Department" && selectedDepartments != null && selectedDepartments.Count > 0)
                {
                    targetEmployeeCodes.AddRange(dao.GetActiveEmployeesInDepartments(selectedDepartments));
                }
                else if (targetType == "Position" && selectedPositions != null && selectedPositions.Count > 0)
                {
                    targetEmployeeCodes.AddRange(dao.GetActiveEmployeesInPositions(selectedPositions));
                }

                // Loại bỏ trùng lặp mã nhân viên nếu có
                targetEmployeeCodes = targetEmployeeCodes.Distinct().ToList();

                if (targetEmployeeCodes.Count == 0)
                {
                    TempData["Message"] = "0:Không tìm thấy nhân viên nào phù hợp với điều kiện đã chọn!";
                    return RedirectToAction("Create");
                }

                var plans = new List<TrainingExamPlan>();
                foreach (var empCode in targetEmployeeCodes)
                {
                    plans.Add(new TrainingExamPlan
                    {
                        MaNV = empCode,
                        IDExam = idExam,
                        Deadline = deadline,
                        Status = false,
                        CreateBy = session.UserName,
                        CreateDate = DateTime.Now
                    });
                }

                bool result = dao.InsertRange(plans);
                if (result)
                {
                    TempData["Message"] = "1:Tạo kế hoạch đào tạo kiểm tra thành công!";
                }
                else
                {
                    TempData["Message"] = "0:Lưu kế hoạch thất bại. Vui lòng thử lại!";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = "0:Đã xảy ra lỗi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        //
        // POST: /TrainingExamPlan/Delete/5
        [HttpPost]
        public ActionResult Delete(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);

            if (!checkPermission)
            {
                return Json(new { status = false, message = "Bạn không có quyền thực hiện chức năng này!" });
            }

            bool result = new TrainingExamPlanDao().Delete(id);
            return Json(new { status = result });
        }

        //
        // GET: /TrainingExamPlan/Dashboard
        public ActionResult Dashboard(string searchString)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var avatar = new PersonalDao().GetImg(session.UserID);
            if (string.IsNullOrEmpty(avatar))
            {
                avatar = "~/Assets/theme3/dist/img/avatar5.png";
            }
            else if (avatar.StartsWith("~/"))
            {
                avatar = Url.Content(avatar);
            }
            ViewBag.Avatar = avatar;

            var model = new TrainingExamPlanDao().GetUserDashboardStats(session.UserName, searchString);
            ViewBag.SearchString = searchString;
            return View(model);
        }

        //
        // GET: /TrainingExamPlan/TrainerDashboard
        public ActionResult TrainerDashboard(int? year)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Kiểm tra quyền quản lý để cho phép xem Dashboard quản trị đào tạo
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (!checkPermission)
            {
                TempData["Message"] = "0:Bạn không có quyền truy cập Dashboard Quản Lý Đào Tạo!";
                return RedirectToAction("Dashboard");
            }

            // Gọi DAO để lấy hình ảnh avatar của người đang đăng nhập từ bảng Personal
            var avatar = new PersonalDao().GetImg(session.UserID);
            if (string.IsNullOrEmpty(avatar))
            {
                avatar = "~/Assets/theme3/dist/img/avatar5.png";
            }
            else if (avatar.StartsWith("~/"))
            {
                avatar = Url.Content(avatar);
            }
            ViewBag.Avatar = avatar;

            int selectedYear = year ?? DateTime.Now.Year;
            var model = new TrainingExamPlanDao().GetTrainerDashboardStats(selectedYear);

            ViewBag.SelectedYear = selectedYear;
            return View(model);
        }

        // GET: /TrainingExamPlan/GetExamEmployeeDetails
        [HttpGet]
        public ActionResult GetExamEmployeeDetails(long examId)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return Json(new { status = false, message = "Phiên làm việc đã hết hạn!" }, JsonRequestBehavior.AllowGet);
            }

            // Kiểm tra quyền quản lý đào tạo
            var checkPermission = new PermissionDao().CheckPermissionPRO("ManageExam", session.UserName);
            if (!checkPermission)
            {
                return Json(new { status = false, message = "Bạn không có quyền xem thông tin này!" }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var details = new TrainingExamPlanDao().GetEmployeeDetailsByExam(examId);
                return Json(new { status = true, data = details }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Đã xảy ra lỗi: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}

