using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using Model.Code;
using static iTextSharp.text.pdf.AcroFields;
using static System.Net.Mime.MediaTypeNames;
using System.CodeDom;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Text.RegularExpressions;
using System.ComponentModel;
using ZedGraph;

namespace Model.Dao
{
    public class DocumentCoreOfficialDao
    {
        DataAccess db = null;
        public DocumentCoreOfficialDao()
        {
            db = new DataAccess();
        }
      
        public DocumentCoreOfficial ViewDetail(long id)
        {
            return db.DocumentCoreOfficials.Find(id);
        }
        public DocumentCoreOfficialEdit ViewEdit(long id)
        {
            return (from d in db.DocumentCoreOfficials
                    join c in db.DocumentCores
                        on d.CoreID equals c.ID
                    where d.ID == id
                    select new DocumentCoreOfficialEdit
                    {
                        // ===== dữ liệu từ d =====
                        ID = d.ID,
                        CoreID = d.CoreID,
                        Version = d.Version,
                        Status = d.Status,
                        ReasonType = d.ReasonType,
                        GroupID = d.GroupID,
                   
                        ItemID = d.ItemID,
                        Description = d.Description,
                        LinkFile = d.LinkFile,
                        LinkFile2 = d.LinkFile2,
                        LinkFileOrigin = d.LinkFileOrigin,
                        Tag = d.Tag,
                        CreateBy = d.CreateBy,
                        CreateDate = d.CreateDate,
                   
                        PromulgateDate = d.PromulgateDate,
                        ExpriedDate = d.ExpriedDate,
                   
                        Permission1 = d.Permission1,
                        Permission2 = d.Permission2,
                        Permission3 = d.Permission3,
                        ViewAll = d.ViewAll,
                        DownPDF = d.DownPDF,
                        DocCode = d.DocCode,
                        Publish = d.Publish,
                   
                        // ===== dữ liệu từ c =====
                        TypeDrawing = c.TypeDrawing,
                        Origin = c.Origin
                    }).FirstOrDefault();

        }
        public DocumentCoreOfficial FindIDFormCore1(long idcore)
        {
            try
            {
                var check = db.DocumentCoreOfficials.FirstOrDefault(x => x.CoreID == idcore);
                return check;
            }
            catch { return null; }
        }
        public int CountUsing(long? month, long? year)
        {
            if (month != null && year != null) return db.DocumentCoreOfficials.Count(x => (x.ExpriedDate > DateTime.Now || x.ExpriedDate == null) && x.CreateDate.Month == month && x.CreateDate.Year == year);
            return db.DocumentCoreOfficials.Count(x => (x.ExpriedDate > DateTime.Now || x.ExpriedDate == null));
        }
        public int CountExpried(long? month, long? year)
        {
            if (month != null && year != null) return db.DocumentCoreOfficials.Count(x => x.ExpriedDate < DateTime.Now && x.CreateDate.Month == month && x.CreateDate.Year == year);
            return db.DocumentCoreOfficials.Count(x => x.ExpriedDate < DateTime.Now);
        }
        public int CountStop(long? month, long? year)
        {
            if (month != null && year != null) return db.DocumentCoreOfficials.Count(x => x.Status == "D" && x.CreateDate.Month == month && x.CreateDate.Year == year);
            return db.DocumentCoreOfficials.Count(x => x.Status == "D");
        }
        public long Insert(DocumentCoreOfficial item)
        {
            item.Publish = false;
            db.DocumentCoreOfficials.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public List<DocumentCOPDF> ListCOPDF(string iditem)
        {
            var listIDGroup = new DocumentCoreGroupDao().ListAll().Select(x=>x.ID);
            var similar = new ItemSimilarDao().GetItemMain(iditem);
            var listStringG = new List<string>();
            if(similar != null)
            {
                iditem = similar.ItemID1;
                listStringG = similar.DocGroupID.Split(',').ToList();
            }
            var model = (from d in db.DocumentCoreOfficials
                         join gr in db.DocumentCoreGroups
                        on d.GroupID equals gr.ID
                         where d.Status == "A" && d.ItemID == iditem && d.ViewAll == true && listIDGroup.Contains(d.GroupID.Value) 
                         && (listStringG == null ||  listStringG.Contains(d.GroupID.ToString()))
                         orderby d.CreateDate descending
                         select new DocumentCOPDF
                         {
                             Description = d.Description,
                             DocCode = d.DocCode,
                             IDDoc = d.ID,
                             Version = d.Version,
                             GroupName = gr.Type3,
                         });
            return model.ToList();
        }
        public bool Update(DocumentCoreOfficial entity)
        {
            try
            {
                var temp = db.DocumentCoreOfficials.Find(entity.ID);
                temp.ItemID = entity.ItemID;
                temp.ReasonType = entity.ReasonType;
                temp.Description = entity.Description;
                temp.GroupID = entity.GroupID;
                temp.Permission1 = entity.Permission1;
                temp.Permission2 = entity.Permission2;
                temp.Permission3 = entity.Permission3;
                temp.Status = entity.Status;
                temp.Tag = entity.Tag;
                temp.Version = entity.Version;
                temp.ViewAll = entity.ViewAll;
                temp.DownPDF = entity.DownPDF;
                temp.DocCode = entity.DocCode;
                temp.PromulgateDate = entity.PromulgateDate;
                temp.ExpriedDate = entity.ExpriedDate;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public long FindIDFormCore(long idcore)
        {
            try
            {
                var check = db.DocumentCoreOfficials.Where(x => x.CoreID == idcore);
                if (check != null || check.Count() > 0)
                {
                    return check.FirstOrDefault().ID;
                }
                else { return 0; }
            }
            catch { return 0; }
        }
        public bool DocumentAgain(long id, string user)
        {
            var model = ViewDetail(id);
            var doc = new DocumentCoreDao().ViewDetail(model.CoreID);
            //doc.CreateBy = user;
            //doc.CreateDate = DateTime.Now;
            doc.Approve1 = true;
            doc.Approve1Name = "Ban hành lại";
            doc.Approve1Date = DateTime.Now;
            doc.Approve2 = false;
            doc.Approve2Name = null;
            doc.Approve2Date = null;
            doc.Approve3 = false;
            doc.Approve3Name = null;
            doc.Approve3Date = null;
            db.DocumentCores.Add(doc);
            db.SaveChanges();
            return true;
        }
        public bool Delete(string LinkFile, long id)
        {
           
                var doc = db.DocumentCores.FirstOrDefault(x => x.ID == id);
                if(doc.Approve3 == true)
                {
                    var cate = db.DocumentCoreOfficials.FirstOrDefault(x => x.LinkFile2 == LinkFile);
                    db.DocumentCoreOfficials.Remove(cate);
                    db.SaveChanges();
                    return true;
                }
               return false;
          

        }
        public bool ReverseFile(long id)
        {
            var model = db.DocumentCoreOfficials.Find(id);
            (model.LinkFile, model.LinkFile2) = (model.LinkFile2, model.LinkFile);
            db.SaveChanges();
            return true;
        }
        public int CountQtyDoc1(string itemid)
        {
            try
            {
                if (string.IsNullOrEmpty(itemid)) return 0;
                string searchItem = itemid.Trim();

                var itemSimilar = new ItemSimilarDao();
                var approvedLinks = itemSimilar.GetAll().ToList();

                // 1. Tập hợp các ID nhóm tài liệu (thư mục) thực tế đã có file
                var activeGroups = new List<string>();

                // - Từ chính sản phẩm
                activeGroups.AddRange(db.DocumentCoreOfficials
                    .Where(x => x.ItemID == searchItem && x.Status == "A" && x.GroupID != null)
                    .Select(x => x.GroupID.ToString())
                    .Distinct());

                var parentLinks = approvedLinks.Where(x => itemSimilar.ListItem2(x.ItemID2).Contains(searchItem)).ToList();
                foreach (var link in parentLinks)
                {
                    var allowedDocGroupsLong = itemSimilar.ListItem2(link.DocGroupID)
                                                          .Select(s => long.TryParse(s, out long val) ? val : 0)
                                                          .Where(v => v > 0)
                                                          .ToList();

                    var parentGroupIds = db.DocumentCoreOfficials
                        .Where(x => x.ItemID == link.ItemID1 && x.Status == "A" && x.GroupID != null && allowedDocGroupsLong.Contains(x.GroupID.Value))
                        .Select(x => x.GroupID.ToString())
                        .Distinct()
                        .ToList();

                    activeGroups.AddRange(parentGroupIds);
                }
                
                return activeGroups.Distinct().Count();
            }
            catch { return 0; }
        }
        public int CountQtyDocItem(string itemid, long groupID)
        {
            var itemSimilar = new ItemSimilarDao();
            // 1. Đếm trực tiếp
            var count = db.DocumentCoreOfficials.Count(x => x.ItemID == itemid && x.GroupID == groupID && x.Status == "A");
           
            // 2. Đếm từ tất cả các mã cha liên quan đến nhóm này
            var parentLinks = itemSimilar.GetGroups(itemid);
            foreach (var link in parentLinks)
            {
                var docGroupIds = itemSimilar.ListItem2(link.DocGroupID);
                if (docGroupIds.Contains(groupID.ToString()))
                {
                    count += db.DocumentCoreOfficials.Count(x => x.ItemID == link.ItemID1 && x.GroupID == groupID && x.Status == "A");
                }
            }
            return count;
        }
        public List<DocumentCoreOfficialSimilar> GetSimilar ( string item  )
        {
            var model = db.ItemSimilars.Where(x => x.ItemID2.Contains(item)).ToList();
            var groupId = new List<long>() { 9 , 10};
            var similars = new List<DocumentCoreOfficialSimilar>();
            foreach (var i in model)
            {
                var filteredGroups = i.DocGroupID
                                      .Split(',')
                                      .Select(x => long.Parse(x))
                                      .Where(x => groupId.Contains(x)) 
                                      .ToList();
                if (!filteredGroups.Any()) continue;

                var similar = new DocumentCoreOfficialSimilar
                {
                    ItemId = i.ItemID1,
                    GroupIds = filteredGroups
                };

                similars.Add(similar);
            }
            return similars;
        }
        public IEnumerable<DocumentCoreOfficialItem> GetAllDocItem()
        {
            return db.DocumentCoreOfficialItems.ToList();
        }
        public List<DocumentCoreOfficial> GetListPublish(List<long> ids)
        {
            return GetAll().Where(x => ids.Contains(x.ID)).ToList();
        }
        public List<DocumentCoreOfficial> GetNotPublish()
        {
            var model = db.DocumentCoreOfficials.Where(x => !x.Publish).ToList();
            return model;
        }
        public IEnumerable<DocumentCoreOfficialReport> CountTotal(int? year)
        {
            var docOff = db.DocumentCoreOfficials.Where(x => x.CreateDate.Year == year).ToList();
            var doc = db.DocumentCores.Where(x => x.CreateDate.Year == year).ToList();
            var result = new List<DocumentCoreOfficialReport>();
            for (int month = 1; month <= 12; month++)
            {
                var monthDataOff = docOff.Where(x => x.CreateDate.Month == month);
                var monthData = doc.Where(x => x.CreateDate.Month == month && !docOff.Any(a=>a.CoreID == x.ID));
                result.Add(new DocumentCoreOfficialReport
                {
                    Month = month,
                    QtyRequest = monthData.Count(),
                    QtyPublic = monthDataOff.Count(),
                });
            }
            return result;
        }
        public IEnumerable<DocumentCoreOfficialReport> TotalCountOffical(int? year)
        {
            var model = db.DocumentCoreOfficials.Where(x => x.CreateDate.Year == year);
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
        public IEnumerable<DocumentCoreOfficial> GetAll()
        {
            return db.DocumentCoreOfficials.ToList();
        }
        public IEnumerable<long> GetListAllIDCore()
        {
            try
            {
                return db.DocumentCoreOfficials.Where(x => x.CoreID != null).Select(x => x.CoreID).Distinct().ToList();
            }
            catch { return null; }
        }
        //thêm dữ liệu Description
        public IEnumerable<DocumentCoreOfficialDoc> GetListSameCode(string code, long type, string docCode)
        {
            try
            {
                var groupDoc = new DocumentCoreGroupDao().ViewDetail(type);
                if (string.IsNullOrEmpty(code) || code == "Chưa chọn sản phẩm")
                {
                    return (from o in db.DocumentCoreOfficials
                            join d in db.DocumentCores on o.CoreID equals d.ID
                            where o.GroupID == type && o.DocCode == docCode
                            select new DocumentCoreOfficialDoc
                            {
                                ID = o.ID,
                                Status = o.Status,
                                ReasonType = o.ReasonType,
                                ReasonDes = d.ReasonDesc,
                                Description = o.Description,
                                Version = o.Version,
                                DocCode = o.DocCode,
                                CreateBy = o.CreateBy,
                                CreateDate = o.CreateDate,
                                ExpriedDate = o.ExpriedDate,
                                PromulgateDate = o.PromulgateDate,
                                CreateByDoc = d.CreateBy,
                                CreateDateDoc = d.CreateDate,
                            }).ToList();
                }
                else
                {
                    return (from o in db.DocumentCoreOfficials
                            join d in db.DocumentCores on o.CoreID equals d.ID
                            where o.ItemID == code && o.GroupID == type
                            select new DocumentCoreOfficialDoc
                            {
                                ID = o.ID,
                                Status = o.Status,
                                ReasonType = o.ReasonType,
                                ReasonDes = d.ReasonDesc,
                                Description = o.Description,
                                Version = o.Version,
                                DocCode = o.DocCode,
                                CreateBy = o.CreateBy,
                                CreateDate = o.CreateDate,
                                ExpriedDate = o.ExpriedDate,
                                PromulgateDate = o.PromulgateDate,
                                CreateByDoc = d.CreateBy,
                                CreateDateDoc = d.CreateDate,

                            }).ToList();
                }
            }
            catch { return null; }

        }
        public IEnumerable<DocumentCoreOfficialListItem> GetListSameGroup(long type,string docCode)
        {
            try
            {
                var groupDoc = new DocumentCoreGroupDao().ViewDetail(type);
                return (from o in db.DocumentCoreOfficials
                        join g in db.DocumentCoreGroups on o.GroupID equals g.ID
                        join i in db.Items on o.ItemID equals i.ID
                        where o.DocCode == docCode
                        select new DocumentCoreOfficialListItem
                        {
                            ID = o.ID,
                            ItemID = i.ID,
                            ItemName = i.Name,
                            GroupName = g.Name,
                            ItemID2 = i.ID2,
                        }).ToList();



            }
            catch { return null; }

        }
        public IEnumerable<DocumentCoreOfficialIndex> ViewListPage(string searchString, int page, int pageSize)
        {

            var model = (from a in db.DocumentCoreOfficials
                         join g in db.DocumentCoreGroups
                           on a.GroupID equals g.ID
                         orderby a.ID descending
                         select new DocumentCoreOfficialIndex
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             ReasonType = a.ReasonType,
                             ItemID = a.ItemID,
                             CreateDate = a.CreateDate,
                             Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                             GroupName = g.Name,
                             LinkFile = a.LinkFile,
                             Tag = a.Tag,
                             DownPDF = a.DownPDF,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CreateBy.Contains(searchString) || x.ItemID.Contains(searchString) || x.Desc.Contains(searchString) || x.GroupName.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }
        //giao diện DocumentCoreOfficial/Index2
        public IEnumerable<DocumentCoreOfficialIndex> ViewListPage2(long? idgroup, string searchString, int page, int pageSize)
        {
            if (idgroup != null)
            {
                var model = (from a in db.DocumentCoreOfficials
                             join g in db.DocumentCoreGroups
                               on a.GroupID equals g.ID
                             where a.GroupID == idgroup && a.Status == "A"
                             orderby a.ID descending
                             select new DocumentCoreOfficialIndex
                             {
                                 ID = a.ID,
                                 PromulgateDate = a.PromulgateDate,
                                 ExpriedDate = a.ExpriedDate,
                                 Version = a.Version,
                                 ReasonType = a.ReasonType,
                                 ItemID = a.ItemID,
                                 Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                                 GroupName = g.Name,
                                 LinkFile = a.LinkFile2,
                                 CoreID = a.CoreID,
                                 Tag = a.Tag,
                                 DownPDF = a.DownPDF,
                                 DocCode = a.DocCode,
                             });
                if (!String.IsNullOrEmpty(searchString))
                {
                    model = model.Where(a => a.ID.ToString() == searchString || a.ItemID.Contains(searchString) || a.Desc.Contains(searchString) || a.Tag.Contains(searchString) || a.DocCode.Contains(searchString));
                }
                return model.ToPagedList(page, pageSize);
            }
            else
            {
                var model = (from a in db.DocumentCoreOfficials
                             join g in db.DocumentCoreGroups
                               on a.GroupID equals g.ID
                             where a.Status == "A"
                             orderby a.ID descending
                             select new DocumentCoreOfficialIndex
                             {
                                 ID = a.ID,
                                 ReasonType = a.ReasonType,
                                 ItemID = a.ItemID,
                                 PromulgateDate = a.PromulgateDate,
                                 ExpriedDate = a.ExpriedDate,
                                 Version = a.Version,
                                 Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                                 GroupName = g.Name,
                                 LinkFile = a.LinkFile,
                                 Tag = a.Tag,
                                 TypeFile = "",
                                 ItemName = "",
                                 CoreID = a.CoreID,
                                 DownPDF = a.DownPDF,
                                 DocCode = a.DocCode
                             });

                if (!String.IsNullOrEmpty(searchString))
                {
                    model = model.Where(a => a.ItemID.Contains(searchString) || a.Desc.Contains(searchString) || a.ID.ToString() == searchString || a.Tag.Contains(searchString) || a.DocCode.Contains(searchString));
                }

                return model.ToPagedList(page, pageSize);
            }

            //      //model = model.ToPagedList(page, pageSize).ToList();
            //return model;
        }
        public IEnumerable<DocumentCoreOfficialIndex> ViewListFolderT2Item(string itemid, string type2)
        {
            var model = (from a in db.DocumentCoreOfficials
                         join g in db.DocumentCoreGroups
                           on a.GroupID equals g.ID
                         where a.ItemID == itemid && g.Type2 == type2 && a.Status == "A"
                         orderby a.ID descending
                         select new DocumentCoreOfficialIndex
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             ReasonType = a.ReasonType,
                             ItemID = a.ItemID,
                             CreateDate = a.CreateDate,
                             Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                             GroupName = g.Name,
                             LinkFile = a.LinkFile,
                             Tag = a.Tag,
                             TypeFile = "",
                             ItemName = "",
                             DownPDF = a.DownPDF,
                         });
            return model.ToList();
        }
        public IEnumerable<DocumentCoreOfficialIndex> ViewListGroupItem(string itemid, long groupid)
        {
            // 1. Lấy tài liệu trực tiếp của mã sản phẩm
            var model = (from a in db.DocumentCoreOfficials
                         join g in db.DocumentCoreGroups on a.GroupID equals g.ID
                         where a.ItemID == itemid && a.GroupID == groupid && a.Status == "A"
                         orderby a.ID descending
                         select new DocumentCoreOfficialIndex
                         {
                             ID = a.ID,
                             CreateBy = a.CreateBy,
                             ReasonType = a.ReasonType,
                             ItemID = a.ItemID,
                             CreateDate = a.CreateDate,
                             Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                             GroupName = g.Name,
                             LinkFile = a.LinkFile2,
                             Tag = a.Tag,
                             TypeFile = "",
                             ItemName = "",
                             DownPDF = a.DownPDF,
                             DocCode = a.DocCode
                         }).ToList();

            // 2. Lấy tài liệu từ các mã cha (liên kết song song)
            var itemSimilar = new ItemSimilarDao();
            var parentLinks = itemSimilar.GetGroups(itemid);
            foreach (var link in parentLinks)
            {
                var docGroupIds = itemSimilar.ListItem2(link.DocGroupID);
                if (docGroupIds.Contains(groupid.ToString()))
                {
                    var parentName = new ItemDao().GetName(link.ItemID1);
                    var parentDocs = (from a in db.DocumentCoreOfficials
                                      join g in db.DocumentCoreGroups on a.GroupID equals g.ID
                                      where a.ItemID == link.ItemID1 && a.GroupID == groupid && a.Status == "A"
                                      select new DocumentCoreOfficialIndex
                                      {
                                          ID = a.ID,
                                          CreateBy = a.CreateBy,
                                          ReasonType = a.ReasonType,
                                          ItemID = a.ItemID, 
                                          CreateDate = a.CreateDate,
                                          Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                                          GroupName = g.Name,
                                          LinkFile = a.LinkFile2,
                                          Tag = a.Tag,
                                          TypeFile = "",
                                          ItemName = parentName + " (Kế thừa từ: " + link.ItemID1 + ")",
                                          DownPDF = a.DownPDF,
                                          DocCode = a.DocCode
                                      }).ToList();
                    model.AddRange(parentDocs);
                }
            }

            return model.OrderByDescending(x => x.ID).ToList();
        }
        public IEnumerable<BaseView1> ViewFolderItem(string itemid)
        {
            var model = (from a in db.DocumentCoreOfficials
                         join g in db.DocumentCoreGroups
                           on a.GroupID equals g.ID
                         where a.ItemID == itemid && a.Status == "A"
                         orderby a.ID descending
                         select new BaseView1
                         {
                             I1 = g.ID,
                             S1 = g.Type1,
                             S2 = g.Type2,
                             S3 = g.Type3,
                         });
            return model.Distinct().ToList();
        }
        public IEnumerable<DocumentCoreOfficialDocItem> ViewFolderItem1(string itemid)
        {
            try
            {
                // 1. Tài liệu gán trực tiếp cho Item
                var docItem = new DocumentCoreOfficialItemDao().ViewDetail(itemid);
                var directDocIds = docItem != null
                    ? docItem.DocId.Split(',').Select(x => x.Trim())
                    : Enumerable.Empty<string>();

                // 2. Tài liệu thừa hưởng từ tất cả các mã cha (Liên kết song song)
                var parentLinks = new ItemSimilarDao().GetGroups(itemid);
                var inheritedDocIds = parentLinks
                    .SelectMany(x => x.DocGroupID.Split(','))
                    .Select(x => x.Trim());

                // Gộp tất cả ID nhóm tài liệu lại
                var allDocIds = directDocIds.Concat(inheritedDocIds).Distinct().ToList();

                var model = (from a in db.DocumentCoreGroups
                             where allDocIds.Contains(a.ID.ToString())
                             orderby a.ID descending
                             select new DocumentCoreOfficialDocItem
                             {
                                 ID = a.ID,
                                 Type3 = a.Type3,
                                 QtyDoc = 0
                             });
                return model.Distinct().ToList();
            }
            catch { return null; }
        }
        public IEnumerable<DocumentCoreOfficialIndex> ListTop(int topsize)
        {
            List<DocumentCoreOfficialIndex> model = new List<DocumentCoreOfficialIndex>();
            model = (from a in db.DocumentCoreOfficials
                     join g in db.DocumentCoreGroups
                       on a.GroupID equals g.ID
                     orderby a.ID descending
                     select new DocumentCoreOfficialIndex
                     {
                         ID = a.ID,
                         CreateBy = a.CreateBy,
                         ReasonType = a.ReasonType,
                         ItemID = a.ItemID,
                         CreateDate = a.CreateDate,
                         Desc = g.Group1.StartsWith("PR") ? (a.DocCode + " " + a.Description) : a.Description,
                         GroupName = g.Name,
                         LinkFile = a.LinkFile2,
                         Tag = a.Tag,
                         TypeFile = "",
                         ItemName = "",
                         DownPDF = a.DownPDF,
                     }).Take(topsize).ToList();
            foreach (var item in model)
            {
                item.ItemName = new ItemDao().GetName(item.ItemID);
                long idsftp = 0;
                try { idsftp = Convert.ToInt64(item.LinkFile); } catch { }
                item.TypeFile = new SFTPDao().GetTypeFile(idsftp);
            }

            return model.ToList();
        }
        public IEnumerable<DocumentCoreOfficialList> ViewListPageReport(long? status, string searchString, string type, long? month, long? year, int page, int pageSize)
        {
            var model = (from d in db.DocumentCoreOfficials
                         join c in db.DocumentCores on d.CoreID equals c.ID
                         join g in db.DocumentCoreGroups on d.GroupID equals g.ID
                         select new DocumentCoreOfficialList
                         {
                             CreateDate = d.CreateDate,
                             ID = d.ID,
                             GroupName = g.Name,
                             GroupID = d.GroupID,
                             Desciption = g.Group1.StartsWith("PR") ? (d.DocCode + " " + d.Description) : d.Description,
                             DocCode = d.DocCode,
                             Version = d.Version,
                             PromulgateDate = d.PromulgateDate,
                             ExpriedDate = d.ExpriedDate,
                             CreateBy = c.CreateBy,
                             Approve3 = c.Approve3Name,
                             DID = c.ID,
                             Status = d.Status,
                             ReasonDes = c.ReasonDesc,
                         }).ToList();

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
                model = model.Where(x => x.ID.ToString() == searchString || (x.Desciption != null && x.Desciption.ToLower().Contains(searchString)) || (x.DocCode != null && x.DocCode.ToLower().Contains(searchString))).ToList();
            }
            if (status != null)
            {
                if (status == 1)
                {
                    model = model.Where(x => (x.ExpriedDate > DateTime.Now || x.ExpriedDate == null) && x.Status != "D").ToList();
                }
                else if (status == 2)
                {
                    model = model.Where(x => x.ExpriedDate < DateTime.Now && x.Status != "D").ToList();

                }
                else if (status == 3)
                {
                    model = model.Where(x => x.Status == "D").ToList();
                }
            }
            return model.ToPagedList(page, pageSize);
        }
        public bool SendMailPublish(string listDep, List<long> docs, string user, string subject)
        {
            var models = GetListPublish(docs);
            foreach (var item in models)
            {
                item.Publish = true;
            }
            db.SaveChanges();
            var listGroup = (listDep ?? "")
                   .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(x => x.Trim())
                   .ToList();
            var emailString = (listGroup.Count != 0 ? new UserDao().GetAllEmail(listGroup) : "all@pte.vn");
            var email = new UserDao().ViewDetail(user);
            // tạo các dòng table từ danh sách models
            var rows = new StringBuilder();
            
            foreach (var item in models)
            {
                var doc = db.DocumentCores.Find(item.CoreID).ReasonDesc;
                rows.AppendLine($@"
                    <tr>
                        <td>{item.ID}</td>
                        <td>{doc}</td>
                        <td>{item.Version}</td>
                        <td>{item.DocCode}</td>
                        <td>{item.PromulgateDate:dd/MM/yyyy}</td>
                        <td>{(item.ExpriedDate.HasValue ? item.ExpriedDate.Value.ToString("dd/MM/yyyy") : "Vô hạn")}</td>
                        <td>{item.Description}</td>
                        <td>https://system.pte.vn/DocumentCoreOfficial/Edit/{item.ID}</td>
                    </tr>");
            }

            var header = @"
                <tr style='background-color: #f2f2f2; font-weight: bold;'>
                    <th>ID</th>
                    <th>Lý do ban hành</th>
                    <th>Version</th>
                    <th>Mã tài liệu</th>
                    <th>Ngày Ban Hành</th>
                    <th>Ngày Hết Hạn</th>
                    <th>Diễn Giải</th>
                    <th>Xem chi tiết</th>
                </tr>";



            var mail = new SendEmail();
            var body = $@"
                <p>Kính gửi các anh/chị,</p>
                <p>Phòng QAQC (QMS) xin thông báo đến các anh/chị về việc <strong style='color:blue'>Ban Hành Tài Liệu</strong> sau:</p>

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

            mail.SendEmailHTML(emailString, email.Email, subject, body);


            return true;
        }
    }
}
