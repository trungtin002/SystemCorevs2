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
using static iTextSharp.text.pdf.AcroFields;

namespace PTE01.Controllers
{
    public class DocumentCoreOfficialController : BaseController
    {
        public ActionResult Index(string searchString, int page = 1, int pageSize = 40)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
                IEnumerable<DocumentCoreOfficialIndex> model = null;
                model = new DocumentCoreOfficialDao().ViewListPage(searchString, page, pageSize);

                foreach (var item in model)
                {
                    try
                    {
                        item.TypeFile = new SFTPDao().Property(Convert.ToInt64(item.LinkFile)).TypeFile;
                    }
                    catch { }
                }
                ViewBag.searchString = searchString;
                return View(model);
            }
            else
            {
                TempData["Message"] = "2:Bạn không có quyền với chức năng này";
                return Redirect("/Home/Index");
            }
        }
        //thêm trường dữ liệu
        public ActionResult Index2(long? idgroup, string searchString, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            IEnumerable<DocumentCoreOfficialIndex> model = null;
            model = new DocumentCoreOfficialDao().ViewListPage2(idgroup, searchString, page, pageSize);
            foreach (var item in model)
            {
                if (string.IsNullOrEmpty(item.ItemName)) item.ItemName = new ItemDao().GetName(item.ItemID);
                long idsftp = 0;
                try { idsftp = Convert.ToInt64(item.LinkFile); } catch { }
                item.TypeFile = new SFTPDao().GetTypeFile(idsftp);
                item.CreateBy = new DocumentCoreDao().ViewDetail(item.CoreID).CreateBy;
                item.CreateDate = new DocumentCoreDao().ViewDetail(item.CoreID).CreateDate;
            }
            ViewBag.searchString = searchString;
            ViewBag.idgroup = idgroup;
            return View(model);
        }
        [HttpGet]
        public ActionResult ViewListPageReport(int? status, string type, string searchString, long? month, long? year, int page = 1, int pageSize = 40)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];

            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new DocumentCoreDao().ViewListPageReport(status, searchString, type, month, year, page, pageSize);
           
            ViewBag.CountTicket = new DocumentCoreDao().CountTicket(month, year);
            ViewBag.CountAccept = new DocumentCoreDao().CountAccept(month, year);
            ViewBag.CountNOTAccept = new DocumentCoreDao().CountNOTAccept(month, year);
            ViewBag.CountPublish = new DocumentCoreDao().CountPublish(month, year);
            ViewBag.CountReject = new DocumentCoreDao().CountReject(month, year);
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            ViewBag.searchString = searchString;
            ViewBag.type = type;
            ViewBag.status = status;
            ViewBag.Month = month;
            ViewBag.Year = year;
            return View(model);

        }
        [HttpGet]
        public ActionResult ViewListPageCategory(long? status, string type, string searchString, long? month, long? year, int page = 1, int pageSize = 40)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            ViewBag.check = check;

            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new DocumentCoreOfficialDao().ViewListPageReport(status, searchString, type, month, year, page, pageSize);
            foreach (var item in model)
            {
                var personalGroup = new PersonalGroupDao().GroupUser(item.CreateBy);
                item.CreateDep = personalGroup.Name;
            }
            ViewBag.CountUsing = new DocumentCoreOfficialDao().CountUsing(month, year);
            ViewBag.CountExpried = new DocumentCoreOfficialDao().CountExpried(month, year);
            ViewBag.CountStop = new DocumentCoreOfficialDao().CountStop(month, year);
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            ViewBag.searchString = searchString;
            ViewBag.type = type;
            ViewBag.status = status;
            ViewBag.Month = month;
            ViewBag.Year = year;
            return View(model);
        }
        public ActionResult IndexItemGroup(long idgroup, string itemid)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            IEnumerable<DocumentCoreOfficialIndex> model = new DocumentCoreOfficialDao().ViewListGroupItem(itemid, idgroup);
            foreach (var item in model)
            {
                if (string.IsNullOrEmpty(item.ItemName)) item.ItemName = new ItemDao().GetName(item.ItemID);
                long idsftp = 0;
                try { idsftp = Convert.ToInt64(item.LinkFile); } catch { }
                item.TypeFile = new SFTPDao().GetTypeFile(idsftp);
            }
            ViewBag.itemid = itemid;
            ViewBag.idgroup = idgroup;
            ViewBag.model = model;
            return View();
        }
        public ActionResult IndexItem(string itemid)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            ViewBag.itemid = itemid;
            List<BOMTree> infoBOM = new List<BOMTree>();
            infoBOM = new BOMItemDetailDao().BOMTraceability(itemid);
            if (infoBOM != null)
            {
                foreach (var item in infoBOM)
                {
                    item.SLDoc = new DocumentCoreOfficialDao().CountQtyDoc1(item.ItemID);

                }
            }
            ViewBag.infoBOM = infoBOM;
            var itemSimilars = new ItemSimilarDao().GetGroups(itemid);
            ViewBag.SimilarList = itemSimilars;
            ViewBag.Similar1 = itemSimilars.FirstOrDefault(); 

            try
            {

                IEnumerable<DocumentCoreOfficialDocItem> temp = new DocumentCoreOfficialDao().ViewFolderItem1(itemid);
                foreach (var item in temp)
                {
                    item.QtyDoc = new DocumentCoreOfficialDao().CountQtyDocItem(itemid, item.ID);
                }
                ViewBag.temp = temp;

                return View();
            }
            catch { return View(); }

        }
        public ActionResult IndexItemDoc(string itemid)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var model = new DocumentCoreGroupDao().ListAll();
            var docItem = new DocumentCoreOfficialItemDao().ViewDetail(itemid);

            ViewBag.docItem = docItem;
            ViewBag.itemid = itemid;
            ViewBag.Group = model;
            return View();
        }
        public ActionResult IndexDocOff(string searchString, string loaitk, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new ItemDao();
            IEnumerable<ItemIndexDoc> model = null;
            model = dao.ViewListPageDoc(searchString, loaitk, page, pageSize);
            foreach (var item in model)
            {
                item.SLDoc = new DocumentCoreOfficialDao().CountQtyDoc1(item.ItemId);
                item.SLDocMD = new DocumentCoreOfficialItemDao().CountDoc(item.ItemId);
            }
            ViewBag.listgroup = new ItemGroupDao().ListAll();
            ViewBag.SearchString = searchString;
            ViewBag.loaitk = loaitk;
            return View(model);
        }
        [HttpGet]
        public ActionResult Report(int? year)
        {
            var countDoc = new DocumentCoreDao().TotalCount(year);
            var countDocDep = new DocumentCoreDao().TotalCountDep(year);
            var countOffDep = new DocumentCoreDao().TotalCountDepOff(year);
            var countDocOfficial = new DocumentCoreOfficialDao().TotalCountOffical(year);
            var countTotal = new DocumentCoreOfficialDao().CountTotal(year);
            ViewBag.countDocOfficial = countDocOfficial;
            ViewBag.countDocDep = countDocDep;
            ViewBag.countOffDep = countOffDep;
            ViewBag.countTotal = countTotal;
            return View(countDoc);
        }
        [HttpPost]
        public ActionResult AddDocItem(string itemID, string docItem)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("AddDocItem", session.UserName);
            if (check)
            {
                var model = new DocumentCoreOfficialItemDao().AddDocItem(itemID, docItem, session.UserName);

                TempData["Message"] = "1:Lưu thành công";
                return Json(new
                {
                    status = true
                });
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
                return Json(new
                {
                    status = true
                });
            }

        }
        public ActionResult DashBoard()
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var listTOP = new DocumentCoreOfficialDao().ListTop(10);
            var listGroup = new DocumentCoreGroupDao().ListAll();
            ViewBag.listTOP = listTOP;
            ViewBag.listGroup = listGroup;
            return View();
        }
        public FileResult DownloadFileSFTP(long iddoc)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var person = new PersonalDao().ViewDetail(session.UserID);
            var doc = new DocumentCoreOfficialDao().ViewDetail(iddoc);
            var checkCreate = new DocumentCoreDao().ViewDetail(doc.CoreID);
            bool checkQL = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            bool checkBPcon = new PersonalGroupDao().CheckNVinBP(person.GroupID, doc.Permission1);
            bool checkBP = new StringHelper().ContainsVN(doc.Permission1, person.GroupID.ToString());
            bool checkCV = new StringHelper().ContainsVN(doc.Permission2, person.IDPosition.ToString());
            bool checkID = new StringHelper().ContainsVN(doc.Permission3, person.ID);
            if (checkCreate.CreateBy == session.UserName || checkQL == true || doc.ViewAll == true || checkBP == true || checkCV == true || checkID == true || checkBPcon == true)
            {
                var itemf = new SFTPDao().Property(Convert.ToInt64(doc.LinkFile));
                var fileBytes = new SFTPHelper().DownloadFileStream(itemf.LinkFile, itemf.Name);
                if (fileBytes != null)
                {
                    TempData["Message"] = "1:Download file thành công";
                }
                else
                {
                    TempData["Message"] = "0:Download file thất bại";
                }
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, itemf.Name);
            }
            else { TempData["Message"] = "0:Bạn KHÔNG có quyền xem file này"; return null; }
        }
        public FileResult DownloadFile2SFTP(long iddoc)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //var person = new PersonalDao().ViewDetail(session.UserID);
            var doc = new DocumentCoreOfficialDao().ViewDetail(iddoc);
            var checkCreate = new DocumentCoreDao().ViewDetail(doc.CoreID);
            var person = new PersonalDao().ViewDetail(session.UserID);
            bool checkQL = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            bool checkBPcon = new PersonalGroupDao().CheckNVinBP(person.GroupID, doc.Permission1);
            bool checkBP = new StringHelper().ContainsVN(doc.Permission1, person.GroupID.ToString());
            bool checkCV = new StringHelper().ContainsVN(doc.Permission2, person.IDPosition.ToString());
            bool checkID = new StringHelper().ContainsVN(doc.Permission3, person.ID);

            if (checkCreate.CreateBy == session.UserName ||  checkQL == true || doc.ViewAll == true || checkBP == true || checkCV == true || checkID == true || checkBPcon == true)
            {
                var itemf = new SFTPDao().Property(Convert.ToInt64(doc.LinkFile2));
                var fileBytes = new SFTPHelper().DownloadFileStream(itemf.LinkFile, itemf.Name);
                if (fileBytes != null)
                {
                    TempData["Message"] = "1:Download file thành công";
                }
                else
                {
                    TempData["Message"] = "0:Download file thất bại";
                }
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, itemf.Name);
            }
            else { TempData["Message"] = "0:Bạn KHÔNG có quyền xem file này"; return null; }
        }
        public ActionResult ViewPDFSFTP(string Path, long iddoc, int? timeout, int zoom = 100)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var person = new PersonalDao().ViewDetail(session.UserID);
                var doc = new DocumentCoreOfficialDao().ViewDetail(iddoc);
                var checkCreate = new DocumentCoreDao().ViewDetail(doc.CoreID);
                bool checkQL = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
                bool checkBPcon = new PersonalGroupDao().CheckNVinBP(person.GroupID, doc.Permission1);
                bool checkBP = new StringHelper().ContainsVN(doc.Permission1, person.GroupID.ToString());
                bool checkCV = new StringHelper().ContainsVN(doc.Permission2, person.IDPosition.ToString());
                bool checkID = new StringHelper().ContainsVN(doc.Permission3, person.ID);
                if (checkCreate.CreateBy == session.UserName || checkQL == true || doc.ViewAll == true || checkBP == true || checkCV == true || checkID == true || checkBPcon == true)
                {
                    var itemf = new SFTPDao().Property(Convert.ToInt64(doc.LinkFile2));
                    if (!timeout.HasValue)
                    {
                        timeout = 0;
                    }

                    var file = new SFTPDao().GetFileByte(itemf.ID);
                    Byte[] fileBytes = file;
                    ViewBag.FileBase = Convert.ToBase64String(fileBytes);
                    ViewBag.timeout = timeout.Value;
                    ViewBag.zoom = zoom;
                    ViewBag.ok = true;
                }
                else { TempData["Message"] = "0:Bạn KHÔNG có quyền xem file này"; return null; }

            }
            catch
            { ViewBag.ok = false; }
            return View();
        }
        public ActionResult ViewPDF2SFTP(string Path, long iddoc, int? timeout, int zoom = 100)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                //var person = new PersonalDao().ViewDetail(session.UserID);
                var doc = new DocumentCoreOfficialDao().ViewDetail(iddoc);
                var person = new PersonalDao().ViewDetail(session.UserID);
                var checkCreate = new DocumentCoreDao().ViewDetail(doc.CoreID);
                bool checkQL = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
                bool checkBPcon = new PersonalGroupDao().CheckNVinBP(person.GroupID, doc.Permission1);
                bool checkBP = new StringHelper().ContainsVN(doc.Permission1, person.GroupID.ToString());
                bool checkCV = new StringHelper().ContainsVN(doc.Permission2, person.IDPosition.ToString());
                bool checkID = new StringHelper().ContainsVN(doc.Permission3, person.ID);
                if (checkCreate.CreateBy == session.UserName || checkQL == true || doc.ViewAll == true || checkBP == true || checkCV == true || checkID == true || checkBPcon == true)
                {
                    var itemf = new SFTPDao().Property(Convert.ToInt64(doc.LinkFile2));
                    if (!timeout.HasValue)
                    {
                        timeout = 0;
                    }
                    var file = new SFTPDao().GetFileByte(itemf.ID);
                    Byte[] fileBytes = file;
                    ViewBag.FileBase = Convert.ToBase64String(fileBytes);
                    ViewBag.timeout = timeout.Value;
                    ViewBag.zoom = zoom;
                    ViewBag.ok = true;
                }
                else { TempData["Message"] = "0:Bạn KHÔNG có quyền xem file này"; return null; }

            }
            catch
            { ViewBag.ok = false; }
            return View();
        }
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "DocCore/" + session.UserName;
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            ViewBag.listproduct = new ItemDao().ListNameProduct();

            return View();
        }
        [HttpGet]
        public ActionResult PublishList()
        {
            ViewBag.listDoc = new DocumentCoreOfficialDao().GetNotPublish();
            var group = new PersonalGroupDao().ListAll();
            ViewBag.Group = group.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name
            });
            return View();
        }
        [HttpPost]
        public ActionResult PublishList(string listDep, List<long> docsID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("PublishDocument", session.UserName);
            if (check)
            {
                var result = new DocumentCoreOfficialDao().SendMailPublish(listDep, docsID, session.UserName, "[SYSTEM CORE] THÔNG BÁO BAN HÀNH TÀI LIỆU");
                TempData["Message"] = "1:Gửi thông báo thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thực hiện thao tác này";
            }
            return Redirect("/DocumentCoreOfficial/Index2");
        }
        [HttpGet]
        public ActionResult CreateFromCore(long idcore)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var docCore = new DocumentCoreDao().ViewDetail(idcore);
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check && docCore.Approve3 == true)
            {
                Session["FOLDERPATH_SESSION"] = "DocCoreOff";
                ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
                ViewBag.listproduct = new ItemDao().ListNameProduct();
                ViewBag.docCore = docCore;
                ViewBag.listUser = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.listDept = new PersonalGroupDao().ListAllBP1();
                ViewBag.listPosi = new PositionDao().ListAll();
                ViewBag.listTheSame = new DocumentCoreOfficialDao().GetListSameCode(docCore.ItemID, docCore.GroupID, docCore.DocCode);
                ViewBag.listDepDoc = new DocumentCoreGroupDao().ViewDetail(docCore.GroupID);
                string typefile = "null";
                try
                {
                    typefile = new SFTPDao().Property(Convert.ToInt64(docCore.LinkFile)).TypeFile;
                }
                catch { }
                ViewBag.typefile = typefile;
                var list = new ItemDao().FindFullName(docCore.ItemID);
                ViewBag.Products = list.Select(x => new SelectListItem
                {
                    Value = x.ID.ToString(),
                    Text = x.Name,
                    Selected = x.ID == docCore.ItemID
                }).ToList();
                var model = new DocumentCoreOfficial
                {
                    CoreID = idcore,
                    PromulgateDate = DateTime.Now,
                    ExpriedDate = DateTime.Now.AddYears(2),
                    ReasonType = docCore.ReasonType,
                    GroupID = docCore.GroupID,
                    ItemID = docCore.ItemID,
                    DocCode = docCore.DocCode,
                    Description = docCore.Description,
                    Tag = docCore.Tag,    
                    Version = docCore.Version,
                    LinkFileOrigin = "YES",
                   
                };
                return View(model);
            }
            else
            {
                TempData["Message"] = "2:Không có quyền thao tác hoặc BOD chưa duyệt";
                return Redirect("/Home/Index");
            }
        }
        [HttpPost]
        public ActionResult Create(DocumentCoreOfficial cate)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                cate.CreateBy = session.UserName;
                cate.CreateDate = DateTime.Now;
                long newid = new DocumentCoreOfficialDao().Insert(cate);
                TempData["Message"] = "1:Lưu thành công";
            }
            catch { TempData["Message"] = "2:Lưu thất bại"; }
            return Redirect("/DocumentCoreOfficial/Index");
        }
        [HttpPost]
        public ActionResult CreateFromCore(DocumentCoreOfficial cate)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                cate.CreateBy = session.UserName;
                cate.CreateDate = DateTime.Now;
                cate.Status = "A";
                if (cate.LinkFileOrigin == "YES")
                {
                    // Move file SFTP từ DocumentCore qua DocumentCoreOfficial
                    var core = new DocumentCoreDao().ViewDetail(cate.CoreID);
                    var sftpold = new SFTPDao().Property(Convert.ToInt64(core.LinkFile));
                    var sftpoff = new SFTPDao().Property(351);
                    bool ketquaMoveFile = new SFTPHelper().MoveFile(sftpold.LinkFile + sftpold.Name, sftpoff.LinkFile + sftpoff.Name + "/" + sftpold.Name);
                    bool ketquaUpdateSFTP = new SFTPDao().UpdateLinkFile(sftpold.ID, sftpoff.LinkFile + sftpoff.Name + "/");
                    cate.LinkFile2 = core.LinkFile;
                }
                long newid = new DocumentCoreOfficialDao().Insert(cate);
                TempData["Message"] = "1:Lưu thành công";
            }
            catch { TempData["Message"] = "2:Lưu thất bại"; }

            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public string Upload(string baseData)
        {
            var Name = "";
            try
            {
                if (HttpContext.Request.Files.AllKeys.Any())
                {
                    for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                    {
                        var file = HttpContext.Request.Files["files" + i];
                        if (file != null)
                        {
                            Name = DateTime.Now.ToString("yyMMddHHmmss") + ".pdf";
                            var fileSavePath = System.IO.Path.Combine(Server.MapPath("/DocSign/temp"), Name);
                            file.SaveAs(fileSavePath);
                        }
                    }
                }
                return Name;
            }
            catch { return Name; }
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //var person = new PersonalDao().ViewDetail(session.UserID);
            var doc = new DocumentCoreOfficialDao().ViewDetail(id);
            var docCore = new DocumentCoreDao().ViewDetail(doc.CoreID);
            var person = new PersonalDao().ViewDetail(session.UserID);
            bool checkQL = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            bool checkBPcon = new PersonalGroupDao().CheckNVinBP(person.GroupID, doc.Permission1);
            bool checkBP = new StringHelper().ContainsVN(doc.Permission1, person.GroupID.ToString());
            bool checkCV = new StringHelper().ContainsVN(doc.Permission2, person.IDPosition.ToString());
            bool checkID = new StringHelper().ContainsVN(doc.Permission3, person.ID);
            if ( docCore.CreateBy== session.UserName || checkQL == true || doc.ViewAll == true || checkBP == true || checkCV == true || checkID == true || checkBPcon == true)
            {
                Session["FOLDERPATH_SESSION"] = "DocCoreOff";
                ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
                ViewBag.listproduct = new ItemDao().ListNameProduct();
                ViewBag.listUser = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.listDept = new PersonalGroupDao().ListAllBP1();
                ViewBag.listPosi = new PositionDao().ListAll();

                var model = new DocumentCoreOfficialDao().ViewEdit(id);
                //lỗi hiện mã vật tư
                var list = new ItemDao().FindFullName(model.ItemID);
                ViewBag.Products = list.Select(x => new SelectListItem
                {
                    Value = x.ID.ToString(),
                    Text = x.Name,
                    Selected = x.ID == model.ItemID
                }).ToList();
                ViewBag.Tag = model.Tag;
                ViewBag.listTheSame = new DocumentCoreOfficialDao().GetListSameCode(model.ItemID, model.GroupID.Value, model.DocCode);
                string typefile = "null";
                try
                {
                    typefile = new SFTPDao().Property(Convert.ToInt64(model.LinkFile)).TypeFile;
                }
                catch { }
                ViewBag.typefile = typefile;
                return View(model);
            }
            else
            {
                TempData["Message"] = "2:Bạn không có quyền với chức năng này";
                return Redirect("/Home/Index");
            }
        }
        [HttpPost]
        public ActionResult Edit(DocumentCoreOfficial model)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var document = new DocumentCoreOfficialDao().ViewDetail(model.ID);
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (session.UserName == document.CreateBy || check)
            {
                var result = new DocumentCoreOfficialDao().Update(model);
                if (result)
                    TempData["Message"] = "1:Lưu thành công";
                else
                    TempData["Message"] = "0:Bạn không có quyền thao tác này!!";
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult ReverseFile(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            bool check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if(check){
                var model = new DocumentCoreOfficialDao().ReverseFile(id);
                TempData["Message"] = "1:Thao tác thành công";
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền thao tác này!!";
            }
            return RedirectToAction("Edit", new { id = id });
        }
        [HttpPost]
        public ActionResult Cancel(string linkFile, long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                var model = new DocumentCoreOfficialDao().Delete(linkFile, id);
                if (model)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:BOD chưa duyệt";
                }
               
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền thao tác này!!";
            }
            return RedirectToAction("IndexCancel","DocumentCore");
        }
        //[HttpPost]
        //public ActionResult DocumentAgain(long coreID) 
        //{
        //    var session = (UserLogin)Session[(CommonConstants.USER_SESSION)];
        //    var model = new DocumentCoreOfficialDao().DocumentAgain(coreID, session.UserName);
        //    return RedirectToAction("index", "DocumentCore");
        //}
    }
}
