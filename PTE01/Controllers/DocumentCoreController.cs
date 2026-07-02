using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Model.Code;
using Model.EF;
using Model.Dao;
using ShopOnline1.Areas.Admin.Controllers;
using System.IO;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
using Model.View;
using PagedList;




namespace PTE01.Controllers
{
    public class DocumentCoreController : BaseController
    {
        public ActionResult Index(string searchString, string type, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new DocumentCoreDao();
            var commentDao = new DocumentCoreCommentDao();

            var model = dao.ViewListPage(searchString, type, page, pageSize);
            
            var docIds = model.Select(x => x.ID).ToList();
            var approveStatuses = commentDao.CheckApproveBatch(docIds);
            foreach (var item in model)
            {
                if (approveStatuses.ContainsKey(item.ID))
                {
                    item.ApproveBPLQ = approveStatuses[item.ID];
                }
            }

            ViewBag.searchString = searchString;
            ViewBag.CountOwn = dao.CountOwn(session.UserName);
            ViewBag.CountQMS = dao.CountQMS();
            ViewBag.CountTPB = dao.CountTPB();
            ViewBag.CountBOD = dao.CountBOD();
            ViewBag.CountMyTask = dao.CountMyTask(session.UserID, session.UserName);
            ViewBag.CountOfficial = dao.CountOfficial();
            ViewBag.CountReject = dao.CountReject(null, null);
            ViewBag.CountBPLQ = dao.CountBPLQ();

            return View(model);
        }
        public ActionResult Index2(string CommentOwner, string CodeID, bool? myTask, bool? owner, bool? tbpchuaduyet, bool? qmschuaduyet, bool? bodchuaduyet, string bplienquanchuaduyet, bool? chuabanhanh, bool? rejected, int page = 1, int pageSize = 40)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new DocumentCoreDao();
            var commentDao = new DocumentCoreCommentDao();

            ViewBag.CountOwn = dao.CountOwn(session.UserName);
            ViewBag.CountQMS = dao.CountQMS();
            ViewBag.CountTPB = dao.CountTPB();
            ViewBag.CountBOD = dao.CountBOD();
            ViewBag.CountOfficial = dao.CountOfficial();
            ViewBag.CountMyTask = dao.CountMyTask(session.UserID, session.UserName);
            ViewBag.CountReject = dao.CountReject(null, null);
            ViewBag.CountBPLQ = dao.CountBPLQ();

            ViewBag.tbpchuaduyet = tbpchuaduyet;
            ViewBag.qmschuaduyet = qmschuaduyet;
            ViewBag.bodchuaduyet = bodchuaduyet;
            ViewBag.bplienquanchuaduyet = bplienquanchuaduyet;
            ViewBag.chuabanhanh = chuabanhanh;
            ViewBag.owner = owner;
            ViewBag.myTask = myTask;
            ViewBag.rejected = rejected;
            ViewBag.CodeId = CodeID;
            ViewBag.Comment = CommentOwner;

            IEnumerable<DocumentCoreIndex> model = new List<DocumentCoreIndex>();
            if (!string.IsNullOrEmpty(CommentOwner))
            {
                model = dao.ViewListComment(CommentOwner, page, pageSize);
            }
            else if (!string.IsNullOrEmpty(CodeID))
            {
                model = dao.ViewListTBP(CodeID, page, pageSize);
            }
            else if (myTask != null)
            {
                model = dao.ViewListPageMyTask(session.UserID, session.UserName, page, pageSize);
            }
            else if (owner != null)
            {
                model = dao.ViewListPageCreateBy(session.UserName, page, pageSize);
            }
            else if (tbpchuaduyet != null)
            {
                model = dao.ViewListPageNOTApprove1(page, pageSize);
            }
            else if (qmschuaduyet != null)
            {
                model = dao.ViewListPageNOTApprove2(page, pageSize);
            }
            else if (bodchuaduyet != null)
            {
                model = dao.ViewListPageNOTApprove3(page, pageSize);
            }
            else if (!String.IsNullOrEmpty(bplienquanchuaduyet))
            {
                var listIDcomment = commentDao.GetListNotApprove(bplienquanchuaduyet);
                model = dao.ViewListPageWithID(listIDcomment, page, pageSize);
            }
            else if (chuabanhanh != null)
            {
                model = dao.ViewListNotOfficial(page, pageSize);
            }
            else if (rejected != null)
            {
                model = dao.ViewListPageReject(page, pageSize);
            }

