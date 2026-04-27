////using Microsoft.AspNet.SignalR;
//using Model.Code;
//using Model.EF;
//using PTE01.SignalR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace PTE01.Controllers
//{
//    public class NotificationController : Controller
//    {


//        public ActionResult Index()
//        {
//            return View();
//        }
//        [HttpGet]
//        public ActionResult Create()
//        {
//            return View();
//        }
//        [HttpPost]
//        public ActionResult Create(Notification03 notification)
//        {
//            if (ModelState.IsValid)
//            {
//                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
//                NotificationAccess db = new NotificationAccess();
//                var item = new Notification03()
//                {
//                    UserID = notification.UserID,
//                    Message = notification.Message,
//                    LinkAct = "",
//                    CreateBy = session.UserID,
//                    CreateDate = DateTime.Now,
//                    NoteDate = DateTime.Now,
//                };
//                db.Notification03.Add(item);
//                db.SaveChanges();
//                // Lấy Hub context
//                var hubContext = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();

//                // Gọi phương thức trên client
//                hubContext.Clients.All.ReceiveNotification(notification.UserID, notification.Message);

//                return Json(new { success = true, message = "Thông báo đã được gửi." });
//            }

//            return View(notification);

//        }
//    }
//}
