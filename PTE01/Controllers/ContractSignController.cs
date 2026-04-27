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
using System.IO;
using iTextSharp.text;
using System.Web.UI;
using System.Drawing.Printing;
using System.Threading.Tasks;


namespace PTE01.Controllers
{
    public class ContractSignController : BaseController
    {

        public ActionResult Index(string searchString, string loaitk,string status, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignView", session.UserName);
            if (quyen)
            {
                var model = new ContractSignDao().ViewListPage(searchString, status, page, pageSize);
                ViewBag.SearchString = searchString;
                ViewBag.Status = status;
                ViewBag.Permission = new ContractSignDao().PermissionContract("ContractSign");
                return View(model);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignCreate", session.UserName);
            if (quyen)
            {
                ViewBag.CusID = new SelectList(new CRMCustomerDao().ListAllFullName(), "ID", "Name");
                return View();
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }

           
        }
        [HttpPost]
        public ActionResult Create(ContractSign a)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignCreate", session.UserName);
            if (quyen)
            {
                long id = new ContractSignDao().Insert(a, session.UserName);
                if (id > 0)
                { TempData["Message"] = "1:Lưu thành công"; }
                else { TempData["Message"] = "0:Lưu thất bại"; }
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignView", session.UserName);
            if (quyen)
            {
                try
                {
                    
                    var model = new ContractSignDao().ViewDetail(id);

                    ViewBag.CusID = new SelectList(new CRMCustomerDao().ListAllFullName(), "ID", "Name", model.CusID);
                    return View(model);
                }
                catch
                {
                    TempData["Message"] = "0:Trang này không tồn tại";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
           
        }
        [HttpGet]
        public ActionResult Print(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignView", session.UserName);
            if (quyen)
            {
                try
                {
                    
                    var model = new ContractSignDao().ViewDetail(id);
                    ViewBag.cusInfo =new CRMCustomerDao().ViewDetail(model.CusID);
                    var user = new UserDao().FindUser(model.CreateBy);
                    ViewBag.perInfo = new PersonalDao().ViewDetail(user.CodeID);
                    ViewBag.detail = model;
                    ViewBag.comInfo = new InfoComDao().ViewDetail("Main");

                    ViewBag.perName1 = new UserDao().GetNameID(model.Approve1Name);
                    ViewBag.perName2 = new UserDao().GetNameID(model.Approve2Name);
                    ViewBag.perName3 = new UserDao().GetNameID(model.Approve3Name);
                    ViewBag.perName4 = new UserDao().GetNameID(model.Approve4Name);
                    return View();
                }
                catch
                {
                    TempData["Message"] = "0:Trang này không tồn tại";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }

        }
        [HttpPost]
        public ActionResult Approve1Change(long id, int type,string note1)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string AppName = new ContractSignDao().ViewDetail(id).Approve1Name;       
            if (session.UserName == AppName)
            {
                bool kq = new ContractSignDao().UpdateApprove1(id, Convert.ToBoolean(type),note1);
                if (kq)
                {TempData["Message"] = "1:Thao tác thành công";}
                else
                { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI "; }
            }
            else
            {TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI";}
            return Json(new
            {status = true});
        }
        [HttpPost]
        public ActionResult Approve2Change(long id, int type,string note2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string AppName = new ContractSignDao().ViewDetail(id).Approve2Name;
            if (session.UserName == AppName)
            {
                bool kq = new ContractSignDao().UpdateApprove2(id, Convert.ToBoolean(type),note2);
                if (kq)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            }
            else
            { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            return Json(new
            { status = true });
        }
        [HttpPost]
        public ActionResult Approve3Change(long id, int type, string note3)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string AppName = new ContractSignDao().ViewDetail(id).Approve3Name;
            if (session.UserName == AppName)
            {
                bool kq = new ContractSignDao().UpdateApprove3(id, Convert.ToBoolean(type),note3);
                if (kq)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            }
            else
            { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            return Json(new
            { status = true });
        }
        [HttpPost]
        public ActionResult Approve4Change(long id, int type,string note4)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string AppName = new ContractSignDao().ViewDetail(id).Approve4Name;
            if (session.UserName == AppName)
            {
                bool kq = new ContractSignDao().UpdateApprove4(id, Convert.ToBoolean(type),note4);
                if (kq)
                { TempData["Message"] = "1:Thao tác thành công"; }
                else
                { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            }
            else
            { TempData["Message"] = "0:Thao tác thất bại, không có quyền hoặc từ chối nhưng chưa có LÝ DO TỪ CHỐI"; }
            return Json(new
            { status = true });
        }
        [HttpPost]
        public ActionResult Edit(ContractSign work)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ContractSignDao().ViewDetail(work.ID);
            if (detail.CreateBy == session.UserName && detail.LinkFile0 == null)
            {
                string ketqua = new ContractSignDao().Update(work, session.UserName);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult uploadFileSFTP(long? sizef)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            long id = 13336;
            long iditem = 0;
            if (HttpContext.Request.Files.AllKeys.Any())
            {
                for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                {
                    var file = HttpContext.Request.Files["files" + i];
                    if (file != null)
                    {
                        Stream stream1 = file.InputStream;
                        var dao = new SFTPDao();
                        var itemf = dao.Property(id);
                        string link = new SFTPHelper().SFTPUploadFile(stream1, itemf.LinkFile + itemf.Name + "/" + file.FileName);
                        if (link != "error501")
                        {
                            long sizefile = 0;
                            int vitriN = file.FileName.LastIndexOf(".") + 1;
                            int chieudaiN = file.FileName.Length;
                            string typef = file.FileName.Substring(vitriN, chieudaiN - vitriN);
                            if (sizef != null) { sizefile = sizef.Value; }
                            var item = new SFTP { CreateBy = session.UserName, CreateDate = DateTime.Now, EditBy = session.UserName, TypeFile = typef, EditDate = DateTime.Now, LinkFile = itemf.LinkFile + itemf.Name + "/", Name = file.FileName, NameShow = file.FileName, Status = 1, Type = 1, Note = "", SizeKB = sizefile };
                            iditem = dao.Insert(item);
                            if (iditem > 0)
                            {
                                TempData["Message"] = "1:Lưu File thành công";
                            }
                            else
                            {
                                TempData["Message"] = "0:Lưu Database File thất bại";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "0:Lưu File thất bại";
                        }
                    }
                }
            }
            return Json(new
            {
                idsftp = iditem
            });
        }
        [HttpPost]
        public ActionResult uploadFileSFTP2(long? sizef,long idcon,string typelf)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ContractSignDao().ViewDetail(idcon);
            long id = 13336;
            long iditem = 0;
            if (HttpContext.Request.Files.AllKeys.Any() && session.UserName == detail.CreateBy)
            {
                for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                {
                    var file = HttpContext.Request.Files["files" + i];
                    if (file != null)
                    {
                        Stream stream1 = file.InputStream;
                        var dao = new SFTPDao();
                        var itemf = dao.Property(id);
                        string link = new SFTPHelper().SFTPUploadFile(stream1, itemf.LinkFile + itemf.Name + "/" + file.FileName);
                        if (link != "error501")
                        {
                            long sizefile = 0;
                            int vitriN = file.FileName.LastIndexOf(".") + 1;
                            int chieudaiN = file.FileName.Length;
                            string typef = file.FileName.Substring(vitriN, chieudaiN - vitriN);
                            if (sizef != null) { sizefile = sizef.Value; }
                            var item = new SFTP { CreateBy = session.UserName, CreateDate = DateTime.Now, EditBy = session.UserName, TypeFile = typef, EditDate = DateTime.Now, LinkFile = itemf.LinkFile + itemf.Name + "/", Name = file.FileName, NameShow = file.FileName, Status = 1, Type = 1, Note = "", SizeKB = sizefile };
                            iditem = dao.Insert(item);
                            if (iditem > 0)
                            {
                                new ContractSignDao().UpdateFile(idcon, iditem.ToString(), typelf);
                                TempData["Message"] = "1:Lưu File thành công";
                            }
                            else
                            {
                                TempData["Message"] = "0:Lưu Database File thất bại";
                            }
                        }
                        else
                        {
                            TempData["Message"] = "0:Lưu File thất bại";
                        }
                    }
                }
            }
            return Json(new
            {
                idsftp = iditem
            });
        }
        public FileResult DownloadFileSFTP(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            string typePermisson = "những ai được quyền download??";
            if (typePermisson != null)
            {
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
            else { return null; }
        }
        [HttpPost]
        public ActionResult removeFileSFTP(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            if (session.UserName == itemf.CreateBy)
            {
                bool ketqua = new SFTPHelper().DeleteFile(itemf.LinkFile + itemf.Name);
                if (ketqua)
                {
                    dao.Delete(id);
                }

                return Json(new
                {
                    idsftp = ketqua
                });
            }
            else {
                return Json(new
                {
                    idsftp = 0
                });
            }
        }
        public FileResult DownloadFileSFTPwithFooter(long id)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignCreate", session.UserName);
            if (quyen)
            {
                var con = new ContractSignDao().ViewDetail(id);
                var dao = new SFTPDao();
                var itemf = dao.Property(Convert.ToInt64(con.LinkFile));
                    var fileBytes = new SFTPHelper().DownloadFileStream(itemf.LinkFile, itemf.Name);
                string kt1 = (con.Approve1 == true) ? con.Approve1Name + " signed; " : "";
                string kt2 = (con.Approve2 == true) ? con.Approve2Name + " signed; " : "";
                string kt3 = (con.Approve3 == true) ? con.Approve3Name + " signed; " : "";
                string kt4 = (con.Approve4 == true) ? con.Approve4Name + " signed" : "";
                int code   = con.Code;
                string thongtinkyten =  kt1+kt2+kt3+kt4+" "+code;
                    var newfile = new ContractSignDao().AddFooterToPdf(fileBytes , thongtinkyten);
                    if (fileBytes != null)
                    {
                        TempData["Message"] = "1:Download file thành công";
                    }
                    else
                    {
                        TempData["Message"] = "0:Download file thất bại";
                    }
                    return File(newfile, System.Net.Mime.MediaTypeNames.Application.Octet, itemf.Name);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return null;
            }
          
           
        }
        [HttpPost]
        public ActionResult CreaterCancel(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new ContractSignDao().ViewDetail(id);
            if (detail.CreateBy == session.UserName)
            {
                string ketqua = new ContractSignDao().CreaterCancel(id, session.UserID);
                if (ketqua == "error")
                {
                    TempData["Message"] = "0:Thất bại";
                }
                else
                {
                    TempData["Message"] = "1:Thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không phải là người tạo yêu cầu";
            }

            return Json(new
            {
                status = true
            });
        }
        [HttpGet]
        public ActionResult ViewHistoryUpdate(string searchString, string status, int page = 1 , int pageSize = 20) 
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var quyen = new PermissionDao().CheckPermissionPRO("ContractSignCreate", session.UserName);
            if (quyen)
            {
                var model = new ContractSignDao().GetAllHistory(searchString, status, page,pageSize);
                return View(model);
            }
            else
            {
                TempData["Message"] = "0:Bạn không có quyền này";
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpGet]
        public ActionResult HistoryUpdate(long Id)
        {
            var model = new ContractSignDao().UpdateHistory(Id);
            return PartialView("_HistoryUpdate", model);
        }
    }
}
