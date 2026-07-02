using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using PagedList;
using Model.Code;
using Model.View;
using System.Text;
using Org.BouncyCastle.Asn1.Crmf;
using static iTextSharp.text.pdf.AcroFields;
using Renci.SshNet;
using Org.BouncyCastle.Crypto;
using System.Net.PeerToPeer;
using Org.BouncyCastle.Bcpg;
using iTextSharp.text;
using System.Web.UI;
using System.Collections;


namespace Model.Dao
{
    public class DocumentCoreDao
    {
        DataAccess db = null;
        public DocumentCoreDao()
        {
            db = new DataAccess();
        }
        //Get ListDoc Query
        public IQueryable<DocumentCoreIndex> GetListDocQuery()
        {
            var ids = db.DocumentCoreOfficials.Select(x => x.CoreID);
            return from a in db.DocumentCores
                   join g in db.DocumentCoreGroups on a.GroupID equals g.ID
                   join u in db.Users on a.CreateBy equals u.Username
                   join p in db.Personals on u.CodeID equals p.ID
                   join pg in db.PersonalGroups on p.GroupID equals pg.ID
                   where a.Status != "Cancel" && !ids.Contains(a.ID)
                   select new DocumentCoreIndex
                   {
                       ID = a.ID,
                       CreateBy = a.CreateBy,
                       ReasonType = a.ReasonType,
                       Approve1 = a.Approve1,
                       Approve2 = a.Approve2,
                       ItemID = a.ItemID,
                       CreateDate = a.CreateDate,
                       Approve3 = a.Approve3,
                       Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                       GroupName = g.Name,
                       LinkFile = a.LinkFile,
                       ReasonDesc = a.ReasonDesc,
                       Tag = a.Tag,
                       CreateGroupName = pg.Name,
                       ApproveBPLQ = 0,
                       TBP = pg.Sep2,
                       ListDept = a.ListDept,
                       DocCode = a.DocCode
                   };
        }

