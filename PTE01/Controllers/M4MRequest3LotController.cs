using Model.Code;
using Model.Dao;
using Model.EF;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers
{
    public class M4MRequest3LotController : BaseController
    {
        private readonly M4MRequest3LotDao _requestDao;

        public M4MRequest3LotController()
        {
            _requestDao = new M4MRequest3LotDao();
        }

       
        [HttpGet]
        public JsonResult Index(string searching, bool? type, long? requestId, int page = 1, int pageSize = 10)
        {
            // Gọi tầng DAO để thực thi truy vấn tối ưu và phân trang
            var listPaged = _requestDao.GetListPaging(searching, type, requestId, page, pageSize);

            // Trả về JSON chứa dữ liệu chiếu (Projection) cùng các siêu dữ liệu phân trang
            return Json(new
            {
                success = true,
                data = listPaged.ToList(),
                totalItems = listPaged.TotalItemCount,
                pageNumber = listPaged.PageNumber,
                pageSize = listPaged.PageSize,
                totalPages = listPaged.PageCount
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Detail(long id)
        {
            // Gọi tầng DAO để lấy thông tin chi tiết bản ghi
            var entity = _requestDao.FindById(id);
            if (entity == null)
            {
                return Json(new { success = false, message = "Không tìm thấy bản ghi dữ liệu này." }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { success = true, data = entity }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Create(M4MRequest3Lot model, HttpPostedFileBase fileUpload)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "Dữ liệu gửi lên không hợp lệ." });
            }

            // Lấy thông tin user hiện tại từ Session hệ thống thông qua BaseController
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            string currentUser = session != null ? session.UserName : "System";

            // Gọi tầng DAO thực hiện lưu dữ liệu và lưu tệp tin
            bool result = _requestDao.Insert(model, fileUpload, currentUser);

            if (result)
            {
                return Json(new { success = true, message = "Thêm mới thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi trong quá trình thêm mới dữ liệu." });
            }
        }

        [HttpPost]
        public JsonResult Edit(M4MRequest3Lot model, HttpPostedFileBase fileUpload)
        {
            if (model == null || model.ID <= 0)
            {
                return Json(new { success = false, message = "Dữ liệu chỉnh sửa không hợp lệ." });
            }

            // Gọi tầng DAO thực hiện cập nhật nghiệp vụ
            bool result = _requestDao.Update(model, fileUpload);

            if (result)
            {
                return Json(new { success = true, message = "Cập nhật thông tin thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi trong quá trình cập nhật dữ liệu." });
            }
        }

        [HttpPost]
        public JsonResult Delete(long id)
        {
            if (id <= 0)
            {
                return Json(new { success = false, message = "Mã xóa không hợp lệ." });
            }

            // Gọi tầng DAO thực hiện xóa dữ liệu và dọn dẹp file vật lý
            bool result = _requestDao.Delete(id);

            if (result)
            {
                return Json(new { success = true, message = "Xóa dữ liệu thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi trong quá trình xóa dữ liệu." });
            }
        }

        /// <summary>
        /// Action cập nhật trạng thái phê duyệt OK/NG của bản ghi 3Lot
        /// </summary>
        /// <param name="id">Mã định danh bản ghi 3Lot</param>
        /// <param name="type">Kết quả đánh giá: True là OK, False là NG</param>
        /// <returns>JSON kết quả</returns>
        [HttpPost]
        public JsonResult UpdateType(long id, bool? type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var checkPermission = new PermissionDao().CheckPermissionPRO("4MApprove4", session.UserName);
            if (!checkPermission)
            {
                return Json(new { success = false, message = "Bạn không có quyền thực hiện thao tác ký duyệt này." });
            }

            bool result = _requestDao.UpdateType(id, type);
            if (result)
            {
                return Json(new { success = true, message = "Cập nhật đánh giá thành công!" });
            }
            else
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi khi lưu đánh giá." });
            }
        }
    }
}
