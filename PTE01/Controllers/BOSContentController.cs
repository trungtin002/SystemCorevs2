using Model.Code;
using Model.Dao;
using Model.EF;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PTE01.Controllers.TAM
{
    public class BOSContentController : BaseController
    {
        public ActionResult Index(string searchString)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName))
            {
                var model = new BOSContentDao().ListAll(searchString);
                return View(model);
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }

        }
        public ActionResult Create()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName))
            {
              
                ViewBag.ListSelDept = new BOSDeptDao().ListAllGanted().ToList();
                return View();
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }

        }
        public ActionResult Edit(long ID)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (new PermissionDao().CheckPermissionPRO("CreateBOS", session.UserName))
            {
                var item = new BOSContentDao().ViewDetail(ID);
                if (!string.IsNullOrEmpty(item.ListDept))
                {
                    var ListDept = new List<BOSDept> { };
                    var ListD = item.ListDept?.Split(',')?.Select(Int32.Parse)?.ToList();
                    foreach (var Dep in ListD)
                    {
                        ListDept.Add(new BOSDeptDao().ViewDetail(Dep));
                    }
                    ViewBag.ListDept = ListDept;
                }
                ViewBag.ListSelDept = new BOSDeptDao().ListAllGanted().ToList();
               
                return View(item);
            }
            else
            {
                return RedirectToAction("Index", "BOS");
            }
        }
        [HttpPost]
        public ActionResult Create(BOSContent content)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            content.Status = true;
            content.CreateBy = session.UserName;
            content.CreateDate = DateTime.Now;
            content.EditBy = session.UserName;
            content.EditDate = DateTime.Now;
            new BOSContentDao().Insert(content);
            return RedirectToAction("Index", "BOSContent");
        }
        [HttpPost]
        public ActionResult Edit(BOSContent content)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            content.EditBy = session.UserName;
            content.EditDate = DateTime.Now;
            new BOSContentDao().Update(content);
            return RedirectToAction("Index", "BOSContent");
        }
        [HttpPost]
        public bool DelDept(long IDContent, string ID)
        {
            return new BOSContentDao().DelDept(IDContent, ID);
        }
    }
}