        public List<DocumentCoreIndex> GetListDoc()
        {
            return GetListDocQuery().ToList();
        }
        public List<string> ItemDoc(string id)
        {
            var model = db.DocumentCoreOfficialItems.FirstOrDefault(x => x.ItemID == id).DocId;
            return model.Split(',').ToList();
        }
        public string ListItemSimilar()
        {
            var data = db.ItemSimilars
                         .Where(x => x.ItemID2 != null && x.ItemID2 != "")
                         .Select(x => new
                         {
                             ItemID = x.ItemID1,
                             ChildIDs = x.ItemID1 + "," + x.ItemID2
                         })
                         .ToList();

            var result = string.Join(",",
                data.Select(x => $"{x.ChildIDs}")
            );
            return result;
        }
        public string ListItemDoc()
        {
            var model = (from a in db.Items
                         join d in db.DocumentCoreOfficialItems
                         on a.ID equals d.ItemID
                         where a.Status == true
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                         }).ToList();
            var result = string.Join(",",
               model.Select(x => $"{x.ID}")
           );
            return result;
        }
        public List<long> ListIDsOfficial()
        {
            return db.DocumentCoreOfficials
                     .Select(x => x.CoreID)
                     .ToList();
        }
        public IEnumerable<DocumentCoreComment> GetApproveTBPDocIds(string userCode)
        {
            var model = db.DocumentCoreComments
                .Where(x => x.Owner == userCode)
                .ToList();

            return model;
        }
        public List<long> GetAllRejectIds()
        {
            return db.DocumentCoreComments
                     .Where(x => x.Approve == false)
                     .Select(x => x.IDDC)
                     .Distinct()
                     .ToList();
        }
        public int CountOwn(string user)
        {
            return db.DocumentCores.Count(x => x.CreateBy == user && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }

        public int CountTPB()
        {
            return db.DocumentCores.Count(x => x.Approve1 == null && x.Approve3 == null && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }
        public int CountQMS()
        {
            return db.DocumentCores.Count(x => x.Approve2 == null && x.Approve1 == true && x.Approve3 == null && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }
        public int CountBOD()
        {
            return db.DocumentCores.Count(x => x.Approve3 == null && x.Approve2 == true && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }
        public int CountOfficial()
        {
            return db.DocumentCores.Count(x => x.Approve3 == true && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }
        public int CountBPLQ()
        {
            var pendingDocIds = db.DocumentCoreComments.Where(x => x.Approve == null).Select(x => x.IDDC);
            return db.DocumentCores.Count(x => !string.IsNullOrEmpty(x.ListDept) && pendingDocIds.Contains(x.ID) && x.Approve1 == true && x.Approve2 == true && x.Approve3 == null && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
        }
        public int CountReject(int? month, int? year)
        {
            var rejectIds = GetAllRejectIds();
            var query = db.DocumentCores.Where(x => (x.Approve1 == false || x.Approve2 == false || x.Approve3 == false || rejectIds.Contains(x.ID)) && x.ReasonType != "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));

            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);

            return query.Count();
        }
        public int CountMyTask(string userCode, string username)
        {
            var quyen2 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", username);
            var quyen3 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", username);
            
            var TBPs = db.DocumentCoreComments.Where(x => x.Owner == userCode && x.Approve == null).Select(x => x.IDDC);
            
            // For MyTask, we need to join to get TBP from PersonalGroups and DocumentCoreGroups to match GetListDocQuery
            var query = from a in db.DocumentCores
                        join g in db.DocumentCoreGroups on a.GroupID equals g.ID
                        join u in db.Users on a.CreateBy equals u.Username
                        join p in db.Personals on u.CodeID equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        where a.Status != "Cancel" && a.ReasonType != "H" && !db.DocumentCoreOfficials.Any(o => o.CoreID == a.ID)
                        select new { a.ID, a.Approve1, a.Approve2, a.Approve3, TBP = pg.Sep2 };

            var filteredQuery = query.Where(x => (x.TBP == userCode && x.Approve1 == null && x.Approve3 == null) 
                                    || (TBPs.Contains(x.ID) && x.Approve3 == null) 
                                    || ((x.Approve3 == true || x.Approve1 == true) && x.Approve2 == null && quyen2) 
                                    || (x.Approve1 == true && x.Approve2 == true && x.Approve3 == null && quyen3 
                                        && !db.DocumentCoreComments.Any(a => a.Approve == true && a.IDDC == x.ID && a.Owner == userCode)));
            
            return filteredQuery.Count();
        }
        public int CountTotal(int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));

            if (month.HasValue)
            {
                query = query.Where(x => x.CreateDate.Month == month.Value);
            }

            if (year.HasValue)
            {
                query = query.Where(x => x.CreateDate.Year == year.Value);
            }

            return query.Count();
        }
        public int CountOwnH(string user, int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.CreateBy == user && (x.Approve1 != true || x.Approve2 != true || x.Approve3 != true) && x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);
            return query.Count();
        }
        public int CountTPBH(int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.Approve1 == null && x.Approve3 == null && x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);
            return query.Count();
        }
        public int CountQMSH(int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.Approve2 == null && x.Approve1 == true && x.Approve3 == null && x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);
            return query.Count();
        }
        public int CountBODH(int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.Approve3 == null && x.Approve2 == true && x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);
            return query.Count();
        }
        public int CountOfficialH(int? month, int? year)
        {
            var query = db.DocumentCores.Where(x => x.Approve3 == true && x.ReasonType == "H" && x.Status != "Cancel" && !db.DocumentCoreOfficials.Any(o => o.CoreID == x.ID));
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);
            return query.Count();
        }
        public int CountMyTaskH(string userCode, string username, int? month, int? year)
        {
            var quyen2 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", username);
            var quyen3 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", username);
            
            var TBPs = db.DocumentCoreComments.Where(x => x.Owner == userCode && x.Approve == null).Select(x => x.IDDC);
            
            var query = from a in db.DocumentCores
                        join g in db.DocumentCoreGroups on a.GroupID equals g.ID
                        join u in db.Users on a.CreateBy equals u.Username
                        join p in db.Personals on u.CodeID equals p.ID
                        join pg in db.PersonalGroups on p.GroupID equals pg.ID
                        where a.Status != "Cancel" && a.ReasonType == "H" && !db.DocumentCoreOfficials.Any(o => o.CoreID == a.ID)
                        select new { a.ID, a.Approve1, a.Approve2, a.Approve3, a.CreateDate, TBP = pg.Sep2 };
            
            if (month.HasValue) query = query.Where(x => x.CreateDate.Month == month.Value);
            if (year.HasValue) query = query.Where(x => x.CreateDate.Year == year.Value);

            var filteredQuery = query.Where(x => (x.TBP == userCode && x.Approve1 == null && x.Approve3 == null) 
                                    || (TBPs.Contains(x.ID) && x.Approve3 == null)
                                    || ((x.Approve3 == true || x.Approve1 == true) && x.Approve2 == null && quyen2)
                                    || (x.Approve1 == true && x.Approve2 == true && x.Approve3 == null && quyen3 
                                        && !db.DocumentCoreComments.Any(a => a.Approve == true && a.IDDC == x.ID && a.Owner == userCode)));
            
            return filteredQuery.Count();
        }
        public int CountTicket(long? month, long? year)
        {
            var doc = db.DocumentCores.ToList();
            if (month != null && year != null) return doc.Count(x => x.CreateDate.Month == month && x.CreateDate.Year == year);
            return doc.Count();
        }
        public int CountAccept(long? month, long? year)
        {
            var ids = ListIDsOfficial();
            var doc = db.DocumentCores.Where(x => x.Approve3 == true).ToList();
            if (month != null && year != null) return doc.Count(x => !ids.Contains(x.ID) && x.CreateDate.Month == month && x.CreateDate.Year == year);
            return doc.Count(x => !ids.Contains(x.ID));
        }
        public int CountNOTAccept(long? month, long? year)
        {
            var ids = ListIDsOfficial();
            var doc = db.DocumentCores.Where(x => x.Approve3 == null).ToList();
            if (month != null && year != null) return doc.Count(x => !ids.Contains(x.ID) && x.CreateDate.Month == month && x.CreateDate.Year == year);
            return doc.Count(x => !ids.Contains(x.ID));
        }
        public int CountReject(long? month, long? year)
        {
            var rejectIds = GetAllRejectIds();

            var query = GetListDocQuery().Where(x =>
                x.Approve1 == false ||
                x.Approve2 == false ||
                x.Approve3 == false ||
                rejectIds.Contains(x.ID)
            );

            if (month != null && year != null)
            {
                query = query.Where(x =>
                    x.CreateDate.Month == month &&
                    x.CreateDate.Year == year
                );
            }

            return query.Count();
        }
        public int CountPublish(long? month, long? year)
        {
            if (month != null && year != null) return db.DocumentCoreOfficials.Count(x => x.CreateDate.Month == month && x.CreateDate.Year == year);
            return db.DocumentCoreOfficials.Count();
        }
        public long Insert(DocumentCore item)
        {
            db.DocumentCores.Add(item);
            db.SaveChanges();
            SendMail(item.ID);

            return item.ID;
        }
        //chức năng upload lại tài liệu
        public bool Update(DocumentCore entity)
        {
            try
            {
                var temp = db.DocumentCores.Find(entity.ID);
                if (temp.Approve1 != true || temp.Approve2 != true || temp.Approve3 != true)
                {
                    temp.ItemID = entity.ItemID;
                    temp.ReasonType = entity.ReasonType;
                    temp.Description = entity.Description;
                    temp.GroupID = entity.GroupID;
                    temp.Origin = entity.Origin;
                    temp.Tag = entity.Tag;
                    temp.DocCode = entity.DocCode;
                    temp.ReasonDesc = entity.ReasonDesc;
                    temp.Status = entity.Status;
                    temp.LinkFile = entity.LinkFile;
                    temp.TypeDrawing = entity.TypeDrawing;
                    temp.Version = entity.Version;
                    temp.Approve1 = null;
                    temp.Approve1Date = null;
                    temp.Approve1Name = null;
                    temp.Approve2 = null;
                    temp.Approve2Date = null;
                    temp.Approve2Name = null;
                    temp.Approve3 = null;
                    temp.Approve3Date = null;
                    temp.Approve3Name = null;
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool QMSUpdate(DocumentCore entity)
        {
            try
            {
                var temp = db.DocumentCores.Find(entity.ID);
                temp.ItemID = entity.ItemID;
                temp.ReasonType = entity.ReasonType;
                temp.Description = entity.Description;
                temp.GroupID = entity.GroupID;
                temp.Origin = entity.Origin;
                temp.Tag = entity.Tag;
                temp.DocCode = entity.DocCode;
                temp.Status = entity.Status;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateListDept(long id, string listD)
        {
            try
            {
                var temp = db.DocumentCores.Find(id);
                if (temp == null) return false;

                if (string.IsNullOrWhiteSpace(listD))
                {
                    temp.ListDept = null;
                    var noti = db.DocumentCoreComments.Where(x => x.IDDC == id && x.IDDept != 0);
                    db.DocumentCoreComments.RemoveRange(noti);
                    db.SaveChanges();
                    return true;
                }

                temp.ListDept = listD;

                db.SaveChanges();
                SendMailTBPs(temp.ID);
                var perGroup = listD
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();
                var listTBPs = new PersonalGroupDao()
                    .GetAllSep2(perGroup)
                    .Select(x => x.Username)
                    .ToList();
                listTBPs.Add(temp.CreateBy);
                Notification(listTBPs, id);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateListPer(long id, string listP)
        {
            var temp = db.DocumentCores.Find(id);
            if (temp == null) return false;
            if (string.IsNullOrWhiteSpace(listP))
            {
                temp.ListPer = null;
                var noti = db.DocumentCoreComments.Where(x => x.IDDC == id && x.IDDept == 0);
                db.DocumentCoreComments.RemoveRange(noti);
                db.SaveChanges();
                return true;
            }
            temp.ListPer = listP;
            db.SaveChanges();
            SendMailPer(temp.ID);
            return true;
        }
        public bool CheckGroup(string itemId2, string groupid)
        {
            var model = db.ItemSimilars.FirstOrDefault(x => x.ItemID2.Contains(itemId2));
            var docGroup = (model.DocGroupID ?? "")
              .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
              .Select(x => x.Trim())
              .ToList();
            if (docGroup.Contains(groupid))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public User GetSep2(long id)
        {
            string createby = new DocumentCoreDao().ViewDetail(id).CreateBy;
            string createbycode = new UserDao().ViewDetail(createby).CodeID;
            var createbygroup = new PersonalDao().ViewDetail(createbycode).GroupID;
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup).Sep2;
            var sep2 = new UserDao().ViewDetail2(createrTBP);
            return sep2;
        }
        //chức năng Comment
        public bool Note1Approve1(long id, string username, string note1)
        {
            try
            {
                var temp = db.DocumentCores.Find(id);
                temp.Note1 = note1 + " ( " + DateTime.Now + " ) ";
                temp.Note1Date = DateTime.Now;
                temp.Note1By = username;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateApprove1(long id, bool yesno, string username)
        {

            var temp = db.DocumentCores.Find(id);
            if (temp.Note1 == null && !yesno) { return false; }
            temp.Approve1 = yesno;
            temp.Approve1Date = DateTime.Now;
            temp.Approve1Name = username;
            db.SaveChanges();

            if (temp.Approve1 == false)
            {
                SendMailRejectTBP(id);
                List<string> list = new List<string>();
                list.Add(temp.CreateBy);
                NotificationReject(list, id);
            }
            return true;

        }
        //chức năng Comment
        public bool Note2Approve2(long id, string username, string note2)
        {
            try
            {
                var temp = db.DocumentCores.Find(id);
                temp.Note2 = note2 + " ( " + DateTime.Now + " ) ";
                temp.Note2Date = DateTime.Now;
                temp.Note2By = username;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool Note3Approve3(long id, string username, string note3)
        {
            try
            {
                var temp = db.DocumentCores.Find(id);
                temp.Note3 = note3 + " ( " + DateTime.Now + " ) ";
                temp.Note3Date = DateTime.Now;
                temp.Note3By = username;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateApprove2(long id, bool yesno, string username)
        {

            var temp = db.DocumentCores.Find(id);

            if (temp.Note2 == null && !yesno) { return false; }
            temp.Approve2 = yesno;
            temp.Approve2Date = DateTime.Now;
            temp.Approve2Name = username;
            db.SaveChanges();
            if (temp.Approve2 == false)
            {
                SendMailRejectQMS(id);
                List<string> list = new List<string>();
                var TBP = GetSep2(id);
                list.Add(temp.CreateBy);
                list.Add(TBP.Username);
                NotificationReject(list, id);
            }
            return true;



        }
        public bool UpdateApprove3(long id, bool yesno, string username)
        {
            var temp = db.DocumentCores.Find(id);
            if (temp.Note3 == null && !yesno) { return false; }
            temp.Approve3 = yesno;
            temp.Approve3Date = DateTime.Now;
            temp.Approve3Name = username;
            db.SaveChanges();
            if (temp.Approve3 == false)
            {
                SendMailRejectBOD(id);
                var app2 = new PermissionDao().GetApprove("ApprovalDocumentCore2");
                var TBP = GetSep2(id);
                var perGroup = (temp.ListDept ?? "")
                   .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(x => x.Trim())
                   .ToList();
                var listTBPs = new PersonalGroupDao().GetAllSep2(perGroup).Select(x => x.Username).ToList();
                app2.Add(TBP.Username);
                app2.AddRange(listTBPs);
                NotificationReject(app2, id);
            }
            return true;



        }
        public bool Delete(long id)
        {
            try
            {
                var cate = db.DocumentCores.Find(id);
                db.DocumentCores.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Cancel(long id)
        {
            try
            {
                var cate = db.DocumentCores.Find(id);
                if (cate.Approve1 != true)
                {
                    db.DocumentCores.Remove(cate);
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool Notification(List<string> user, long id)
        {

            foreach (var item in user)
            {
                new NotificationDao().Insert(item, $"Ban hành tài liệu ( Số phiếu: {id} )", $"Có yêu cầu ban hành tài liệu cần xem xét với số Phiếu: {id} ", "../../DocumentCore/Edit/" + id, 6);
            }
            return true;
        }
        public bool NotificationReject(List<string> user, long id)
        {
            foreach (var item in user)
            {
                new NotificationDao().Insert(item, $"Ban hành tài liệu bị từ chối ( Số phiếu: {id} )", $"Yêu cầu ban hành đã bị từ chối với số Phiếu: {id} ", "../../DocumentCore/Edit/" + id, 6);
            }
            return true;
        }
        public DocumentCore ViewDetail(long id)
        {
            return db.DocumentCores.Find(id);
        }
        public string ListDept(string linkFile)
        {
            var docOfficial = db.DocumentCoreOfficials.FirstOrDefault(x => x.LinkFile2 == linkFile);
            if (docOfficial == null)
            {
                return null;
            }
            var doc = db.DocumentCores.Find(docOfficial.CoreID);
            return doc.ListDept;
        }
        public List<CountPending> CountPendingTBP(List<DocumentCoreIndex> docs,
                                                  List<PersonalSep2> tbps,
                                                  List<DocumentCoreCommentIndex> comments)
        {
            //pending Tbp
            var pendingByTbp = docs
                 .Where(x => x.Approve1 == null && x.Approve3 == null)
                 .GroupBy(x => x.TBP)
                 .Select(g => new
                 {
                     TbpCode = g.Key,
                     Total = g.Count(),
                 })
                 .ToList();

            //pending Tbps
            var pendingByComment = comments
                .Where(x => x.Approve == null && x.Approve3 == null && x.Approve1 == true && x.Approve2 == true)
                .GroupBy(x => x.Owner)
                .Select(g => new
                {
                    Owner = g.Key,
                    Total = g.Count()
                }).ToList();

            var result = tbps.Select(t => new CountPending
            {
                TbpID = t.ID,
                CountTBP = pendingByTbp
           .FirstOrDefault(x => x.TbpCode == t.ID)?.Total ?? 0,
                CountComment = pendingByComment
           .FirstOrDefault(x => x.Owner == t.ID)?.Total ?? 0
            }).ToList();

            return result;
        }
        public List<DocumentCoreOfficialReport> TotalCount(int? year)
        {
            var model = db.DocumentCores.Where(x => x.CreateDate.Year == year);

            var result = new List<DocumentCoreOfficialReport>();
            for (int month = 1; month <= 12; month++)
            {
                var monthData = model.Where(x => x.CreateDate.Month == month);
                result.Add(new DocumentCoreOfficialReport
                {
                    Month = month,
                    QtyNew = monthData.Count(x => x.ReasonType == "N"),
                    QtyUpdate = monthData.Count(x => x.ReasonType == "U"),
                    QtyReissued = monthData.Count(x => x.ReasonType == "BHL"),
                });
            }
            return result;
        }
        public List<DocumentCoreOfficialReport> TotalCountDep(int? year)
        {
            var model = (from d in db.DocumentCores
                         where d.CreateDate.Year == year
                         select new DocumentCoreReportDep
                         {
                             CreateDate = d.CreateDate,
                             ReasonType = d.ReasonType,
                             UserName = d.CreateBy,
                             Dep = ""
                         }).ToList();
            foreach (var d in model)
            {
                d.Dep = new PersonalGroupDao().GroupUser(d.UserName).Name;
            }
            var result = new List<DocumentCoreOfficialReport>();
            var departments = model.Select(x => x.Dep).Distinct().ToList();
            foreach (var department in departments)
            {
                for (int month = 1; month <= 12; month++)
                {
                    var monthData = model.Where(x => x.CreateDate.Month == month && x.Dep == department);
                    result.Add(new DocumentCoreOfficialReport
                    {
                        Dep = department,
                        Month = month,
                        QtyNew = monthData.Count(x => x.ReasonType == "N"),
                        QtyUpdate = monthData.Count(x => x.ReasonType == "U"),
                        QtyReissued = monthData.Count(x => x.ReasonType == "BHL"),
                    });
                }
            }

            return result;
        }
        public List<DocumentCoreOfficialReport> TotalCountDepOff(int? year)
        {
            var model = (from d in db.DocumentCores
                         join c in db.DocumentCoreOfficials on d.ID equals c.CoreID
                         where d.CreateDate.Year == year
                         select new DocumentCoreReportDep
                         {
                             CreateDate = d.CreateDate,
                             ReasonType = d.ReasonType,
                             UserName = d.CreateBy,
                             Dep = "",
                             PublishDate = c.CreateDate
                         }).ToList();
            foreach (var d in model)
            {
                d.Dep = new PersonalGroupDao().GroupUser(d.UserName).Name;
            }
            var result = new List<DocumentCoreOfficialReport>();
            var departments = model.Select(x => x.Dep).Distinct().ToList();
            foreach (var department in departments)
            {
                for (int month = 1; month <= 12; month++)
                {
                    var monthData = model.Where(x => x.PublishDate.Month == month && x.Dep == department);
                    result.Add(new DocumentCoreOfficialReport
                    {
                        Dep = department,
                        Month = month,
                        QtyNew = monthData.Count(x => x.ReasonType == "N"),
                        QtyUpdate = monthData.Count(x => x.ReasonType == "U"),
                        QtyReissued = monthData.Count(x => x.ReasonType == "BHL"),
                    });
                }
            }

            return result;
        }
        public List<PersonalSep2> GetListTBP()
        {
            var model = from a in db.PersonalGroups
                        join b in db.Personals on a.Sep2 equals b.ID
                        join u in db.Users on b.ID equals u.CodeID
                        group new { a, b, u } by a.Sep2 into g
                        orderby g.Key
                        select new PersonalSep2
                        {
                            ID = g.Key,
                            Name = g.FirstOrDefault().b.Name,
                            ImgPer = g.FirstOrDefault().b.Image,
                            usercode = g.FirstOrDefault().b.ID,
                            username = g.FirstOrDefault().u.Username
                        };
            return model.ToList();
        }
        public List<ViewTbpPending> TbpPending(List<PersonalSep2> tbps, List<CountPending> pendingCounts)
        {
            var model = tbps.Select(t => new ViewTbpPending
            {
                TbpCode = t.ID,
                Name = t.Name,
                ImgPer = t.ImgPer,
                TotalPending = pendingCounts
                    .FirstOrDefault(x => x.TbpID == t.ID)?.CountTBP ?? 0,
                TotalPendingComment = pendingCounts
                    .FirstOrDefault(x => x.TbpID == t.ID)?.CountComment ?? 0
            })
            .Where(x => x.TotalPending > 0 || x.TotalPendingComment > 0)
            .ToList();
            return model;
        }
        public IEnumerable<DocumentCore> ListDoc(List<string> ids)
        {
            return db.DocumentCores.Where(x => ids.Contains(x.ID.ToString())).ToList();
        }
        public IEnumerable<DocumentCoreListItem> FindItem(string name)
        {

            var model = (from a in db.Items
                         join g in db.ItemGroups
                         on a.Type2 equals g.ID
                         join b in db.DocumentCoreOfficialItems
                         on a.ID equals b.ItemID
                         where a.Status == true && (a.ID.Contains(name) || a.Name.Contains(name) || a.ID2.Contains(name) || a.Name2.Contains(name))
                         select new DocumentCoreListItem
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                             GroupItem = a.Type2,
                             ID2 = a.ID2,
                             NameItem = a.Name,

                         });
            return model.ToList();

        }
        public IEnumerable<DocumentCoreIndex> ViewListPageMyTask(string userCode, string username, int page, int pageSize)
        {
            var quyen2 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", username);
            var quyen3 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", username);
            var TBPs = db.DocumentCoreComments.Where(x => x.Owner == userCode && x.Approve == null).Select(x => x.IDDC);
            
            var query = GetListDocQuery().Where(x => x.ReasonType != "H");
            
            query = query.Where(x => (x.TBP == userCode && x.Approve1 == null && x.Approve3 == null) 
                                    || (TBPs.Contains(x.ID) && x.Approve3 == null)
                                    || ((x.Approve3 == true || x.Approve1 == true) && x.Approve2 == null && quyen2)
                                    || (x.Approve1 == true && x.Approve2 == true && x.Approve3 == null && quyen3
                                        && !db.DocumentCoreComments.Any(a => a.Approve == true && a.IDDC == x.ID && a.Owner == userCode)));
            
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPage(string searchString, string type, int page, int pageSize)
        {
            var query = GetListDocQuery().Where(x => x.ReasonType != "H");

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x =>
                    x.ID.ToString() == searchString
                    || (x.CreateBy != null && x.CreateBy.Contains(searchString))
                    || (x.ItemID != null && x.ItemID.Contains(searchString))
                    || (x.Desc != null && x.Desc.Contains(searchString))
                    || (x.GroupName != null && x.GroupName.Contains(searchString))
                );
            }
            return query.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageWithID(IEnumerable<long> idcore, int page, int pageSize)
        {
            var query = GetListDocQuery().Where(a => !string.IsNullOrEmpty(a.ListDept) && idcore.Contains(a.ID) && a.Approve3 == null && a.Approve1 == true && a.Approve2 == true && a.ReasonType != "H");
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageCreateBy(string user, int page, int pageSize)
        {
            var query = GetListDocQuery().Where(x => x.CreateBy == user && x.ReasonType != "H");
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageReject(int page, int pageSize)
        {
            var rejectIds = GetAllRejectIds();
            var query = GetListDocQuery().Where(x => (x.Approve1 == false || x.Approve2 == false || x.Approve3 == false || rejectIds.Contains(x.ID)) && x.ReasonType != "H");
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageNOTApprove1(int page, int pageSize)
        {
            var query = GetListDocQuery().Where(a => a.Approve1 == null && a.Approve3 == null && a.ReasonType != "H");
            return query.OrderBy(a => a.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageNOTApprove2(int page, int pageSize)
        {
            var query = GetListDocQuery().Where(a => a.Approve2 == null && a.Approve3 == null && a.Approve1 == true && a.ReasonType != "H");
            return query.OrderBy(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListPageNOTApprove3(int page, int pageSize)
        {
            var query = GetListDocQuery().Where(a => a.Approve3 == null && a.Approve2 == true && a.ReasonType != "H");
            return query.OrderBy(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListNotOfficial(int page, int pageSize)
        {
            var query = GetListDocQuery().Where(a => a.Approve3 == true && a.ReasonType != "H");
            return query.OrderBy(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListTBP(string user, int page, int pageSize)
        {
            var query = GetListDocQuery().Where(x => x.TBP == user && x.Approve1 == null && x.Approve3 == null && x.ReasonType != "H");
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewListComment(string user, int page, int pageSize)
        {
            var query = GetListDocQuery().Where(x => x.ReasonType != "H" && x.Approve3 == null 
                && db.DocumentCoreComments.Any(c => c.IDDC == x.ID && c.Owner == user && c.Approve == null));
            return query.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreIndex> ViewCancelDoc(
                 string searching,
                 int? type,
                 int page,
                 int pageSize,
                 string username,
                 string usercode,
                 int? month,
                 int? year)
        {
            var query = GetListDocQuery().Where(x => x.ReasonType == "H");

            if (month.HasValue)
            {
                query = query.Where(x => x.CreateDate.Month == month.Value);
            }

            if (year.HasValue)
            {
                query = query.Where(x => x.CreateDate.Year == year.Value);
            }

            // 🔍 Search
            if (!string.IsNullOrEmpty(searching))
            {
                query = query.Where(x =>
                    x.ID.ToString() == searching
                    || x.CreateGroupName.Contains(searching)
                    || x.ItemID.Contains(searching));
            }

            switch (type)
            {
                case 1:
                    query = query.Where(x => x.CreateBy == username && x.Approve3 != true);
                    break;

                case 2:
                    var quyen2 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore2", username);
                    var quyen3 = new PermissionDao().CheckPermissionPRO("ApprovalDocumentCore3", username);
                    var TBPs = db.DocumentCoreComments.Where(x => x.Owner == usercode && x.Approve == null).Select(x => x.IDDC);
                    
                    query = query.Where(x =>
                        (x.TBP == usercode && x.Approve1 == null && x.Approve3 == null)
                        || (TBPs.Contains(x.ID) && x.Approve3 == null)
                        || ((x.Approve3 == true || x.Approve1 == true) && x.Approve2 == null && quyen2)
                        || (x.Approve1 == true && x.Approve2 == true && x.Approve3 == null && quyen3
                            && !db.DocumentCoreComments.Any(a => a.Approve == true && a.IDDC == x.ID && a.Owner == usercode))
                    );
                    break;

                case 3:
                    query = query.Where(x => x.Approve1 == null && x.Approve3 == null);
                    break;

                case 4:
                    query = query.Where(x => x.Approve2 == null && x.Approve3 == null && x.Approve1 == true);
                    break;

                case 5:
                    query = query.Where(x => db.DocumentCoreComments.Any(c => c.IDDC == x.ID && c.Owner == usercode && c.Approve == null) && x.Approve3 == null);
                    break;

                case 6:
                    query = query.Where(x => x.Approve3 == null);
                    break;

                case 7:
                    // Tài liệu chưa HỦY
                    query = query.Where(x => db.DocumentCoreOfficials.Any(d => d.LinkFile == x.LinkFile));
                    break;
            }

            return query
                .OrderByDescending(x => x.ID)
                .ToPagedList(page, pageSize);
        }
        public IEnumerable<DocumentCoreList> ViewListPageReport(int? status, string searchString, string type, long? month, long? year, int page, int pageSize)
        {
            var comments = db.DocumentCoreComments.ToList();
            var model = (from d in db.DocumentCores
                         join g in db.DocumentCoreGroups on d.GroupID equals g.ID
                         join u in db.Users on d.CreateBy equals u.Username
                         join o in db.DocumentCoreOfficials on d.ID equals o.CoreID into f
                         from c in f.DefaultIfEmpty()

                         select new DocumentCoreList
                         {
                             OID = c != null ? c.ID : (long?)null,
                             ID = d.ID,
                             GroupID = d.GroupID,
                             Desciption = g.Group1.StartsWith("PR") ? (d.DocCode + " " + d.Description) : d.Description,
                             DocCode = d.DocCode,
                             CreateBy = u.Username,
                             Reason = d.ReasonDesc,
                             CreateDate = d.CreateDate,
                             Approve3 = d.Approve3,
                             Version = c.Version,
                             PromulgateDate = c.PromulgateDate,
                             ExpriedDate = c.ExpriedDate,
                             QMS = c.CreateBy,
                             Status = c.Status,
                             CreateName = u.FullName,
                             Approve1 = d.Approve1,
                             Approve2 = d.Approve2,
                             ListDept = d.ListDept,
                         }).ToList();
            foreach (var item in model)
            {
                var personalGroup = new PersonalGroupDao().GroupUser(item.CreateBy);
                item.CreateDep = personalGroup.Name;
                if (item.ListDept != null)
                {
                    item.HasPending = comments.Any(x => x.IDDC == item.ID && x.Approve == null);
                    item.HasApproved = comments.Any(x => x.IDDC == item.ID && x.Approve == true);
                    item.HasRejected = comments.Any(x => x.IDDC == item.ID && x.Approve == false);
                }

            }
            if (month != null && year != null)
            {
                model = model.Where(x => x.CreateDate.Month == month && x.CreateDate.Year == year).ToList();
            }
            if (!string.IsNullOrEmpty(type))
            {
                model = model.Where(x => x.GroupID == long.Parse(type)).ToList();
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ID.ToString() == searchString || (x.Desciption != null && x.Desciption.ToLower().Contains(searchString.ToLower())) || (x.DocCode != null && x.DocCode.ToLower().Contains(searchString.ToLower())) || x.CreateName.ToLower().Contains(searchString.ToLower())).ToList();
            }
            if (status == 0)
            {
                model = model.Where(x => x.Approve3 == null && x.PromulgateDate == null).ToList();
            }
            else if (status == 1)
            {
                model = model.Where(x => x.Approve3 == true && x.PromulgateDate == null).ToList();
            }
            else if (status == 2)
            {
                model = model.Where(x => x.PromulgateDate != null).ToList();
            }
            else if (status == 3)
            {
                model = model.Where(x => (x.Approve3 == false || x.Approve1 == false || x.Approve2 == false || x.HasRejected == true) && x.PromulgateDate == null).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Dropdownlist2> GetItems(string searching, string listItem, string listitem1, int page, int pageSize)
        {
            var model = (from a in db.Items
                         join g in db.ItemGroups
                         on a.Type2 equals g.ID
                         where a.Status == true && (listItem.Contains(a.ID) || listitem1.Contains(a.ID))
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID2,
                         }).ToList();
            if (!string.IsNullOrEmpty(searching) && searching != "all")
            {

                model = model.Where(x => x.ID.Contains(searching) || (x.Name != null && x.Name.Contains(searching))).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Dropdownlist2> FindFullName(string name, string listItem, string listitem1)
        {
            var model = (from a in db.Items
                         join g in db.ItemGroups
                         on a.Type2 equals g.ID

                         where a.Status == true && (a.ID.Contains(name) || a.Name.Contains(name) || a.ID2.Contains(name) || a.Name2.Contains(name) || listItem.Contains(a.ID) || listitem1.Contains(a.ID))
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();

        }
        public IEnumerable<Dropdownlist2> ListNameProduct1()
        {
            var groupIds = new List<string>
                {
                    "T13","V08","TGA","T01","T02","T03","T04","T05","T09","T10",
                    "T14","T15","N09","N10","N99","T07","T11"
                };
            var model = (from a in db.Items
                         join g in db.ItemGroups on a.Type2 equals g.ID
                         join d in db.DocumentCoreOfficialItems on a.ID equals d.ItemID
                         where a.Status == true
                               && a.Type != "D"
                               && groupIds.Contains(g.ID)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> ListNameProduct()
        {
            var groupIds = new List<string>
                {
                    "T13","V08","TGA","T01","T02","T03","T04","T05","T09","T10",
                    "T14","T15","N09","N10","N99","T07","T11"
                };
            var model = (from a in db.Items
                         join g in db.ItemGroups on a.Type2 equals g.ID
                         where a.Status == true
                               && a.Type != "D"
                               && groupIds.Contains(g.ID)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")",
                         });
            return model.ToList();
        }
        public IEnumerable<ListUserApprove> ListUserApprove()
        {
            var permission = new PermissionDao().GetApprove("GROUPMM");
            var listUsers = (from u in db.Users
                             where permission.Contains(u.Username)
                             select new ListUserApprove
                             {
                                 Name = u.FullName,
                                 UserName = u.Username,
                                 CodeId = u.CodeID
                             }).ToList();
            return listUsers;
        }
        //chức năng thông báo
        public bool SendMail(long id)
        {
            try
            {
                var model = ViewDetail(id);
                var createbycode = new UserDao().ViewDetail(model.CreateBy);
                var createbygroup = new PersonalDao().ViewDetail(createbycode.CodeID);
                var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);
                var emailTBP = new PersonalDao().ViewDetail(createrTBP.Sep2).Email;
                var requestTitle = model.ReasonType == "H"
                          ? "yêu cầu hủy tài liệu"
                          : "yêu cầu ban hành tài liệu";

                var actionTitle = model.ReasonType == "H"
                    ? "HỦY TÀI LIỆU"
                    : "BAN HÀNH TÀI LIỆU";

                var mail = new SendEmail();
                var body = $@"
                    <p><strong>Kính gửi: Trưởng bộ phận</strong>
                    <p>Hệ thống xin thông báo đang có một {requestTitle} cần được kiểm tra và phê duyệt <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) với nội dung như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Ngày tạo yêu cầu</th>
                                 <th>Người yêu cầu</th>
                                 <th>Mã tài liệu/ Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{createbycode.FullName} (MSNV: {createbycode.CodeID}) - BP:{createrTBP.Name}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             
                             </tr>
                         </tbody>
                     </table>
                ";
                mail.SendEmailHTML(emailTBP, createbygroup.Email, $"THÔNG BÁO YÊU CẦU PHÊ DUYỆT {actionTitle}", body);
                return true;
            }
            catch
            {
                return false;
            }
        }
        //thông báo TBP Reject 
        public bool SendMailRejectTBP(long id)
        {
            try
            {
                var model = ViewDetail(id);
                var createbycode = new UserDao().ViewDetail(model.CreateBy);
                var createbygroup = new PersonalDao().ViewDetail(createbycode.CodeID);
                var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);
                var emailTBP = new PersonalDao().ViewDetail(createrTBP.Sep2);
                var requestTitle = model.ReasonType == "H"
                          ? "yêu cầu hủy tài liệu"
                          : "yêu cầu ban hành tài liệu";

                var actionTitle = model.ReasonType == "H"
                    ? "HỦY TÀI LIỆU"
                    : "BAN HÀNH TÀI LIỆU";

                var mail = new SendEmail();

                var body = $@"
                        <p><strong>Kính gửi anh/chị</strong></p>

                        <p>
                            Hệ thống xin thông báo về <strong>{requestTitle}</strong> với Mã số phiếu 
                            <strong style='color:blue'>{model.ID}</strong>
                            (<a href='https://system.pte.vn/DocumentCore/Edit/{model.ID}'>Xem chi tiết</a>) như sau:
                        </p>

                        <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                            <thead>
                                <tr style='background-color: #f2f2f2;'>
                                    <th>Mã số phiếu</th>
                                    <th>Người tạo yêu cầu</th>
                                    <th>Ngày yêu cầu</th>
                                    <th>Mã tài liệu/Diễn giải</th>
                                    <th>Lý do yêu cầu</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <td>{model.ID}</td>
                                    <td>{createbygroup.Name} - {createrTBP.Name}</td>
                                    <td>{model.CreateDate:dd/MM/yyyy}</td>
                                    <td>{model.DocCode} {model.Description}</td>
                                    <td>{model.ReasonDesc}</td>
                                </tr>
                            </tbody>
                        </table>

                        <p>
                            Tình trạng: <strong>{actionTitle}</strong> không được phê duyệt bởi TBP 
                            với lý do: 
                            <strong style='color:blue; font-style:italic'>{model.Note1}</strong>. 
                            <br/>
                            Người duyệt: 
                            <strong style='color:blue; font-style:italic'>
                                {emailTBP.Name} - {createrTBP.Name}
                            </strong>
                        </p>
                    ";

                mail.SendEmailHTML(
                    createbycode.Email,
                    emailTBP.Email,
                    $"THÔNG BÁO PHẢN HỒI {actionTitle}",
                    body
                );
                return true;
            }
            catch { return false; }

        }
        //thông báo QMS Reject 
        public bool SendMailRejectQMS(long id)
        {
            var model = ViewDetail(id);
            var createbycode = new UserDao().ViewDetail(model.CreateBy);
            var createbygroup = new PersonalDao().ViewDetail(createbycode.CodeID);
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);
            var emailTBP = new PersonalDao().ViewDetail(createrTBP.Sep2);
            var app2 = new UserDao().ViewDetail(model.Approve2Name);
            var emailRecive = createbycode.Email + "," + emailTBP.Email;
            var actionTitle = model.ReasonType == "H"
                  ? "HỦY TÀI LIỆU"
                  : "BAN HÀNH TÀI LIỆU";

            var mail = new SendEmail();
            var body = $@"
                   
                    <p><strong>Kính gửi anh/chị</strong>
                    <p>Hệ thống xin thông báo về yêu cầu ban hành tài liệu với Mã số phiếu <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{createbygroup.Name} - {createrTBP.Name}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                    <p> Tình trạng: Yêu cầu không được phê duyệt bởi QMS với lí do: <strong style = 'color:blue; font-style:italic'>{model.Note2}</strong>. Người duyệt: <strong style = 'color:blue; font-style:italic'>{app2.FullName}</strong> </p>
                ";
            mail.SendEmailHTML(emailRecive, app2.Email, $"THÔNG BÁO PHẢN HỒI {actionTitle}", body);
            return true;
        }
        public bool SendMailRejectBOD(long id)
        {
            var model = ViewDetail(id);

            //Người tạo
            var createbycode = new UserDao().ViewDetail(model.CreateBy);
            var createbygroup = new PersonalDao().ViewDetail(createbycode.CodeID);
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);

            //TP.QAQC
            var QAQC = new PersonalGroupDao().ViewDetail(46).Sep2;
            var emailQAQC = new UserDao().ViewDetail2(QAQC).Email;

            //TBP
            var emailTBP = new PersonalDao().ViewDetail(createrTBP.Sep2);

            //QMS 
            var app2 = new UserDao().ViewDetail(model.Approve2Name);

            //BOD
            var app3 = new UserDao().ViewDetail(model.Approve3Name);

            // Các bộ phận liên quan
            var perGroup = (model.ListDept ?? "")
               .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
               .Select(x => x.Trim())
               .ToList();
            var sep2Group = new PersonalGroupDao().GetAllSep2(perGroup).Select(x => x.Email);
            var emailSep2Group = string.Join(",", sep2Group);
            var emailRecive = createbycode.Email + "," + emailTBP.Email + "," + emailSep2Group + "," + emailQAQC + "," + app2.Email;
            var actionTitle = model.ReasonType == "H"
                  ? "HỦY TÀI LIỆU"
                  : "BAN HÀNH TÀI LIỆU";

            var mail = new SendEmail();
            var body = $@"
               
                    <p><strong>Kính gửi anh/chị</strong>
                    <p>Hệ thống xin thông báo về yêu cầu ban hành tài liệu với Mã số phiếu <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{createbygroup.Name} - {createrTBP.Name}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                    <p> Tình trạng: Yêu cầu không được phê duyệt bởi BOD với lí do: <strong style = 'color:blue; font-style:italic'>{model.Note3}</strong>. Người duyệt: <strong style = 'color:blue; font-style:italic'>{app3.FullName}</strong> </p>
                ";
            mail.SendEmailHTML(emailRecive, createbycode.Email, $"THÔNG BÁO PHẢN HỒI {actionTitle}", body);
            return true;
        }
        public bool SendMailTBPs(long id)
        {
            var model = ViewDetail(id);
            var emailCreate = db.Users.FirstOrDefault(x => x.Username == model.CreateBy);

            var perGroup = (model.ListDept ?? "")
               .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
               .Select(x => x.Trim())
               .ToList();
            var Listper = (model.ListPer ?? "")
               .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
               .Select(x => x.Trim())
               .ToList();

            var listEmail = db.Personals.Where(x => Listper.Contains(x.ID)).Select(x => x.Email).ToList();
            var emailPer = string.Join(",", listEmail);
            var actionTitle = model.ReasonType == "H"
               ? "HỦY TÀI LIỆU"
               : "BAN HÀNH TÀI LIỆU";

            var Sep2 = new PersonalGroupDao().GetAllSep2(perGroup).Select(x => x.Email);
            var emailSep2 = string.Join(",", Sep2);
            var mail = new SendEmail();
            var body = $@"
                    
                    <p><strong>Kính gửi: Trưởng bộ phận</strong>
                    <p>Hệ thống xin thông báo có một yêu cầu tài liệu cần được kiểm tra và phê duyệt với số <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{emailCreate.FullName}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                ";
            mail.SendEmailHTML(emailSep2, emailCreate.Email, $"THÔNG BÁO YÊU CẦU PHÊ DUYỆT {actionTitle}", body);
            mail.SendEmailHTML(emailPer, emailCreate.Email, $"THÔNG BÁO YÊU CẦU PHÊ DUYỆT {actionTitle}", body);

            return true;
        }
        public bool SendMailPer(long id)
        {
            var model = ViewDetail(id);
            var emailCreate = db.Users.FirstOrDefault(x => x.Username == model.CreateBy);

            var Listper = (model.ListPer ?? "")
               .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
               .Select(x => x.Trim())
               .ToList();

            var listEmail = db.Personals.Where(x => Listper.Contains(x.ID)).Select(x => x.Email).ToList();
            var emailPer = string.Join(",", listEmail);
            var actionTitle = model.ReasonType == "H"
             ? "HỦY TÀI LIỆU"
             : "BAN HÀNH TÀI LIỆU";

            var mail = new SendEmail();
            var body = $@"
                    
                    <p><strong>Kính gửi anh/chị: </strong>
                    <p>Hệ thống xin thông báo có một yêu cầu tài liệu cần được kiểm tra và phê duyệt với số <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{emailCreate.FullName}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                ";

            mail.SendEmailHTML(emailPer, emailCreate.Email, $"THÔNG BÁO YÊU CẦU PHÊ DUYỆT {actionTitle}", body);

            return true;
        }
        public bool SendMailRejectTBPs(long idDoc, long idCom)
        {
            var model = ViewDetail(idDoc);
            var createbycode = new UserDao().ViewDetail(model.CreateBy);
            var createbygroup = new PersonalDao().ViewDetail(createbycode.CodeID);
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);
            var emailTBP = new PersonalDao().ViewDetail(createrTBP.Sep2);

            var QAQC = new PersonalGroupDao().ViewDetail(46).Sep2;
            var emailQAQC = new UserDao().ViewDetail2(QAQC).Email;

            var emailRecive = createbycode.Email + "," + emailTBP.Email + "," + emailQAQC;

            var com = new DocumentCoreCommentDao().ViewDetail(idCom);
            var groupTBP = new PersonalGroupDao().ViewDetail(com.IDDept);
            var userCom = new UserDao().ViewDetail2(com.Owner);
            var actionTitle = model.ReasonType == "H"
            ? "HỦY TÀI LIỆU"
            : "BAN HÀNH TÀI LIỆU";
            var mail = new SendEmail();
            var body = $@"
                    

                    <p><strong>Kính gửi: Trưởng bộ phận</strong>
                    <p>Hệ thống xin thông báo về yêu cầu ban hành tài liệu với Mã số phiếu <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{createbycode.FullName}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                <p>- Tình trạng: yêu cầu không được phê duyệt bởi TBP {groupTBP.Name} với lý do: {com.Comment}. Người duyệt:{userCom.FullName}. </p>
                <p>Đề nghị anh.chị xem xét chỉnh sửa nội dung cho phù hợp với nhận xét trên.</p>

";
            mail.SendEmailHTML(emailRecive, createbycode.Email, $"THÔNG BÁO PHẢN HỒI YÊU CẦU {actionTitle}", body);
            return true;
        }
        public bool SendMailBOD(long id)
        {
            var model = ViewDetail(id);
            var emailCreate = db.Users.FirstOrDefault(x => x.Username == model.CreateBy);
            var createbygroup = new PersonalDao().ViewDetail(emailCreate.CodeID);
            var createrTBP = new PersonalGroupDao().ViewDetail(createbygroup.GroupID);
            var app3 = new PermissionDao().GetEmailApprove("ApprovalDocumentCore3");
            var actionTitle = model.ReasonType == "H"
           ? "HỦY TÀI LIỆU"
           : "BAN HÀNH TÀI LIỆU";
            var mail = new SendEmail();
            var body = $@"
                    <p><strong>Kính gửi: Ban Giám Đốc</strong>
                    <p>Hệ thống xin thông báo đang có một yêu cầu ban hành tài liêu cần được kiểm tra và phê duyệt với số <strong style = 'color:blue'>{model.ID}</strong>(https://system.pte.vn/DocumentCore/Edit/{model.ID}) như sau:</p>
                     <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                         <thead>
                             <tr style='background-color: #f2f2f2;'>
                                <th>Mã số phiếu</th>
                                 <th>Người tạo yêu cầu</th>
                                 <th>Ngày yêu cầu</th>
                                 <th>Mã tài liệu/Diễn giải</th>
                                 <th>Lý do yêu cầu</th>
                             </tr>
                         </thead>
                         <tbody>
                             <tr>
                                 <td>{model.ID}</td>
                                 <td>{emailCreate.FullName}(MSNV: {emailCreate.CodeID}) - BP:{createrTBP.Name}</td>
                                 <td>{model.CreateDate.ToString("dd/MM/yyyy")}</td>
                                 <td>{model.DocCode + " " + model.Description}</td>
                                 <td>{model.ReasonDesc}</td>
                             </tr>
                         </tbody>
                     </table>
                ";
            mail.SendEmailHTML(app3, emailCreate.Email, $"THÔNG BÁO YÊU CẦU PHÊ DUYỆT {actionTitle}", body);
            return true;
        }
        public bool SendMailNotification(string ids, string users, string user)
        {

            var userList = users.Split(',').Select(x => x.Trim()).ToList();
            var Ids = ids.Split(',').Select(x => x.Trim()).ToList();
            var emails = new PersonalDao().ListUsers(userList).Select(x => x.Email);
            var emailString = string.Join(",", emails);
            var emailcc = new PersonalDao().ViewDetail(user);
            var models = ListDoc(Ids);

            var mail = new SendEmail();
            var rows = new StringBuilder();
            string reason = "";

            foreach (var item in models)
            {

                if (item.ReasonType.Contains("N")) reason = "Tạo Mới";
                if (item.ReasonType.Contains("U")) reason = "Cập Nhật";
                if (item.ReasonType.Contains("BHL")) reason = "Ban Hành Lại";

                rows.AppendLine($@"
                    <tr>
                        <td>{item.ID}</td>
                        <td>{reason}</td>
                        <td>{item.Version}</td>
                        <td>{item.DocCode}</td>
                        <td>{item.Description}</td>
                        <td>https://system.pte.vn/DocumentCoreOfficial/Edit/{item.ID}</td>
                    </tr>");
            }


            var header = @"
                <tr style='background-color: #f2f2f2; font-weight: bold;'>
                    <th>ID</th>
                    <th>Loại</th>
                    <th>Version</th>
                    <th>Mã tài liệu</th>
                    <th>Diễn Giải</th>
                    <th>Xem chi tiết</th>
                </tr>";


            var body = $@"
                <p>Kính gửi các anh/chị,</p>
                <p>Phòng QAQC (QMS) xin thông báo đến các anh/chị về việc <strong style='color:bule'>Ban Hành Tài Liệu</strong> sau:</p>

                <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px; width:100%;'>
                    <thead>
                        {header}
                    </thead>
                    <tbody>
                        {rows}
                    </tbody>
                </table>

                <p>Trân trọng,<br/>
                Phòng QAQC (QMS)</p>
                ";
            mail.SendEmailHTML(emailString, emailcc.Email, "THÔNG BÁO YÊU CẦU PHÊ DUYỆT TÀI LIỆU", body);
            return true;
        }
    }
}