            // Batch process ApproveBPLQ
            var docIds = model.Select(x => x.ID).ToList();
            if (docIds.Any())
            {
                var approveStatuses = commentDao.CheckApproveBatch(docIds);
                foreach (var item in model)
                {
                    if (approveStatuses.ContainsKey(item.ID))
                    {
                        item.ApproveBPLQ = approveStatuses[item.ID];
                    }
                }
            }

            ViewBag.listsep2 = new PersonalGroupDao().GetListSep2();
            return View(model);
        }
        public ActionResult IndexCancel(string searching, int? type, int? month, int? year, int page = 1, int pageSize = 20)
        {
            Session["CurrentLink"] = HttpContext.Request.Url.AbsoluteUri;

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var dao = new DocumentCoreDao();
            var commentDao = new DocumentCoreCommentDao();

            var model = dao.ViewCancelDoc(
                searching,
                type,
                page,
                pageSize,
                session.UserName,
                session.UserID,
                month,
                year
            ); 
            
            // Batch process ApproveBPLQ
            var docIds = model.Select(x => x.ID).ToList();
            if (docIds.Any())
            {
                var approveStatuses = commentDao.CheckApproveBatch(docIds);
                foreach (var item in model)
                {
                    if (approveStatuses.ContainsKey(item.ID))
                    {
                        item.ApproveBPLQ = approveStatuses[item.ID];
                    }
                }
            }

            var listOfficial = new DocumentCoreOfficialDao().GetAll();
            ViewBag.listOfficial = listOfficial;
            ViewBag.searching = searching;
            ViewBag.type = type;
            ViewBag.Month = month;
            ViewBag.Year = year;

            ViewBag.CountTotal = dao.CountTotal(month, year);
            ViewBag.CountOwn = dao.CountOwnH(session.UserName, month, year);
            ViewBag.CountQMS = dao.CountQMSH(month, year);
            ViewBag.CountTPB = dao.CountTPBH(month, year);
            ViewBag.CountBOD = dao.CountBODH(month, year);
            ViewBag.CountMyTask = dao.CountMyTaskH(session.UserID, session.UserName, month, year);
            ViewBag.CountOfficial = dao.CountOfficialH(month, year);
            return View(model);
        }
        public ActionResult IndexGroup()
        {
            var model = new DocumentCoreGroupDao().ListAll();
            return View(model);
        }
        [HttpGet]
        public ActionResult EditGroup(long id)
        {
            var model = new DocumentCoreGroupDao().ViewDetail(id);
            ViewBag.listUser = new PersonalDao().DropdrowlistAllPersonal();
            var group = new PersonalGroupDao().ListAll2();
            ViewBag.listDept = group.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name + " ( " + (x.ParentID == null ? "BP" : "Nhóm") + " )"
            });
            ViewBag.listPosi = new PositionDao().ListAll();
            return View(model);
        }
        [HttpPost]
        public ActionResult EditGroup(DocumentCoreGroup item, long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var check = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            if (check)
            {
                var model = new DocumentCoreGroupDao().EditGroup(item, id);
                TempData["Message"] = "1:Lưu thành công";
            }
            else
            {
                TempData["Message"] = "0:Không có quyền thao tác này";
            }
            return Redirect("/DocumentCore/IndexGroup");
        }
        public ActionResult Create(long? id, string type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "DocCore/" + session.UserName;
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            if (id == null) return View();
            var model = new DocumentCoreDao().ViewDetail(id.Value);
            ViewBag.doc = model;
            var listItem = new DocumentCoreDao().ListItemSimilar();
            var listItem1 = new DocumentCoreDao().ListItemDoc();
            var list = new DocumentCoreDao().FindFullName(model.ItemID, listItem, listItem1);
            ViewBag.Products = list.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name,
                Selected = x.ID == model.ItemID
            }).ToList();
            string typefile = "null";
            try
            {
                typefile = new SFTPDao().Property(Convert.ToInt64(model.LinkFile)).TypeFile;
            }
            catch { }
            if (!string.IsNullOrEmpty(type))
            {
                var doc = new DocumentCoreOfficialDao().FindIDFormCore1(id.Value);
                ViewBag.docOfficial = doc;
            }
            ViewBag.typefile = typefile;
            ViewBag.type = type;
            return View(model);
        }
        public ActionResult CreateList()
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            Session["FOLDERPATH_SESSION"] = "DocCore/" + session.UserName;
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            return View();
        }
        //[HttpPost]
        //public string Upload(string baseData)
        //{
        //    var Name = "";
        //    try
        //    {
        //        if (HttpContext.Request.Files.AllKeys.Any())
        //        {
        //            for (int i = 0; i <= HttpContext.Request.Files.Count; i++)
        //            {
        //                var file = HttpContext.Request.Files["files" + i];
        //                if (file != null)
        //                {
        //                    Name = DateTime.Now.ToString("yyMMddHHmmss") + ".pdf";
        //                    var fileSavePath = System.IO.Path.Combine(Server.MapPath("/DocSign/temp"), Name);
        //                    file.SaveAs(fileSavePath);
        //                }
        //            }
        //        }
        //        return Name;
        //    }
        //    catch { return Name; }
        //}
        [HttpPost]
        public ActionResult Create(DocumentCore cate, string type)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                cate.CreateBy = session.UserName;
                cate.ListDept = new DocumentCoreDao().ListDept(cate.LinkFile);
                if (cate.Approve2Date != null && cate.ReasonType != "H")
                {
                    cate.Approve2 = true;
                    cate.Approve2Name = session.UserName;
                }
                cate.CreateDate = DateTime.Now;
                long newid = new DocumentCoreDao().Insert(cate);
                if (!string.IsNullOrEmpty(type))
                {
                    var listD = (cate.ListDept ?? "")
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(x => x.Trim())
                        .ToList();
                    new DocumentCoreCommentDao().Delete(cate.ID);
                    foreach (string d in listD)
                    {

                        var dep = new PersonalGroupDao().ViewDetail(Convert.ToInt64(d));
                        var comment = new DocumentCoreComment() { Approve = null, Comment = "", IDDC = newid, IDDept = dep.ID, ModifyDate = null, Owner = dep.Sep2 };
                        new DocumentCoreCommentDao().Insert(comment);
                    }
                }
                if (newid > 0)
                {
                    var model = new List<string>();
                    var TBP = new DocumentCoreDao().GetSep2(newid);
                    model.Add(TBP.Username);
                    new DocumentCoreDao().Notification(model, newid);
                }
                TempData["Message"] = "1:Lưu thành công";
                if (cate.ReasonType == "H")
                {
                    return Redirect("/DocumentCore/IndexCancel");
                }

            }
            catch { TempData["Message"] = "2:Lưu thất bại"; }

            return Redirect("/DocumentCore/Index");
        }
        [HttpGet]
        public ActionResult Edit(long id)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string createby = new DocumentCoreDao().ViewDetail(id).CreateBy;
            string createbycode = new UserDao().ViewDetail(createby).CodeID;
            var createbygroup = new PersonalDao().ViewDetail(createbycode).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var createrBGD = new PersonalGroupDao().ViewDetail(createbygroup).Sep3;
            var quyen2 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);
            var quyen3 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", session.UserName);
            var check1 = new PermissionDao().CheckPermissionPRO("ManageDocumentCoreOfficial", session.UserName);
            var check2 = new PermissionDao().CheckPermissionPRO("ViewDocumentCoreOfficial", session.UserName);
            var model = new DocumentCoreDao().ViewDetail(id);
            var listOwnerComment = new DocumentCoreCommentDao().GetListOwner(id);
            ///////////////////
            //lỗi hiện mã vật tư
            var list = new ItemDao().FindFullName(model.ItemID);
            ViewBag.Products = list.Select(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.Name,
                Selected = x.ID == model.ItemID
            }).ToList();
            //DANH SÁCH TÀI LIỆU CÙNG MÃ TÀI LIỆU
            var docCore = new DocumentCoreDao().ViewDetail(id);
            ViewBag.listTheSame = new DocumentCoreOfficialDao().GetListSameCode(docCore.ItemID, docCore.GroupID, docCore.DocCode);
            ViewBag.listTheSameItem = new DocumentCoreOfficialDao().GetListSameGroup(docCore.GroupID, docCore.DocCode);
            ViewBag.checkAppBP = new DocumentCoreCommentDao().CheckApprove(id);
            ViewBag.docCore = docCore;

            //
            if (session.UserID == createrTBP || session.UserID == createrBGD || session.UserName == createby || quyen2 || quyen3 || check1 || check2 || listOwnerComment.Contains(session.UserID))
            {


                Session["FOLDERPATH_SESSION"] = "DocCore/" + session.UserName;
                ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
                ViewBag.listproduct = new ItemDao().ListNameProduct();
                ViewBag.listpergroup = new PersonalGroupDao().ListAllBPPrimary();
                ViewBag.listper = new PersonalDao().DropdrowlistAllPersonal();
                ViewBag.listcomment = new DocumentCoreCommentDao().ViewListPage(id);
                ViewBag.listPcomment = new DocumentCoreCommentDao().ViewListPageP(id);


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
                TempData["Message"] = "0:Bạn không có quyền vào đây";
                return Redirect("/DocumentCore/Index");
            }
        }
        [HttpPost]
        public ActionResult Edit(DocumentCore cate, string action)
        {

            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            string createby = new DocumentCoreDao().ViewDetail(cate.ID).CreateBy;
            //chức năng sửa BP liên quan
            var check = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);

            if (check)
            {
                var kq = new DocumentCoreDao().UpdateListDept(cate.ID, cate.ListDept);
                var kqPer = new DocumentCoreDao().UpdateListPer(cate.ID, cate.ListPer);

                try
                {
                    if (cate.ListDept != null)
                    {
                        string[] listD = cate.ListDept.Split(',');
                        new DocumentCoreCommentDao().Delete(cate.ID);
                        foreach (string d in listD)
                        {
                            var dep = new PersonalGroupDao().ViewDetail(Convert.ToInt64(d));
                            var comment = new DocumentCoreComment() { Approve = null, Comment = "", IDDC = cate.ID, IDDept = dep.ID, ModifyDate = null, Owner = dep.Sep2 };
                            new DocumentCoreCommentDao().Insert(comment);
                        }

                    }
                    if (cate.ListPer != null)
                    {
                        string[] listP = cate.ListPer.Split(',');
                        new DocumentCoreCommentDao().DeletePer(cate.ID);
                        foreach (string d in listP)
                        {
                            var comment = new DocumentCoreComment() { Approve = null, Comment = "", IDDC = cate.ID, IDDept = 0, ModifyDate = null, Owner = d };
                            new DocumentCoreCommentDao().InsertPer(comment);
                        }
                    }

                }
                catch { }
                if (kq)
                {
                    TempData["Message"] = "1:Lưu thông tin thành công";
                }
                else
                {
                    TempData["Message"] = "0:Lưu thông tin thất bại";
                }

            }
            if (session.UserName == createby && action == "save")
            {
                var kq = new DocumentCoreDao().Update(cate);
                if (kq)
                {
                    TempData["Message"] = "1:Lưu thông tin thành công";
                }
                else
                {
                    TempData["Message"] = "0:Lưu thông tin thất bại";
                }

            }
            return RedirectToAction("Edit", "DocumentCore", new { id = cate.ID });
        }
        [HttpPost]
        public ActionResult ApproveComChange(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string owner = new DocumentCoreCommentDao().ViewDetail(id).Owner;
            if (session.UserID == owner)
            {
                bool kq = new DocumentCoreCommentDao().UpdateApprove(id, Convert.ToBoolean(type));
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Chưa có ghi chú khi từ chối";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult CommentChange(long id, string com)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string owner = new DocumentCoreCommentDao().ViewDetail(id).Owner;
            if (session.UserID == owner)
            {
                bool kq = new DocumentCoreCommentDao().UpdateComment(id, com);
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        //chức năng Comment
        [HttpPost]
        public ActionResult Approve1Change(long id, int type, string note1)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string createby = new DocumentCoreDao().ViewDetail(id).CreateBy;
            string createbycode = new UserDao().ViewDetail(createby).CodeID;
            var createbygroup = new PersonalDao().ViewDetail(createbycode).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var createrBGD = new PersonalGroupDao().ViewDetail(createbygroup).Sep3;

            if (session.UserID == createrTBP || session.UserID == createrBGD)
            {
                bool kq = new DocumentCoreDao().UpdateApprove1(id, Convert.ToBoolean(type), session.UserName);
                if (kq)
                {
                    var model = new PermissionDao().GetApprove("ApprovalDocumentCore2");
                    new DocumentCoreDao().Notification(model, id);
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {

                    TempData["Message"] = "0:Chưa ghi lý do từ chối";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        //chức năng Comment
        [HttpPost]
        public ActionResult Note1Change(long id, string note1)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            string createby = new DocumentCoreDao().ViewDetail(id).CreateBy;
            string createbycode = new UserDao().ViewDetail(createby).CodeID;
            var createbygroup = new PersonalDao().ViewDetail(createbycode).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var createrBGD = new PersonalGroupDao().ViewDetail(createbygroup).Sep3;
            if (session.UserID == createrTBP || session.UserID == createrBGD)
            {
                bool kq = new DocumentCoreDao().Note1Approve1(id, session.UserName, note1);
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult Approve2Change(long id, int type, string note2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);
            if (quyen == true)
            {
                bool kq = new DocumentCoreDao().UpdateApprove2(id, Convert.ToBoolean(type), session.UserName);
                if (kq)
                {

                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Chưa ghi lý do từ chối ";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        //chức năng Comment
        [HttpPost]
        public ActionResult Note2Change(long id, string note2)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);
            if (quyen == true)
            {
                bool kq = new DocumentCoreDao().Note2Approve2(id, session.UserName, note2);
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        //chức năng Comment
        [HttpPost]
        public ActionResult Note3Change(long id, string note3)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", session.UserName);
            if (quyen == true)
            {
                bool kq = new DocumentCoreDao().Note3Approve3(id, session.UserName, note3);
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Thao tác thất bại";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult Approve3Change(long id, int type)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            /////check Permission////
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", session.UserName);
            if (quyen == true)
            {
                bool kq = new DocumentCoreDao().UpdateApprove3(id, Convert.ToBoolean(type), session.UserName);
                if (kq)
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
                else
                {
                    TempData["Message"] = "0:Chưa ghi lý do từ chối hoặc QMS chưa duyệt";
                }
            }
            else
            {
                TempData["Message"] = "0:Thao tác thất bại, không có quyền thực hiện chức năng này";
            }
            return Json(new
            {
                status = true
            });
        }
        public ActionResult EditList(long id)
        {
            return View();
        }
        public ActionResult Detail(long id)
        {

            return View();
        }
        [HttpPost]
        public ActionResult uploadFileSFTP(long? sizef)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            long id = 325;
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
            var dao = new SFTPDao();
            var itemf = dao.Property(id);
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
        //chức năng xóa
        [HttpPost]
        public ActionResult Delete(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new DocumentCoreDao().ViewDetail(id);
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);
            if (detail.CreateBy == session.UserName || quyen == true)
            {
                var ketqua = new DocumentCoreDao().Cancel(id);
                if (!ketqua)
                {
                    TempData["Message"] = "0:Đã duyệt, không thể xóa";
                }
                else
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không phải là người tạo yêu cầu hoặc bạn không có quyền";
            }

            return Json(new
            {
                status = true
            });
        }
        [HttpPost]
        public ActionResult Cancel(long id)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var detail = new DocumentCoreDao().ViewDetail(id);
            var quyen = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", session.UserName);
            if (quyen == true)
            {
                var ketqua = new DocumentCoreDao().Delete(id);
                if (!ketqua)
                {
                    TempData["Message"] = "0:Đã duyệt, không thể xóa";
                }
                else
                {
                    TempData["Message"] = "1:Thao tác thành công";
                }
            }
            else
            {
                TempData["Message"] = "0:Thất bại, bạn không phải là người tạo yêu cầu hoặc bạn không có quyền";
            }

            return Json(new
            {
                status = true
            });
        }
        public JsonResult GetID2(string id)
        {
            var id2 = new ItemDao().GetID2(id);
            return Json(id2, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult FindFullNameVT(string name)
        {
            var model = new DocumentCoreDao().FindItem(name).ToList();
            return Json(new
            {
                status = new JavaScriptSerializer().Serialize(model)
            });

        }
        [HttpPost]
        public JsonResult FindDocGroup(long id)
        {
            var model = new DocumentCoreGroupDao().ViewDetail(id);
            return Json(model, JsonRequestBehavior.AllowGet);

        }
        [HttpGet]
        public ActionResult BackPrevious()
        {
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpPost]
        public ActionResult SendNotification(string Ids, string users)
        {
            var session = (UserLogin)Session[CommonConstants.USER_SESSION];
            var model = new DocumentCoreDao().SendMailNotification(Ids, users, session.UserID);
            return Redirect(Session["CurrentLink"].ToString());
        }
        [HttpGet]
        public ActionResult ListItem(string searching, int page = 1, int pageSize = 20)
        {
            ViewBag.listgroup = new DocumentCoreGroupDao().ListAll();
            ViewBag.docItem = new ItemSimilarDao().GetAll();
            ViewBag.docOfficial = new DocumentCoreOfficialDao().GetAll();
            ViewBag.docOfficialItem = new DocumentCoreOfficialDao().GetAllDocItem();

            if (string.IsNullOrEmpty(searching))
            {
                var emptyModel = new List<Dropdownlist2>().ToPagedList(1, pageSize);
                return View(emptyModel);
            }
            else
            {
                var listItem = new DocumentCoreDao().ListItemSimilar();
                var listItem1 = new DocumentCoreDao().ListItemDoc();
                var model = new DocumentCoreDao().GetItems(searching, listItem, listItem1, page, pageSize);
                return View(model);
            }

        }

        [HttpGet]
        public ActionResult CountNotApprove()
        {
            var model = new DocumentCoreDao().ListUserApprove();
            return View(model);
        }
        public ActionResult ListTBPsPending()
        {
            var doc = new DocumentCoreDao();
            var TBPs = doc.GetListTBP();
            var docs = doc.GetListDoc();
            var comment = new DocumentCoreCommentDao().GetListComment();
            var result = doc.CountPendingTBP(docs, TBPs, comment);
            var model = doc.TbpPending(TBPs, result);
            return View(model);
        }
        [HttpPost]
        public JsonResult CheckGroup(string itemId2, string groupId)
        {
            if (string.IsNullOrEmpty(itemId2))
                return Json(new
                {
                    status = false,
                });
            var model = new DocumentCoreDao().CheckGroup(itemId2, groupId);
            if (model)
            {
                return Json(new
                {
                    status = true,
                });
            }
            else
            {
                return Json(new
                {
                    status = false,
                });
            }
        }
       
        public ActionResult ViewFileSFTP(long id)
        {
            var dao = new SFTPDao();
            var itemf = dao.Property(id);

            if (itemf == null) return HttpNotFound();

            ViewBag.Id = id;
            ViewBag.FileName = itemf.Name;

            return View();

        }
        public FileResult GetVideoSource(long id)
        {
            var dao = new SFTPDao();
            var itemf = dao.Property(id);
            var fileBytes = new SFTPHelper().DownloadFileStream(itemf.LinkFile, itemf.Name);

            if (fileBytes != null)
            {
                var ms = new System.IO.MemoryStream(fileBytes);
                return File(ms, "video/mp4");
            }
            return null;
        }
        public ActionResult ViewPDFSFTP(string Path, long iddoc, int? timeout, int zoom = 100)
        {
            try
            {
                var session = (UserLogin)Session[CommonConstants.USER_SESSION];
                var person = new PersonalDao().ViewDetail(session.UserID);
                var doc = new DocumentCoreDao().ViewDetail(iddoc);

                var itemf = new SFTPDao().Property(Convert.ToInt64(doc.LinkFile));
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
            catch
            { ViewBag.ok = false; }
            return View();
        }

    }
}
