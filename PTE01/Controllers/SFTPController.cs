using Model.Code;
using Model.Dao;
using Model.EF;
using Model.View;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using static iTextSharp.text.pdf.AcroFields;

namespace PTE01.Controllers
{
    public class SFTPController : BaseController
    {
        //
        // GET: /Test/

        public ActionResult Index(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            try
            {
                var model = new SFTPDao().FolderShowList(id);
                ViewBag.idcurrentfolder = id;
                ViewBag.listUser = new UserDao().DropdrowlistAllUser();
                return View(model);
            }
            catch
            {
                return View();
            }
        }
        public ActionResult Index2(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];      
            try
            {
                var model = new SFTPDao().FolderShowList(id);
                ViewBag.idcurrentfolder= id;
                return View(model);
            }
            catch
            {
                return View();
            }
        }
        public JsonResult GetPermissionFolder(long id)
        {
            List<Model.View.BaseUserPermission1> model = new SFTPPermissionDao().GetList(id);
            return Json(new
            {
                status = new JavaScriptSerializer().Serialize(model)
            });

        }
        [HttpPost]
        public ActionResult uploadFileSFTP(long id, long?sizef)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();

            if (HttpContext.Request.Files.AllKeys.Any())
            {
                for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
                {
                    var file = HttpContext.Request.Files["files" + i];
                    if (file != null)
                    {
                        Stream stream1 = file.InputStream;
                        var dao = new SFTPDao();
                        var itemf =dao.Property(id);
                        string link = new SFTPHelper().SFTPUploadFile(stream1, itemf.LinkFile + itemf.Name + "/"+file.FileName);
                        if (link != "error501")
                        {
                            long sizefile = 0;
                            if (sizef != null) { sizefile=sizef.Value; }
                            var item = new SFTP { CreateBy = session.UserName, CreateDate = DateTime.Now, EditBy = session.UserName, EditDate = DateTime.Now, LinkFile = itemf.LinkFile + itemf.Name + "/", Name = file.FileName,NameShow = file.FileName, Status = 1, Type = 1, Note = "",SizeKB=sizefile };
                            long iditem = dao.Insert(item);
                            if(iditem>0)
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
                status = true
            });
        }
        [HttpPost]
        public ActionResult createNewFolderSFTP(long id,string name, string des)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();

            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            var link = new SFTPHelper().CreateFoder(itemf.LinkFile + itemf.Name + "/"+name);          
            if (link != "error501")
                        {

                            var item = new SFTP { CreateBy = session.UserName, CreateDate = DateTime.Now, EditBy = session.UserName, EditDate = DateTime.Now, LinkFile = itemf.LinkFile + itemf.Name + "/", Name = name, NameShow = name, Status = 1, Type = 0, Note = des };
                            long iditem = dao.Insert(item);
                            if (iditem > 0)
                            {
                                TempData["Message"] = "1:Tạo folder thành công";
                            }
                            else
                            {
                                TempData["Message"] = "0:Lưu Database File thất bại";
                            }

                        }
            else
            {
                TempData["Message"] = "0:Tạo folder thất bại";
            }
            return Json(new
            {
                status = true
            });
        }
        
       
 
        public FileResult DownloadFileSFTP(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            long idfolder = dao.GetIDParentFolder(itemf.LinkFile);
            string typePermisson = new SFTPPermissionDao().GetTypePer(idfolder, session.UserName);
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
        public ActionResult DeleteFileSFTP(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();

            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            dao.Delete(id);
            var link = new SFTPHelper().DeleteFile(itemf.LinkFile + itemf.Name);
            if (link != false)
            {
                TempData["Message"] = "1:Xóa file thành công";
            }
            else
            {
                TempData["Message"] = "0:Xóa file thất bại";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult RenameFileFolder(long id,string newname)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();

            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            var link = new SFTPHelper().RenameFile(itemf.LinkFile + itemf.Name, itemf.LinkFile+ newname);
            if (link !=false)
            {

              
                bool kq = dao.UpdateNameShow(id,newname);
                if (kq ==true)
                {
                    TempData["Message"] = "1:Thay đổi tên thành công";
                }
                else
                {
                    TempData["Message"] = "0:Lưu Database File thất bại";
                }

            }
            else
            {
                TempData["Message"] = "0:Thay đổi tên thất bại";
            }
            return Json(new
            {
                status = true
            });
        }

        [HttpPost]
        public ActionResult AddUserPermission(long id, string listU, string secT)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();
            try
            {
                List<string> listUser = listU.Split(',').ToList();
                foreach (string username in listUser)
                {
                    var checkU= new UserDao().ViewDetail(username);
                    var item = new SFTPPermission { IDLink = id,Username=checkU.Username,Type=secT,Status=1 };
                    long iditem = new SFTPPermissionDao().Insert(item);
                }
                 TempData["Message"] = "1:Thêm user thành công";
            }
            catch { }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult RemoveUserPermission(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            new SFTPPermissionDao();
            try
            {
                new SFTPPermissionDao().Delete(id);
                TempData["Message"] = "1:Xóa user thành công";
            }
            catch { }
            return Json(new
            {
                status = true
            });
        }



    }
}
