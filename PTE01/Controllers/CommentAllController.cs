using Model.Code;
using Model.Dao;
using Model.EF;
using Model.View;
using ShopOnline1.Areas.Admin.Controllers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace PTE01.Controllers.TAM
{
    public class CommentAllController : BaseController
    {
        public ActionResult CommentAll(string type, string typeid)
        {
            ViewBag.ListUser = new DropDownSys().User();
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            //string link = Request.Url.PathAndQuery;
            var model = new CommentAllDao().ListView(type,typeid).ToList();
            foreach (var item in model)
            {
                item.Image = new UserDao().GetImage(item.CreateBy);
                item.Ilike = new StringHelper().ContainsVN(item.UserLike, session.UserName);
            }
            ViewBag.ListComment = model;
            ViewBag.UserName = session.UserName;
            ViewBag.type = type;
            ViewBag.typeid = typeid;
            return PartialView();
        }
        public JsonResult AddComment(string commentText, string type,string typeid)
        {
            int index = 0;
            var comment1 = commentText;
            while ((index = commentText.IndexOf("@(", index)) != -1)
            {
                try
                {
                    var y = 0;
                    var x = commentText.IndexOf("@(", index);
                    y = commentText.Substring(index).IndexOf(")") + 1;
                    index += "@(".Length;
                    comment1 = comment1.Replace(commentText.Substring(x, y), "<span style='color: blue'>" + commentText.Substring(x, y) + "</span>");
                }
                catch { }
            }
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            ////var listLink = link.Split('/').ToList();
            //string newlink = "";
            //for (var i = 3; i < listLink.Count(); i++)
            //{
            //    newlink += "/" + listLink[i];
            //}
            var item = new CommentAll { Text = comment1, CreateBy = session.UserName, Type = type,TypeID=typeid, Status = true, EditDate = DateTime.Now, CreateDate = DateTime.Now };
            item.UserName = new UserDao().ViewDetail(session.UserName).FullName;
            new CommentAllDao().Insert(item);
            return Json(new
            {
                userName = item.UserName,
                text = comment1,
                time = DateTime.Now,
                ID = item.ID,
                image = new UserDao().GetImage(session.UserName),
            });
        }
        //public JsonResult ReadMore(long id)
        //{
        //    var session = (UserLogin)Session[CommonConstants.USER_SESSION];
        //    var model = new CommentAllDao().ViewMore(id, session.UserName).ToList();
        //    return Json(new
        //    {
        //        status = new JavaScriptSerializer().Serialize(model)
        //    });
        //}
        public ActionResult GetListUser()
        {
            var model = new DropDownSys().User();
            return Json(new
            {
                model
            });
        }
        public JsonResult Like(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            new CommentAllDao().Like(id, session.UserName, type);
            return Json(new
            {
                status = true
            });
        }
        public JsonResult Hidden(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session.UserName == new CommentAllDao().ViewDetail(id).CreateBy)
            {
                new CommentAllDao().Hidden(id);
                return Json(new
                {
                    status = true
                });
            }
            else
            {
                return Json(new
                {
                    status = false
                });
            }
        }
        public JsonResult Edit(long id, string text)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            if (session.UserName == new CommentAllDao().ViewDetail(id).CreateBy)
            {
                new CommentAllDao().Update(id, text);
                return Json(new
                {
                    status = true
                });
            }
            else
            {
                return Json(new
                {
                    status = false
                });
            }
        }
    }
}
