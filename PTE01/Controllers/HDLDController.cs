using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.View;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;

namespace PTE01.Controllers
{
    public class HDLDController : BaseController
    {
        public ActionResult Index(string searchString, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            IEnumerable<HDLDView1> model = null;
            var dao = new HDLDDao();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                model = dao.Search1(searchString, page, pageSize);
                ViewBag.SearchString = searchString;
                return View(model);
            }
            else
            { 
                return RedirectToAction("Index", "Home"); 
            }
        }

        public ActionResult ExportAll()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                ViewBag.temp = new HDLDDao().ListAll();
                // Nạp tên loại hợp đồng cho in ra excel
                ViewBag.ContractTypeNames = new HDLDTypeDao().ListActive().ToDictionary(x => x.ID, x => x.Name);
                return View();
            }
            else
            { 
                return RedirectToAction("Index", "Home"); 
            }
        }

        public ActionResult Delete(string id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            { 
                new HDLDDao().Delete(id); 
            }

            return Redirect(Session["CurrentLink"].ToString());
        }

        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                // Danh sách loại hợp đồng động
                var activeTypes = new HDLDTypeDao().ListActive();
                ViewBag.ContractTypes = new SelectList(activeTypes, "ID", "Name");
                ViewBag.ContractTypesList = activeTypes;
                return View();
            }
            else
            { 
                return RedirectToAction("Index", "Home"); 
            }
        }

        [HttpGet]
        public ActionResult CreateHD(string id, int? signTime)
        {
            var item = new HDLD();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var temp = id.IndexOf("_") + 1;
                item.IDPer = id.Substring(temp);
                item.BasicS = 1000000;
                item.ID = id;
                item.SignTime = signTime ?? 1; // Thiết lập số lần ký nhận được
                
                // Lấy thông tin ngày tự động
                var dao = new HDLDDao();
                var activeTypes = new HDLDTypeDao().ListActive();
                
                // Mặc định chọn loại hợp đồng: 3 là HĐLĐ Công nhân
                int defaultTypeId = 3;
                if (item.SignTime == 3)
                {
                    // Lần 3 mặc định HĐ không xác định thời hạn
                    var indefiniteType = activeTypes.FirstOrDefault(x => x.Name.Contains("không xác định") || x.Name.Contains("văn phòng"));
                    if (indefiniteType != null) defaultTypeId = indefiniteType.ID;
                }
                
                var dateInfo = dao.GetContractDatesInfo(item.IDPer, defaultTypeId, item.SignTime);
                item.StartDate = dateInfo.StartDate;
                item.EndDate = dateInfo.EndDate;
                item.PerformanceS = 0;
                
                ViewBag.ContractTypes = new SelectList(activeTypes, "ID", "Name", defaultTypeId);
                ViewBag.ContractTypesList = activeTypes;
                
                return View(item);
            }
            else
            { 
                return RedirectToAction("Index", "Home"); 
            }
        }

        [HttpPost]
        public ActionResult Create(HDLD a)
        {
            if (ModelState.IsValid)
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var dao = new HDLDDao();
                a.Printed = false;
                a.Signed = false;
                var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
                if (check)
                {
                    dao.Insert(a);
                    // Sau khi lưu, chuyển thẳng sang trang in để xuất bản cứng
                    return RedirectToAction("Print", new { id = a.ID });
                }

                return Redirect(Session["CurrentLink"].ToString());
            }

            // Nếu ModelState không hợp lệ, load lại form với dữ liệu cũ
            var activeTypes = new HDLDTypeDao().ListActive();
            ViewBag.ContractTypes = new SelectList(activeTypes, "ID", "Name", a.TypeH);
            ViewBag.ContractTypesList = activeTypes;
            return View("CreateHD", a);
        }

        public ActionResult Nofication(string prefix = null)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDDao();
                ViewBag.chuaky = dao.GetNotYetSigned(prefix);
                ViewBag.sapdenhan = dao.GetExpiringSoon(prefix);
                ViewBag.SelectedPrefix = prefix;
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult Print(string id)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (!check)
            {
                return RedirectToAction("Index", "Home");
            }

            var dao = new HDLDDao();
            var detail = dao.FullDetail(id);
            if (detail == null)
            {
                return HttpNotFound("Không tìm thấy hợp đồng");
            }

            var typeDao = new HDLDTypeDao();
            var contractType = detail.TypeH.HasValue ? typeDao.GetById(detail.TypeH.Value) : null;

            bool hasContractFile = contractType != null && !string.IsNullOrEmpty(contractType.ContractFile)
                                  && System.IO.File.Exists(Server.MapPath(contractType.ContractFile));
            bool hasAppendixFile = contractType != null && !string.IsNullOrEmpty(contractType.AppendixFile)
                                  && System.IO.File.Exists(Server.MapPath(contractType.AppendixFile));

            if (!hasContractFile && !hasAppendixFile)
            {
                TempData["Message"] = "0:Loại hợp đồng này chưa được cấu hình file mẫu Word hoặc file mẫu không tồn tại!";
                return Redirect(Session["CurrentLink"]?.ToString() ?? "/HDLD/Index");
            }

            ViewBag.HasContract = hasContractFile;
            ViewBag.HasAppendix = hasAppendixFile;
            ViewBag.ContractID = id;

            return View(detail);
        }

        [HttpGet]
        public JsonResult GetPrintInfo(string id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (!check)
            {
                return Json(new { success = false, message = "Bạn không có quyền truy cập" }, JsonRequestBehavior.AllowGet);
            }

            var dao = new HDLDDao();
            var detail = dao.FullDetail(id);
            if (detail == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hợp đồng" }, JsonRequestBehavior.AllowGet);
            }

            var typeDao = new HDLDTypeDao();
            var contractType = detail.TypeH.HasValue ? typeDao.GetById(detail.TypeH.Value) : null;

            bool hasContract = contractType != null && !string.IsNullOrEmpty(contractType.ContractFile)
                                  && System.IO.File.Exists(Server.MapPath(contractType.ContractFile));
            bool hasAppendix = contractType != null && !string.IsNullOrEmpty(contractType.AppendixFile)
                                  && System.IO.File.Exists(Server.MapPath(contractType.AppendixFile));

            return Json(new { 
                success = true, 
                hasContract = hasContract, 
                hasAppendix = hasAppendix,
                contractId = id,
                hoTen = detail.HoTen
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetWordFile(string id, string type, string token = null)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddHours(-1));

            // Kiểm tra bảo mật: hoặc có Session đăng nhập, hoặc có Token MD5 hợp lệ sinh từ server
            bool isTokenValid = !string.IsNullOrEmpty(token) && token == Encryptor.MD5Hash(id + "_PTE_Salt");

            if (!isTokenValid)
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                if (session == null)
                {
                    return RedirectToAction("Index", "Login");
                }
                var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
                if (!check)
                {
                    return HttpNotFound("Bạn không có quyền truy cập");
                }
            }

            var dao = new HDLDDao();
            var detail = dao.FullDetail(id);
            if (detail == null) return HttpNotFound("Không tìm thấy hợp đồng");

            var typeDao = new HDLDTypeDao();
            var contractType = detail.TypeH.HasValue ? typeDao.GetById(detail.TypeH.Value) : null;
            if (contractType == null) return HttpNotFound("Không tìm thấy loại hợp đồng");

            string relativeTemplatePath = type == "appendix" ? contractType.AppendixFile : contractType.ContractFile;
            if (string.IsNullOrEmpty(relativeTemplatePath) || !System.IO.File.Exists(Server.MapPath(relativeTemplatePath)))
            {
                return HttpNotFound("Không tìm thấy file mẫu");
            }

            string signerName     = string.IsNullOrEmpty(detail.SignerName)     ? "TỐNG VIẾT CƯỜNG" : detail.SignerName;
            string signerPosition = string.IsNullOrEmpty(detail.SignerPosition) ? "Giám Đốc"        : detail.SignerPosition;
            string endDateStr     = detail.EndDate.HasValue ? detail.EndDate.Value.ToString("dd/MM/yyyy") : "Không xác định thời hạn";
            string startDateStr   = detail.StartDate.HasValue ? detail.StartDate.Value.ToString("dd/MM/yyyy") : "";
            int    dayKy   = DateTime.Today.Day;
            int    monthKy = DateTime.Today.Month;
            int    yearKy  = DateTime.Today.Year;

            var baseReplacements = new Dictionary<string, string>
            {
                // ── Khớp với template dùng dấu «key» ──────────────────────────────
                { "soHD",      detail.ID ?? "" },
                { "MSNV",      detail.IDPer ?? "" },
                { "name",      detail.HoTen ?? "" },
                { "born",      detail.NgaySinh.HasValue ? detail.NgaySinh.Value.ToString("dd/MM/yyyy") : "" },
                { "bornplace", detail.BornPlace ?? "" },
                { "location",  detail.DiaChi ?? "" },
                { "CCCD",      detail.SoCMND ?? "" },
                { "DateCCCD",  detail.NgayCap.HasValue ? detail.NgayCap.Value.ToString("dd/MM/yyyy") : "" },
                { "PlaceCCCD", detail.NoiCap ?? "" },
                { "typeHD",    detail.TypeName ?? "" },
                { "PhoneNumber",    detail.PhoneNumber ?? "" },
                { "CurLocation",    detail.CurLocation ?? "" },
                
                { "start",     startDateStr },
                { "end",       endDateStr },
                { "position",  detail.ChucVu ?? "" },
                { "salary",    detail.BasicS.HasValue ? detail.BasicS.Value.ToString("N0") : "0" },
                // Ngày ký: luôn dùng ngày hiện tại
                { "day",    dayKy.ToString() },    // «day»
                { "month",  monthKy.ToString() },  // «month»
                { "year",   yearKy.ToString() },   // «year»
                { "ngày",   dayKy.ToString() },    // «ngày» (tiếng Việt)
                { "tháng",  monthKy.ToString() },  // «tháng»
                { "năm",    yearKy.ToString() },   // «năm»
                { "nguoiky",   signerName },         // <<nguoiky>>
                { "vitri",     signerPosition },     // <<vitri>>
                // ── Tương thích ngược với template dùng dấu {key} / [key] / <<key>> ─
                { "SoHD",         detail.ID ?? "" },
                { "HoTen",        detail.HoTen ?? "" },
                { "NgaySinh",     detail.NgaySinh.HasValue ? detail.NgaySinh.Value.ToString("dd/MM/yyyy") : "" },
                { "DiaChi",       detail.DiaChi ?? "" },
                { "SoCMND",       detail.SoCMND ?? "" },
                { "NgayCap",      detail.NgayCap.HasValue ? detail.NgayCap.Value.ToString("dd/MM/yyyy") : "" },
                { "NoiCap",       detail.NoiCap ?? "" },
                { "StartDate",    startDateStr },
                { "EndDate",      endDateStr },
                { "ChucVu",       detail.ChucVu ?? "" },
                { "BasicS",       detail.BasicS.HasValue ? detail.BasicS.Value.ToString("N0") : "0" },
                { "PerformanceS", detail.PerformanceS.ToString("N0") },
                { "SignerName",   signerName },
                { "SignerPosition", signerPosition },
                { "NgayKy",   dayKy.ToString() },
                { "ThangKy",  monthKy.ToString() },
                { "NamKy",    yearKy.ToString() }
            };

            string tempFolder = Server.MapPath("~/App_Data/uploads/HDLD/temp/");
            if (!System.IO.Directory.Exists(tempFolder))
            {
                System.IO.Directory.CreateDirectory(tempFolder);
            }

            string cleanOutputPath = null;
            try
            {
                string tempPrefix = (type == "appendix" ? "PhuLuc_" : "HopDong_") + detail.ID;
                cleanOutputPath = ProcessWordTemplate(relativeTemplatePath, baseReplacements, tempFolder, tempPrefix);
                if (string.IsNullOrEmpty(cleanOutputPath) || !System.IO.File.Exists(cleanOutputPath))
                {
                    return HttpNotFound("Không thể tạo file hợp đồng từ file mẫu.");
                }

                byte[] fileBytes = System.IO.File.ReadAllBytes(cleanOutputPath);
                string fileName = Path.GetFileName(cleanOutputPath);
                string mimeType = MimeMapping.GetMimeMapping(cleanOutputPath);
                return File(fileBytes, mimeType, fileName);
            }
            finally
            {
                if (!string.IsNullOrEmpty(cleanOutputPath) && System.IO.File.Exists(cleanOutputPath))
                {
                    try { System.IO.File.Delete(cleanOutputPath); } catch { }
                }
            }
        }

        // Xử lý điền dữ liệu động vào file mẫu Word (.doc / .docx)
        private string ProcessWordTemplate(string relativeTemplatePath, Dictionary<string, string> baseReplacements, string tempFolder, string outputNamePrefix)
        {
            string absoluteTemplatePath = Server.MapPath(relativeTemplatePath);
            if (!System.IO.File.Exists(absoluteTemplatePath))
            {
                return null;
            }

            string ext = System.IO.Path.GetExtension(absoluteTemplatePath).ToLower();
            string outputFileName = outputNamePrefix + ext;
            string outputPath = System.IO.Path.Combine(tempFolder, Guid.NewGuid().ToString() + "_" + outputFileName);

            System.IO.File.Copy(absoluteTemplatePath, outputPath, true);

            // Chỉ hỗ trợ .docx (xử lý qua XML thuần, không cần Microsoft Word cài trên server)
            if (ext != ".docx")
            {
                throw new Exception(
                    "File mẫu \"" + System.IO.Path.GetFileName(relativeTemplatePath) + "\" đang ở định dạng ." + ext.TrimStart('.').ToUpper() + ". " +
                    "Vui lòng mở file trong Microsoft Word, chọn File → Save As → Word Document (.docx) rồi upload lại!");
            }

            try
            {
                using (var fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Open, System.IO.FileAccess.ReadWrite))
                using (var zipArchive = new System.IO.Compression.ZipArchive(fileStream, System.IO.Compression.ZipArchiveMode.Update))
                {
                    var entriesToUpdate = zipArchive.Entries
                        .Where(e => e.FullName.Equals("word/document.xml", StringComparison.OrdinalIgnoreCase) ||
                                    e.FullName.StartsWith("word/header", StringComparison.OrdinalIgnoreCase) ||
                                    e.FullName.StartsWith("word/footer", StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    foreach (var entry in entriesToUpdate)
                    {
                        string content;
                        using (var reader = new System.IO.StreamReader(entry.Open()))
                        {
                            content = reader.ReadToEnd();
                        }

                        // Bước 1: Gộp các run text bị tách chứa placeholder (giữ nguyên tab và br)
                        content = new HDLDDao().CleanSplitPlaceholders(content, baseReplacements);

                        // Bước 2: Thay trực tiếp trong từng w:t — giữ nguyên căn chỉnh, in đậm tên người
                        content = new HDLDDao().ReplacePlaceholdersWithBold(content, baseReplacements);

                        using (var stream = entry.Open())
                        {
                            stream.SetLength(0);
                            using (var writer = new System.IO.StreamWriter(stream, System.Text.Encoding.UTF8))
                            {
                                writer.Write(content);
                            }
                        }
                    }
                }

                // Đổi tên file về định dạng sạch không chứa GUID
                string cleanOutputPath = System.IO.Path.Combine(tempFolder, outputFileName);
                if (System.IO.File.Exists(cleanOutputPath))
                {
                    try { System.IO.File.Delete(cleanOutputPath); } catch { }
                }
                System.IO.File.Move(outputPath, cleanOutputPath);

                return cleanOutputPath;
            }
            catch (Exception xmlEx)
            {
                try { System.IO.File.Delete(outputPath); } catch { }
                throw new Exception(
                    "Lỗi xử lý file mẫu \"" + System.IO.Path.GetFileName(relativeTemplatePath) + "\" - " + xmlEx.Message, xmlEx);
            }
        }

        

        #region AJAX API
        /// <summary>
        /// AJAX API tính toán ngày bắt đầu / kết thúc hợp đồng
        /// </summary>
        [HttpGet]
        public JsonResult GetContractDatesInfo(string employeeId, int typeH, int? signTime)
        {
            var dao = new HDLDDao();
            var info = dao.GetContractDatesInfo(employeeId, typeH, signTime);
            return Json(info, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Contract Type Management (CRUD)
        [HttpGet]
        public ActionResult TypeList(string searchString, int page = 1)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDTypeDao();
                var model = dao.GetListPaged(searchString, page, 15);
                ViewBag.SearchString = searchString;
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult CreateType()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                ViewBag.Personals = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.Positions = new PositionDao().ListAll();
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateType(HDLDType item, HttpPostedFileBase ContractFileBase, HttpPostedFileBase AppendixFileBase)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                if (ModelState.IsValid)
                {
                    var dao = new HDLDTypeDao();
                    
                    // Xử lý upload file hợp đồng mẫu
                    if (ContractFileBase != null && ContractFileBase.ContentLength > 0)
                    {
                        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + System.IO.Path.GetFileName(ContractFileBase.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/App_Data/uploads/HDLD/"), fileName);
                        string dir = System.IO.Path.GetDirectoryName(path);
                        if (!System.IO.Directory.Exists(dir))
                        {
                            System.IO.Directory.CreateDirectory(dir);
                        }
                        ContractFileBase.SaveAs(path);
                        item.ContractFile = "/App_Data/uploads/HDLD/" + fileName;
                    }

                    // Xử lý upload file phụ lục mẫu
                    if (AppendixFileBase != null && AppendixFileBase.ContentLength > 0)
                    {
                        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + System.IO.Path.GetFileName(AppendixFileBase.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/App_Data/uploads/HDLD/"), fileName);
                        string dir = System.IO.Path.GetDirectoryName(path);
                        if (!System.IO.Directory.Exists(dir))
                        {
                            System.IO.Directory.CreateDirectory(dir);
                        }
                        AppendixFileBase.SaveAs(path);
                        item.AppendixFile = "/App_Data/uploads/HDLD/" + fileName;
                    }

                    // Điền thông tin tên người ký và chức vụ từ ID liên kết
                    if (!string.IsNullOrEmpty(item.SignerID))
                    {
                        var personal = new PersonalDao().ViewDetail(item.SignerID);
                        if (personal != null) item.SignerName = personal.Name;
                    }
                    if (item.PositionID.HasValue)
                    {
                        var pos = new PositionDao().ViewDetail(item.PositionID.Value);
                        if (pos != null) item.PositionName = pos.Name;
                    }

                    dao.Insert(item);
                    TempData["Message"] = "1:Thêm mới loại hợp đồng thành công";
                    return RedirectToAction("TypeList");
                }

                ViewBag.Personals = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.Positions = new PositionDao().ListAll();
                return View(item);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult EditType(int id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDTypeDao();
                var model = dao.GetById(id);
                if (model == null) return HttpNotFound();

                ViewBag.Personals = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.Positions = new PositionDao().ListAll();
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult EditType(HDLDType item, HttpPostedFileBase ContractFileBase, HttpPostedFileBase AppendixFileBase)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                if (ModelState.IsValid)
                {
                    var dao = new HDLDTypeDao();

                    // Xử lý upload file hợp đồng mẫu mới
                    if (ContractFileBase != null && ContractFileBase.ContentLength > 0)
                    {
                        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + System.IO.Path.GetFileName(ContractFileBase.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/App_Data/uploads/HDLD/"), fileName);
                        string dir = System.IO.Path.GetDirectoryName(path);
                        if (!System.IO.Directory.Exists(dir))
                        {
                            System.IO.Directory.CreateDirectory(dir);
                        }
                        ContractFileBase.SaveAs(path);
                        item.ContractFile = "/App_Data/uploads/HDLD/" + fileName;
                    }

                    // Xử lý upload file phụ lục mẫu mới
                    if (AppendixFileBase != null && AppendixFileBase.ContentLength > 0)
                    {
                        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + System.IO.Path.GetFileName(AppendixFileBase.FileName);
                        string path = System.IO.Path.Combine(Server.MapPath("~/App_Data/uploads/HDLD/"), fileName);
                        string dir = System.IO.Path.GetDirectoryName(path);
                        if (!System.IO.Directory.Exists(dir))
                        {
                            System.IO.Directory.CreateDirectory(dir);
                        }
                        AppendixFileBase.SaveAs(path);
                        item.AppendixFile = "/App_Data/uploads/HDLD/" + fileName;
                    }

                    // Điền thông tin tên người ký và chức vụ từ ID liên kết
                    if (!string.IsNullOrEmpty(item.SignerID))
                    {
                        var personal = new PersonalDao().ViewDetail(item.SignerID);
                        if (personal != null) item.SignerName = personal.Name;
                    }
                    if (item.PositionID.HasValue)
                    {
                        var pos = new PositionDao().ViewDetail(item.PositionID.Value);
                        if (pos != null) item.PositionName = pos.Name;
                    }

                    dao.Update(item);
                    TempData["Message"] = "1:Cập nhật loại hợp đồng thành công";
                    return RedirectToAction("TypeList");
                }

                ViewBag.Personals = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.Positions = new PositionDao().ListAll();
                return View(item);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult DeleteType(int id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDTypeDao();
                dao.Delete(id);
                TempData["Message"] = "1:Xóa loại hợp đồng thành công";
            }
            return RedirectToAction("TypeList");
        }

        // Tải xuống tệp tin mẫu (Hợp đồng hoặc Phụ lục) an toàn từ thư mục App_Data
        [HttpGet]
        public ActionResult DownloadTemplate(int id, string type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session == null)
            {
                return RedirectToAction("Login", "User");
            }
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (!check)
            {
                return RedirectToAction("Index", "Home");
            }

            var dao = new HDLDTypeDao();
            var item = dao.GetById(id);
            if (item == null) return HttpNotFound();

            string relativePath = type == "appendix" ? item.AppendixFile : item.ContractFile;
            if (string.IsNullOrEmpty(relativePath))
            {
                return HttpNotFound("Không tìm thấy đường dẫn file mẫu.");
            }

            string absolutePath = Server.MapPath(relativePath);
            if (!System.IO.File.Exists(absolutePath))
            {
                return HttpNotFound("Tệp tin không tồn tại trên máy chủ.");
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(absolutePath);
            string fileName = System.IO.Path.GetFileName(absolutePath);
            string mimeType = MimeMapping.GetMimeMapping(absolutePath);

            return File(fileBytes, mimeType, fileName);
        }
        #endregion

        #region Contract Signing tracking list
        [HttpGet]
        public ActionResult SigningList(int tab = 0, string searchString = "", int page = 1)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDDao();
                var model = dao.GetSigningTrackingPaged(tab, searchString, page, 15);
                ViewBag.Tab = tab;
                ViewBag.SearchString = searchString;
                return View(model);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public JsonResult UpdateSignedStatus(string contractId, bool signed)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageHDLD", session.UserName);
            if (check)
            {
                var dao = new HDLDDao();
                bool result = dao.UpdateSignedStatus(contractId, signed);
                return Json(new { status = result });
            }
            return Json(new { status = false, message = "Không có quyền thực hiện" });
        }
        #endregion
    }
}
