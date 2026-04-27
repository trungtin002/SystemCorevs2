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
using System.Web.Script.Serialization;
using System.IO;
using static iTextSharp.text.pdf.AcroFields;

namespace PTE01.Controllers
{
    public class CRMCustomerController : BaseController
    {

        public ActionResult Index(string searchString, int page = 1, int pageSize = 50)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var dao = new CRMCustomerDao();
            IEnumerable<Customer01> model = null;
            model = dao.ListAllPaging(searchString, page, pageSize);
            ViewBag.Permission = new ContractSignDao().PermissionContract("CRM");
            ViewBag.SearchString = searchString;
            return View(model);

        }
        [HttpGet]
        public ActionResult Create()
        {
            Session["FOLDERPATH_SESSION"] = "CRMContact";
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {
            return View();
            }
            else
            { return RedirectToAction("Index", "Home"); }
        }

        [HttpPost]
        public ActionResult Create(CRMCustomer item)
        {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {       
                var dao = new CRMCustomerDao();
                var result= dao.Insert(item, session.UserName);
                return Redirect(Session["CurrentLink"].ToString());
            }
            else
            { return RedirectToAction("Index", "Home"); }
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {
            Session["FOLDERPATH_SESSION"] = "CRMContact";
            var model = new CRMCustomerDao().ViewDetail(id);

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];          
            var maNV = new UserDao().ViewDetail(session.UserName).CodeID;
            var maBP = new PersonalDao().ViewDetail(maNV).GroupID;
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            if (check || maBP == 11)
            {                
                ViewBag.ListNDA = new CRMCustomerNDADao().GetList(id);
                ViewBag.Contact = new CRMContactDao().ListforCus(id);
                //ViewBag.History = new CRMHisExchangeDao().ListforCus(id);
                //ViewBag.Revenue = new CRMRevenueDao().ListforCus(id); ;
                
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(CRMCustomer item)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new CRMCustomerDao().ViewDetail(item.ID);
            if (model.CreateBy == session.UserName)
            {
                var dao = new CRMCustomerDao();
                var result = dao.Update(item);
            }
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult InsertNDA (long id, string description, string linkFile)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var crm = new CRMCustomerDao().ViewDetail(id);
            var check = new PermissionDao().CheckPermissionPRO("CRMNDA", session.UserName);
            if (crm.CreateBy == session.UserName || check) 
            {
                var model = new CRMCustomerNDADao().Insert(id,description,linkFile,session.UserName);
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "1: Không có quyền thực hiện thao tác";
            }
            
            return Redirect(Session["CurrentLink"].ToString());
        }
        public FileResult DownloadFileSFTP(long iddoc)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ViewCRM", session.UserName);
            var nda = new CRMCustomerNDADao().ViewDetail(iddoc);
            if (check || nda.CreateBy == session.UserName)
            {
                var itemf = new SFTPDao().Property(Convert.ToInt64(nda.LinkFile));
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

    }
}
