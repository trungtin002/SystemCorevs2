using Model.Code;
using Model.EF;
using Model.View;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Org.BouncyCastle.Crypto.Engines;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.PeerToPeer;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;


namespace Model.Dao
{
    public class M4MRequestDao
    {
        DataAccess db = null;
        public M4MRequestDao()
        {
            db = new DataAccess();
        }
        public M4MRequest FindAll(long id)
        {
            return db.M4MRequests.Find(id);
        }
        //mới
        public List<string> ListPerGroup(string perGroup)
        {
            return (perGroup ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim())
                    .ToList();
        }
        public List<string> CheckTBPs(string perGroup)
        {
            var listGroup = ListPerGroup(perGroup);
            return db.PersonalGroups.Where(x => listGroup.Contains(x.ID.ToString())).Select(x => x.Sep2).ToList();
        }
        public bool CheckComfirm(long id, string user)
        {
            var check = db.M4MChecks.FirstOrDefault(x => x.CreateBy == user && x.RequestID == id && x.CheckQuestion != null);
            if (check != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public int TBPsChecked(string perGroup, long id)
        {
            var listGroup = CheckTBPs(perGroup);
            var users = db.Users.Where(x => listGroup.Contains(x.CodeID)).Select(x => x.Username).ToList();
            var count = db.M4MChecks.Where(x => users.Contains(x.CreateBy) && x.RequestID == id && x.CheckQuestion != null).Select(x => x.CreateBy).Distinct().Count();
            if (listGroup.Count() == count && listGroup.Count() > 0)
            {
                return 2;
            }
            else if (listGroup.Count() < count)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
        public M4MRequest ViewDetail(long id)
        {
            try
            {
                return db.M4MRequests.Find(id);
            }
            catch { return null; }
        }
        public M4MRequestDetail FindM4MRequest(long id)
        {
            var model = (from m in db.M4MRequests
                         join i in db.Items on m.ItemID equals i.ID into f
                         from i in f.DefaultIfEmpty()
                         join c in db.CRMCustomers on m.CustomerID equals c.ID into ff
                         from c in ff.DefaultIfEmpty()
                         where m.ID == id
                         select new M4MRequestDetail
                         {
                             Id = id,
                             ItemID = i.ID,
                             ItemName = i.Name,
                             CustomerName = c.Name,
                             ExpectedDate = m.ExpectedDate,
                             FromChange = m.FromChange,
                             ChangeAfter = m.ChangeAfter,
                             ChangeBefore = m.ChangeBefore,
                             ChangeReason = m.ChangeReason,
                             ChangeStage = m.ChangeStage,
                             ChangeType = m.ChangeType,
                             WantApply = m.WantApply,
                             FileAfter = m.FileAfter,
                             FileBefore = m.FileBefore,
                             AdditionalInfo = m.AdditionalInfo,
                             CustomerID = m.CustomerID,
                             OtherType = m.OtherType,
                             TemporaryTime = m.TemporaryTime,
                             CreateBy = m.CreateBy,
                             CreateDate = m.CreateDate,
                             PerGroup = m.PerGroup,
                             Approve1 = m.Approve1,
                             Approve1By = m.Approve1By,
                             Approve1Date = m.Approve1Date,
                             Approve2 = m.Approve2,
                             Approve2By = m.Approve2By,
                             Approve2Date = m.Approve2Date,
                             Approve3 = m.Approve3,
                             Note1 = m.Note1,
                             Note2 = m.Note2
                         }).FirstOrDefault();

            return model;
        }
        public bool UpdateM4MRequest(M4MRequestDetail model, long id)
        {
            var result = db.M4MRequests.Find(id);
            if (result.Approve1 == null)
            {
                result.CustomerID = model.CustomerID;
                result.ExpectedDate = model.ExpectedDate;
                result.FromChange = model.FromChange;
                result.ChangeAfter = model.ChangeAfter;
                result.ChangeBefore = model.ChangeBefore;
                result.ChangeReason = model.ChangeReason;
                result.ChangeStage = model.ChangeStage;
                result.ChangeType = model.ChangeType;
                result.WantApply = model.WantApply;
                result.ItemID = model.ItemID;
                result.OtherType = model.OtherType;
                result.TemporaryTime = model.TemporaryTime;
                result.AdditionalInfo = model.AdditionalInfo;

                string folder = "~/Data/M4MRequests";

                string fileBeforeName = SaveUploadedFile(model.FileBefore1, folder);
                if (!string.IsNullOrEmpty(fileBeforeName))
                    result.FileBefore = $"{folder.Replace("~", "")}/{fileBeforeName}";

                string fileAfterName = SaveUploadedFile(model.FileAfter1, folder);
                if (!string.IsNullOrEmpty(fileAfterName))
                    result.FileAfter = $"{folder.Replace("~", "")}/{fileAfterName}";
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }

        }
        public (long, string) Create(M4MRequestCreate model, string user)
        {

            var entity = new M4MRequest
            {
                ItemID = model.ItemID ?? "N/A",
                CustomerID = model.CustomerID,
                ExpectedDate = model.ExpectedDate,
                FromChange = model.FromChange,
                ChangeType = model.ChangeType,
                WantApply = model.WantApply,
                ChangeStage = model.ChangeStage,
                ChangeBefore = model.ChangeBefore,
                ChangeAfter = model.ChangeAfter,
                ChangeReason = model.ChangeReason,
                AdditionalInfo = model.AdditionalInfo,
                CreateBy = user,
                CreateDate = DateTime.Now,
                OtherType = model.OtherType,
                TemporaryTime = model.TemporaryTime,
                Approve1 = null,
                Approve2 = null,
                Approve3 = null,
                Approve4 = null,
                Approve5 = null,
                Approve6 = null,

            };

            string folder = "~/Data/M4MRequests";

            string fileBeforeName = SaveUploadedFile(model.FileBefore, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                entity.FileBefore = $"{folder.Replace("~", "")}/{fileBeforeName}";

            string fileAfterName = SaveUploadedFile(model.FileAfter, folder);
            if (!string.IsNullOrEmpty(fileAfterName))
                entity.FileAfter = $"{folder.Replace("~", "")}/{fileAfterName}";

            db.M4MRequests.Add(entity);
            db.SaveChanges();

            return (entity.ID, entity.CreateBy);
        }
        public long CreatePer(string Pergroup, long id)
        {
            var result = db.M4MRequests.Find(id);
            result.PerGroup = Pergroup;
            result.SaveDepDate = DateTime.Now;
            db.SaveChanges();
            SendMail(id, "THÔNG BÁO THAY ĐỔI 4M");
            return result.ID;
        }
        public bool AdditionalInfo(string AdditionalInfo, long id)
        {
            var request = db.M4MRequests.Find(id);
            request.AdditionalInfo = AdditionalInfo;
            db.SaveChanges();
            return true;

        }
        public bool FileMeeting(long requestId, HttpPostedFileBase FileMeeting)
        {
            var request = db.M4MRequests.Find(requestId);
            string folder = "~/Data/M4MRequests";
            string fileBeforeName = SaveUploadedFile(FileMeeting, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                request.FileMeeting = $"{folder.Replace("~", "")}/{fileBeforeName}";
            db.SaveChanges();
            return true;
        }
        public bool FileProof(HttpPostedFileBase FileRecord, HttpPostedFileBase File3Lot, long id)
        {
            var request = db.M4MRequests.Find(id);
            string folder = "~/Data/M4MRequests";
            if (FileRecord != null)
            {
                string fileBeforeName = SaveUploadedFile(FileRecord, folder);
                if (!string.IsNullOrEmpty(fileBeforeName))
                    request.FileRecord = $"{folder.Replace("~", "")}/{fileBeforeName}";
            }
           

            db.SaveChanges();
            return true;
        }
        public long InsertPerGroup1(string perGroup1, long id)
        {
            var request = db.M4MRequests.Find(id);
            request.PerGroup1 = perGroup1;
            db.SaveChanges();
            return request.ID;
        }
        public bool Delete(long id)
        {
            var request = db.M4MRequests.Find(id);
            if (request.Approve1 == null)
            {
                db.M4MRequests.Remove(request);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Judge(long id, string judge)
        {
            var model = db.M4MRequests.Find(id);
            model.Judge = judge;
            db.SaveChanges();
            return true;
        }
        public bool CheckAudit(long id)
        {
            var model = db.M4MRequests.Find(id);
            if (model.IsAudit)
            {
                model.IsAudit = false;
            }
            else
            {
                model.IsAudit = true;
            }
            db.SaveChanges();
            return true;
        }
        public bool Approve1(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve2 != null)
            {
                return false;
            }
            else
            {
                if (type == 1)
                {
                    if (model.Approve1 == true)
                    {
                        model.Approve1 = null;
                        model.Approve1By = null;
                        model.Approve1Date = null;
                    }
                    else
                    {
                        model.Approve1 = true;
                        model.Approve1By = user;
                        model.Approve1Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve1 == false)
                    {
                        model.Approve1 = null;
                        model.Approve1By = null;
                        model.Approve1Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note1))
                    {
                        model.Approve1 = false;
                        model.Approve1By = user;
                        model.Approve1Date = DateTime.Now;

                    }
                    else
                    {
                        return false;
                    }
                }
                db.SaveChanges();
                return true;
            }

        }
        public bool Approve2(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve1 == true)
            {
                if (model.Approve3 != null)
                {
                    return false;
                }
                if (type == 1)
                {
                    if (model.Approve2 == true)
                    {
                        model.Approve2 = null;
                        model.Approve2By = null;
                        model.Approve2Date = null;
                    }
                    else
                    {
                        model.Approve2 = true;
                        model.Approve2By = user;
                        model.Approve2Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve2 == false)
                    {
                        model.Approve2 = null;
                        model.Approve2By = null;
                        model.Approve2Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note2))
                    {
                        model.Approve2 = false;
                        model.Approve2By = user;
                        model.Approve2Date = DateTime.Now;
                    }
                    else
                    {
                        return false;
                    }
                }

                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }


        }
        public bool Approve3(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve2 == true)
            {
                if (model.Approve4 != null)
                {
                    return false;
                }
                if (type == 1)
                {
                    if (model.Approve3 == true)
                    {
                        model.Approve3 = null;
                        model.Approve3By = null;
                        model.Approve3Date = null;
                    }
                    else
                    {
                        model.Approve3 = true;
                        model.Approve3By = user;
                        model.Approve3Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve3 == false)
                    {
                        model.Approve3 = null;
                        model.Approve3By = null;
                        model.Approve3Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note3))
                    {
                        model.Approve3 = false;
                        model.Approve3By = user;
                        model.Approve3Date = DateTime.Now;
                    }
                    else
                    {
                        return false;
                    }
                }

                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool Approve4(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve3 == true)
            {
                if (model.Approve5 != null)
                {
                    return false;
                }

                if (type == 1)
                {
                    if (model.Approve4 == true)
                    {
                        model.Approve4 = null;
                        model.Approve4By = null;
                        model.Approve4Date = null;
                    }
                    else
                    {
                        model.Approve4 = true;
                        model.Approve4By = user;
                        model.Approve4Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve4 == false)
                    {
                        model.Approve4 = null;
                        model.Approve4By = null;
                        model.Approve4Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note4))
                    {
                        model.Approve4 = false;
                        model.Approve4By = user;
                        model.Approve4Date = DateTime.Now;
                    }
                    else
                    {
                        return false;
                    }
                }
                

                db.SaveChanges();
                return true;
            }
            return false;
        }
        public bool Approve5(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve6 == true)
            {
                return false;
            }
            if (model.Approve4 != null)
            {
                if (type == 1)
                {
                    if (model.Approve5 == true)
                    {
                        model.Approve5 = null;
                        model.Approve5By = null;
                        model.Approve5Date = null;
                    }
                    else
                    {
                        model.Approve5 = true;
                        model.Approve5By = user;
                        model.Approve5Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve5 == false)
                    {
                        model.Approve5 = null;
                        model.Approve5By = null;
                        model.Approve5Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note5))
                    {
                        model.Approve5 = false;
                        model.Approve5By = user;
                        model.Approve5Date = DateTime.Now;
                    }
                    else
                    {
                        return false;
                    }
                }

                db.SaveChanges();
                return true;
            }
            return false;
        }
        public bool Approve6(string user, long id, int type)
        {
            var model = db.M4MRequests.Find(id);
            if (model.Approve5 == true)
            {
                if (type == 1)
                {
                    if (model.Approve6 == true)
                    {
                        model.Approve6 = null;
                        model.Approve6By = null;
                        model.Approve6Date = null;
                    }
                    else
                    {
                        model.Approve6 = true;
                        model.Approve6By = user;
                        model.Approve6Date = DateTime.Now;
                    }
                }
                else if (type == 0)
                {
                    if (model.Approve6 == false)
                    {
                        model.Approve6 = null;
                        model.Approve6By = null;
                        model.Approve6Date = null;
                    }
                    else if (!string.IsNullOrEmpty(model.Note6))
                    {
                        model.Approve6 = false;
                        model.Approve6By = user;
                        model.Approve6Date = DateTime.Now;
                    }
                    else
                    {
                        return false;
                    }
                }

                db.SaveChanges();
                return true;
            }
            return false;
        }
        public bool NoteApprove1(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note1 = note;
            db.SaveChanges();
            return true;
        }
        public bool NoteApprove2(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note2 = note;
            db.SaveChanges();
            return true;
        }
        public bool NoteApprove3(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note3 = note;
            db.SaveChanges();
            return true;
        }
        public bool NoteApprove4(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note4 = note;
            db.SaveChanges();
            return true;
        }
        public bool NoteApprove5(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note5 = note;
            db.SaveChanges();
            return true;
        }
        public bool NoteApprove6(long id, string note)
        {
            var model = FindAll(id);
            if (model == null) return false;
            model.Note6 = note;
            db.SaveChanges();
            return true;
        }
        public List<TempCountPending> CountPendingTBPs(List<PersonalSep2> tbps, List<M4MRequest1> m4MRequest1s)
        {
            //pending Tbp
            var pendingByTbp = m4MRequest1s
                .Where(x => x.Approve1 == null)
                .GroupBy(x => x.BossTBP)
                .Select(g => new
                {
                    TbpCode = g.Key,
                    Total = g.Count()
                }).ToList();

            //pending Tbps
            var pendingByComment = m4MRequest1s
                .Select(g => new
                {
                    TbpCode = g.BossTBP,
                    PerGroup = g.PerGroup,
                    ID = g.ID,
                }).ToList();

            var result = tbps.Select(t => new TempCountPending
            {
                TbpID = t.ID,
                CountComment = pendingByComment.Count(x => (CheckTBPs(x.PerGroup).Contains(t.usercode) && !CheckComfirm(x.ID, t.username))),
                CountTBP = pendingByTbp.FirstOrDefault(x => x.TbpCode == t.ID)?.Total ?? 0
            }).ToList();
            return result;
        }
        public List<M4MCountPending> TbpPending(List<PersonalSep2> tbps, List<TempCountPending> pendingCounts)
        {
            var model = tbps.Select(t => new M4MCountPending
            {
                TbpCode = t.ID,
                Name = t.Name,
                ImgPer = t.ImgPer,
                TotalPending = pendingCounts.FirstOrDefault(x => x.TbpID == t.ID)?.CountTBP ?? 0,
                TotalPendingComment = pendingCounts.FirstOrDefault(x => x.TbpID == t.ID)?.CountComment ?? 0,
            })
            .Where(x => x.TotalPending > 0 || x.TotalPendingComment > 0)
            .ToList();
            return model;
        }
        public List<M4MRequest1> GetListM4M()
        {
            return (from m in db.M4MRequests
                    join p in db.Personals on m.CreateBy equals p.ID
                    join pg in db.PersonalGroups on p.GroupID equals pg.ID
                    join c in db.CRMCustomers on m.CustomerID equals c.ID into joinC
                    from c in joinC.DefaultIfEmpty()
                    orderby m.ID descending
                    select new M4MRequest1
                    {
                        ID = m.ID,
                        CreateName = p.Name,
                        CreateDate = m.CreateDate,
                        PerId = p.ID,
                        CustomerID = m.CustomerID,
                        CreateBy = m.CreateBy,
                        CustomerName = c != null ? c.FullName : "N/A",
                        ExpectedDate = m.ExpectedDate,
                        Image = p.Image,
                        ItemID = m.ItemID,
                        ChangeAfter = m.ChangeAfter,
                        ChangeBefore = m.ChangeBefore,
                        Approve1 = m.Approve1,
                        Approve2 = m.Approve2,
                        Approve3 = m.Approve3,
                        Approve4 = m.Approve4,
                        Approve5 = m.Approve5,
                        Approve6 = m.Approve6,
                        PerGroup1 = m.PerGroup1,
                        BossTBP = pg.Sep2,
                        BossBOD = pg.Sep3,
                        TotalTask = 0,
                        TotalCompleteTask = 0,
                        PerGroup = m.PerGroup,
                        ApproveTBPs = 0,
                        IsAudit = m.IsAudit,
                        AddEvidence = m.AddEvidence,
                        FileRecord = m.FileRecord,
                        Add3Lot = m.Add3Lot,
                    }).ToList();
        }
        public IEnumerable<M4MRequest1> GetAllIndexShow(string searchString, int page, int pageSize)
        {

            var model = GetListM4M().OrderBy(x => x.ID).Where(x => x.IsAudit);
            if (!string.IsNullOrEmpty(searchString))
            {
                // Chuyển chuỗi tìm kiếm về chữ thường để so sánh không phân biệt hoa thường
                var searchLower = searchString.ToLower();
                model = model.Where(x => 
                    x.ID.ToString().Contains(searchString) ||
                    (x.CreateName != null && x.CreateName.ToLower().Contains(searchLower)) || 
                    (x.ItemID != null && x.ItemID.ToLower().Contains(searchLower)) ||
                    (x.ChangeBefore != null && x.ChangeBefore.ToLower().Contains(searchLower)) ||
                    (x.ChangeAfter != null && x.ChangeAfter.ToLower().Contains(searchLower)) ||
                    (x.CustomerName != null && x.CustomerName.ToLower().Contains(searchLower))
                ).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<M4MRequest1> GetAllIndex(string searchString, string type, string type1, int page, int pageSize, string user = "", string username = "")
        {


            var groups = db.PersonalGroups.Where(g => g.Sep2 == user).Select(g => g.ID).ToList();
            var model = GetListM4M();
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString == "IsMyTask")
                {
                    var getApp2 = new PermissionDao().GetApprove("4MApprove2");
                    var getApp3 = new PermissionDao().GetApprove("4MApprove3");
                    var getApp4 = new PermissionDao().GetApprove("4MApprove4");
                    var getApp5 = new PermissionDao().GetApprove("4MApprove5");
                    var getApp6 = new PermissionDao().GetApprove("4MApprove6");

                    model = model.Where(x => x.CreateBy == user || ((x.Approve1 == null) && x.BossTBP == user) || (CheckTBPs(x.PerGroup).Contains(user) && !CheckComfirm(x.ID, username))
                            || (getApp2.Contains(username) && x.Approve2 == null) || (getApp3.Contains(username) && x.Approve3 == null) || (getApp4.Contains(username) && x.Approve4 == null)
                            || (getApp5.Contains(username) && x.Approve5 == null) || (getApp6.Contains(username) && x.Approve6 == null)).ToList();
                }
                else
                {
                    // Chuyển chuỗi tìm kiếm về chữ thường để so sánh không phân biệt hoa thường
                    var searchLower = searchString.ToLower();
                    model = model.Where(x => 
                        x.ID.ToString().Contains(searchString) ||
                        (x.CreateName != null && x.CreateName.ToLower().Contains(searchLower)) || 
                        (x.ItemID != null && x.ItemID.ToLower().Contains(searchLower)) ||
                        (x.ChangeBefore != null && x.ChangeBefore.ToLower().Contains(searchLower)) ||
                        (x.ChangeAfter != null && x.ChangeAfter.ToLower().Contains(searchLower)) ||
                        (x.CustomerName != null && x.CustomerName.ToLower().Contains(searchLower))
                    ).ToList();
                }
            }
            if (!string.IsNullOrEmpty(type) && type.Contains("Pending"))
            {
                model = model.Where(x =>
                    x.Approve1 != true ||
                    x.Approve2 != true ||
                    x.Approve3 != true ||
                    x.Approve4 != true ||
                    x.Approve5 != true ||
                    x.Approve6 != true
                ).ToList();
            }
            else if (!string.IsNullOrEmpty(type) && type.Contains("Done"))
            {
                model = model.Where(x =>
                    x.Approve1 == true &&
                    x.Approve2 == true &&
                    x.Approve3 == true &&
                    x.Approve4 == true &&
                    x.Approve5 == true &&
                    x.Approve6 == true &&
                    x.PerGroup1 == null
                ).ToList();
            }
            else if (!string.IsNullOrEmpty(type) && type.Contains("Publish"))
            {
                model = model.Where(x =>
                    x.Approve1 == true &&
                    x.Approve2 == true &&
                    x.Approve3 == true &&
                    x.Approve4 == true &&
                    x.Approve5 == true &&
                    x.Approve6 == true &&
                    x.PerGroup1 != null
                ).ToList();
            }

            if (!string.IsNullOrEmpty(type1) && type1.Contains("QA"))
            {
                model = model.Where(x =>
                    (x.Approve1 == true && x.Approve2 != true) ||
                    (x.Approve2 == true && x.Approve3 != true) ||
                    (x.Approve3 == true && x.Approve4 != true)
                ).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("RD"))
            {
                model = model.Where(x => x.Approve4 == true && x.Approve5 != true).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("BOD"))
            {
                model = model.Where(x => x.Approve5 == true && x.Approve6 != true).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("TBP"))
            {
                model = model.Where(x => x.Approve1 != true).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("No3Lot"))
            {
                // Lấy danh sách IDRequest có ít nhất một bản ghi 3lot
                var has3LotIds = db.M4MRequest3Lots.Select(lot => lot.IDRequest).Distinct().ToList();
                // Lọc các yêu cầu cần minh chứng nhưng chưa tạo bất kỳ bản ghi 3lot nào
                model = model.Where(x => x.Add3Lot == true && !has3LotIds.Contains(x.ID)).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("3LotNotEvaluated"))
            {
                // Lấy danh sách IDRequest có ít nhất một bản ghi 3lot chưa được đánh giá OK/NG (Type == null)
                var pendingEvalRequestIds = db.M4MRequest3Lots
                    .Where(lot => lot.Type == null)
                    .Select(lot => lot.IDRequest)
                    .Distinct()
                    .ToList();
                // Lọc các yêu cầu cần minh chứng đã có 3lot nhưng chưa đánh giá xong
                model = model.Where(x => x.Add3Lot == true && pendingEvalRequestIds.Contains(x.ID)).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("NoEvidenceFile"))
            {
                // Lọc các yêu cầu cần minh chứng nhưng chưa đăng tải file minh chứng
                model = model.Where(x => x.AddEvidence == true && string.IsNullOrEmpty(x.FileRecord)).ToList();
            }

            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<M4MRequest1> GetTBPPending(string user, int page, int pageSize)
        {
            return GetListM4M().Where(x => (x.Approve1 == null) && x.BossTBP == user).ToPagedList(page, pageSize);
        }
        public IEnumerable<M4MRequest1> GetTBPCPending(string user, int page, int pageSize)
        {
            var username = db.Users.FirstOrDefault(x => x.CodeID == user).Username;
            return GetListM4M().Where(x => CheckTBPs(x.PerGroup).Contains(user) && !CheckComfirm(x.ID, username) ).ToPagedList(page, pageSize);
        }
        public IEnumerable<M4MRequest1> Unfinish(string DepId, string type1)
        {

            var model = GetListM4M();

            if (!string.IsNullOrEmpty(type1) && type1.Contains("QA"))
            {
                model = model.Where(x =>
                    (x.Approve1 == true && x.Approve2 != true) ||
                    (x.Approve2 == true && x.Approve3 != true) ||
                    (x.Approve3 == true && x.Approve4 != true)
                ).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("RD"))
            {
                model = model.Where(x => x.Approve4 == true && x.Approve5 != true).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("BOD"))
            {
                model = model.Where(x => x.Approve5 == true && x.Approve6 != true).ToList();
            }
            else if (!string.IsNullOrEmpty(type1) && type1.Contains("TBP"))
            {
                model = model.Where(x => x.Approve1 != true).ToList();
            }

            return model;
        }
        public IEnumerable<M4MRequestCreatePending> GetCreatePending(string searching, int page, int pageSize)
        {
            var result = (from m in db.M4MRequests
                          join p in db.Personals on m.CreateBy equals p.ID
                          join pg in db.PersonalGroups on p.GroupID equals pg.ID
                          where m.Approve6 != true
                          group m by new { m.CreateBy, p.Name, GroupName = pg.Name, CreateImg = p.Image } into g
                          select new M4MRequestCreatePending
                          {
                              CreateImg = g.Key.CreateImg,
                              GroupName = g.Key.GroupName,
                              CreateBy = g.Key.CreateBy,
                              CreateName = g.Key.Name,
                              TotalPending = g.Count()
                          }).ToList();

            return result.Where(x => x.TotalPending > 0).ToPagedList(page, pageSize);
        }
        public List<M4MRequestMailReport1> GetStageReports(int year, string selectedStage = "Tất cả")
        {
            var result = new List<M4MRequestMailReport1>();

            for (int month = 1; month <= 12; month++)
            {
                var monthData = db.M4MRequests
                    .Where(r => r.CreateDate.Year == year && r.CreateDate.Month == month)
                    .ToList();
                int ep = 0, khuon = 0, xi = 0, son = 0;
                foreach (var item in monthData)
                {
                    string stage = item.ChangeStage?.ToLower() ?? "";

                    if (selectedStage == "Tất cả" || selectedStage.ToLower() == "ép")
                    {
                        if (stage.Contains("ép")) ep++;
                    }

                    if (selectedStage == "Tất cả" || selectedStage.ToLower() == "khuôn")
                    {
                        if (stage.Contains("khuôn")) khuon++;
                    }

                    if (selectedStage == "Tất cả" || selectedStage.ToLower() == "xi")
                    {
                        if (stage.Contains("xi")) xi++;
                    }

                    if (selectedStage == "Tất cả" || selectedStage.ToLower() == "sơn")
                    {
                        if (stage.Contains("sơn")) son++;
                    }
                }
                result.Add(new M4MRequestMailReport1
                {
                    Month = month,
                    Ep = ep,
                    Khuon = khuon,
                    Xi = xi,
                    Son = son
                });
            }

            return result;
        }
        public List<M4MRequestMailReport2> GetMonthlyApprovalReports(int? year)
        {
            var model = new List<M4MRequestMailReport2>();

            for (int month = 1; month <= 12; month++)
            {
                var monthRequests = db.M4MRequests
                    .Where(r => r.CreateDate.Year == year && r.CreateDate.Month == month);
                int total = monthRequests.Count();
                int finish = monthRequests.Count(r =>
                    r.Approve1By != null && r.Approve2By != null && r.Approve3By != null &&
                    r.Approve4By != null && r.Approve5By != null && r.Approve6By != null && r.PerGroup1 != null);
                int improcess = monthRequests.Count(r =>
                   r.Approve1By == null || r.Approve2By == null || r.Approve3By == null ||
                   r.Approve4By == null || r.Approve5By == null || r.Approve6By == null);
                model.Add(new M4MRequestMailReport2
                {
                    Month = month,
                    Total = total,
                    Finish = finish,
                    Improcess = improcess,
                    Done = total - finish - improcess,

                });
            }

            return model;
        }
        public IEnumerable<M4MRequestIndexSendMail> GetSendNotification(int page, int pageSize)
        {
            var model = (from m in db.M4MRequests
                         join p in db.Personals
                            on m.CreateBy equals p.ID
                         join c in db.CRMCustomers
                            on m.CustomerID equals c.ID
                         where !m.Public && m.Approve6 == true
                         select new M4MRequestIndexSendMail
                         {
                             ID = m.ID,
                             CreateName = p.Name,
                             CreateBy = p.ID,
                             CreateDate = m.CreateDate,
                             ItemID = m.ItemID,
                             Customer = c.FullName,
                             Content = m.ChangeReason,
                             ApplyDate = m.ExpectedDate,
                             CreateImage = p.Image
                         }).ToList();
            return model.ToPagedList(page, pageSize);
        }
        public string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/M4MRequests")
        {
            if (file == null || file.ContentLength == 0)
                return null;
            string originalFileName = Path.GetFileName(file.FileName);
            string extension = Path.GetExtension(originalFileName);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");
            string safeFileName = cleanName + extension;
            string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
            string fullPath = Path.Combine(folderPath, safeFileName);
            file.SaveAs(fullPath);
            return safeFileName;
        }
        public bool SendMail(long id, string subject)
        {
            try
            {
                var model = FindM4MRequest(id);
                var email = db.Personals.FirstOrDefault(x => x.ID == model.CreateBy);
                var approve1 = db.Users.FirstOrDefault(x => x.Username == model.Approve1By);
                var perGroup = model.PerGroup.Split(',').ToList();
                var groupEmail = (from p in db.PersonalGroups
                                  join e in db.Personals on p.Sep2 equals e.ID
                                  where perGroup.Contains(p.ID.ToString()) && e.Status == true
                                  select e.Email).Distinct().ToList();
                string emailString = string.Join(",", groupEmail);
                var mail = new SendEmail();
                string type = null;
                if (model.ChangeType == "1")
                {
                    type = "Máy móc";
                }
                else if (model.ChangeType == "2")
                {
                    type = "Nguyên vật liệu";
                }
                else if (model.ChangeType == "3")
                {
                    type = "Phương pháp";
                }
                else if (model.ChangeType == "4")
                {
                    type = model.OtherType;
                }

                var body = $@"
                    <p><strong>THÔNG BÁO THAY ĐỔI 4M</strong></p>

                    <p><strong>Kính gửi:</strong><br/>
                    Ban Giám đốc<br/>
                    Các bộ phận liên quan</p>
                    <p>Căn cứ theo yêu cầu cải tiến sản xuất và thực tế hiện trường, chúng tôi xin thông báo về thay đổi liên quan đến yếu tố 4M có mã số phiếu <strong style = 'color:blue'>{model.Id}</strong> (https://system.pte.vn/M4MRequest/detail/{model.Id}) như sau:</p>

                    <ul>
                        <li><strong>1. Loại thay đổi (4M):</strong>   {type}</li>
                        <li><strong>2. Nội dung thay đổi:</strong>    {model.ChangeBefore} -> {model.ChangeAfter}</li>
                        <li><strong>3. Thời gian áp dụng:</strong> Bắt đầu từ ngày    {model.ExpectedDate}</li>
                        <li><strong>4. Lý do thay đổi:</strong>    {model.ChangeReason}</li>
                        <li><strong>5. Người đề xuất:</strong>    {email.Name} - {email.ID}</li>
                        <li><strong>6. Người phê duyệt:</strong>    {approve1.FullName} - {approve1.CodeID}</li>
                    </ul>
                    ";

                mail.SendEmailHTML(emailString, email.Email, subject, body);


                return true;
            }
            catch { return false; }
        }
        public bool SendMailTBP(long id, string subject)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                var model = FindM4MRequest(id);
                var email = db.Personals.FirstOrDefault(x => x.ID == model.CreateBy);
                var group = db.PersonalGroups.FirstOrDefault(x => x.ID == email.GroupID).Sep2;
                var groupEmail = db.Personals.FirstOrDefault(x => x.ID == group).Email;

                var mail = new SendEmail();
                string type = null;
                if (model.ChangeType == "1")
                {
                    type = "Máy móc";
                }
                else if (model.ChangeType == "2")
                {
                    type = "Nguyên vật liệu";
                }
                else if (model.ChangeType == "3")
                {
                    type = "Phương pháp";
                }
                else if (model.ChangeType == "4")
                {
                    type = model.OtherType;
                }
                var body = $@"
                    <p><strong>THÔNG BÁO THAY ĐỔI 4M</strong></p>

                    <p><strong>Kính gửi:</strong>
                    Trưởng bộ phận<br/>
                    <p>Hệ thống xin thông báo đang có một yêu cầu đánh giá 4M  cần được kiểm tra và phê duyệt <strong style = 'color:blue'>{model.Id}</strong> (https://system.pte.vn/M4MRequest/detail/{model.Id}) với nội dung như sau:</p>
                    <ul>
                        <li><strong>1. Loại thay đổi (4M):</strong>   {type}</li>
                        <li><strong>2. Nội dung thay đổi:</strong>    {model.ChangeBefore} -> {model.ChangeAfter}</li>
                        <li><strong>3. Thời gian áp dụng:</strong> Bắt đầu từ ngày    {model.ExpectedDate}</li>
                        <li><strong>4. Lý do thay đổi:</strong>    {model.ChangeReason}</li>
                        <li><strong>5. Người đề xuất:</strong>    {email.Name} - {email.ID}</li>
                    </ul> 
                    ";
                mail.SendEmailHTML(groupEmail, email.Email, subject, body);


                return true;
            }
            catch (Exception ex) { return false; }
        }
        public bool SendMailPublish(string listDep, List<long> docs, string user, string subject)
        {
            var models = db.M4MRequests.Where(x => docs.Contains(x.ID)).ToList();
            foreach (var item in models)
            {
                item.Public = true;
            }
            db.SaveChanges();
            var listGroup = (listDep ?? "")
                   .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(x => x.Trim())
                   .ToList();
            var emailString = (listGroup.Count != 0 ? new UserDao().GetAllEmail(listGroup) : "all@pte.vn");
            var email = new UserDao().ViewDetail(user);
            // tạo các dòng table từ danh sách models
            string rows = "";

            foreach (var item in models)
            {
                rows += $@"
    <tr>
      
        <td>{item.ID}</td>
        <td>
            {item.CreateBy}<br/>
            <span style='font-size:12px;color:gray'>
                Created {item.CreateDate:dd/MM/yyyy}
            </span>
        </td>
        <td>{item.ItemID}</td>
        <td>{item.ChangeReason}</td>
        <td>{(item.ExpectedDate.HasValue ? item.ExpectedDate.Value.ToString("dd/MM/yyyy") : "")}</td>
        <td>
            <a href='https://system.pte.vn/M4MRequest/Detail/{item.ID}'>
                https://system.pte.vn/M4MRequest/Detail/{item.ID}
            </a>
        </td>
    </tr>";
            }


            var header = @"
                <tr style='background-color:#f2f2f2;font-weight:bold'>
        
                    <td>ID</td>
                    <td>Người tạo, ngày tạo</td>
                    <td>Mã sản phẩm</td>
                    <td>Nội dung thay đổi</td>
                    <td>Ngày dự kiến áp dụng</td>
                    <td>Chi tiết</td>
                </tr>";



            var mail = new SendEmail();
            var body = $@"
                <p>Kính gửi các anh/chị,</p>

                <p>
                Phòng QAQC (QMS) xin thông báo đến các anh/chị về yêu cầu thay đổi như sau:
                </p>

                <table border='1' cellspacing='0' cellpadding='5' 
                style='border-collapse: collapse; font-family: Arial; font-size: 14px; width:100%;'>

                    <thead>
                        {header}
                    </thead>

                    <tbody>
                        {rows}
                    </tbody>

                </table>

                <p>
                Trân trọng,<br/>
                Phòng QAQC (QMS)
                </p>
            ";

            mail.SendEmailHTML(emailString, email.Email, subject, body);


            return true;
        }

        /// <summary>
        /// Cập nhật trạng thái trường AddEvidence cho M4MRequest
        /// </summary>
        /// <param name="id">Mã định danh yêu cầu</param>
        /// <param name="addEvidence">Có minh chứng hay không</param>
        /// <returns>True nếu thành công, False nếu thất bại</returns>
        public bool UpdateAddEvidence(long id, bool addEvidence)
        {
            try
            {
                var request = db.M4MRequests.Find(id);
                if (request == null) return false;
                request.AddEvidence = addEvidence;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Cập nhật trạng thái trường Add3Lot cho M4MRequest
        /// </summary>
        /// <param name="id">Mã định danh yêu cầu</param>
        /// <param name="add3Lot">Có chạy thử 3Lot hay không</param>
        /// <returns>True nếu thành công, False nếu thất bại</returns>
        public bool UpdateAdd3Lot(long id, bool add3Lot)
        {
            try
            {
                var request = db.M4MRequests.Find(id);
                if (request == null) return false;
                request.Add3Lot = add3Lot;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
