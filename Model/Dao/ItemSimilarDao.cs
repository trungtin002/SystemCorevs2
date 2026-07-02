using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using PagedList;
using Model.View;
using static iTextSharp.text.pdf.AcroFields;

namespace Model.Dao
{
    public class ItemSimilarDao
    {
        DataAccess db = null;
        public ItemSimilarDao()
        {
            db = new DataAccess();
        }
 
        public bool IsChildOfAny(string itemID1)
        {
            if (string.IsNullOrEmpty(itemID1)) return false;
            itemID1 = itemID1.Trim(); // Loại bỏ khoảng trắng đầu/cuối của mã đầu vào
            // Tối ưu hóa đọc dữ liệu (No-Tracking) và chỉ lấy cột cần thiết (Projection)
            var candidates = db.ItemSimilars.AsNoTracking()
                                           .Where(x => x.ItemID2.Contains(itemID1))
                                           .Select(x => x.ItemID2)
                                           .ToList();
            foreach (var item2 in candidates)
            {
                var children = ListItem2(item2);
                if (children.Any(c => string.Equals(c, itemID1, StringComparison.OrdinalIgnoreCase))) return true;
            }
            return false;
        }

        public string GetParentRoots(string itemID1)
        {
            if (string.IsNullOrEmpty(itemID1)) return null;
            itemID1 = itemID1.Trim(); // Loại bỏ khoảng trắng đầu/cuối của mã đầu vào
            // Tìm các liên kết trong DB sử dụng AsNoTracking và Projection để tránh tải toàn bộ cột
            var candidates = db.ItemSimilars.AsNoTracking()
                                           .Where(x => x.ItemID2.Contains(itemID1))
                                           .Select(x => new { x.ItemID1, x.ItemID2 })
                                           .ToList();
            var parentRoots = new List<string>();
            foreach (var item in candidates)
            {
                var children = ListItem2(item.ItemID2);
                if (children.Any(c => string.Equals(c, itemID1, StringComparison.OrdinalIgnoreCase)))
                {
                    parentRoots.Add(item.ItemID1.Trim()); // Thêm mã gốc cha đã bỏ khoảng trắng
                }
            }
            if (parentRoots.Count == 0) return null;
            // Trả về danh sách tất cả các mã gốc cha duy nhất, phân tách bằng dấu phẩy
            return string.Join(", ", parentRoots.Distinct());
        }
 
        public List<string> ListItem2(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) return new List<string>();
            return item.Split(',')
                       .Select(x => x.Trim())
                       .Where(x => !string.IsNullOrEmpty(x))
                       .ToList();
        }
        public IEnumerable<ItemSimilar> GetAll()
        {
            return db.ItemSimilars.Where(x=>x.Status == true && x.TypeS == "DocumentCore").ToList();
        }
        
        public string Insert(ItemSimilar item)
        {
            try
            {
                // Chuẩn hóa và loại bỏ khoảng trắng dư thừa trong dữ liệu trước khi xử lý và lưu
                item.ItemID1 = item.ItemID1?.Trim();
                item.TypeS = item.TypeS?.Trim();
                if (item.ItemID2 != null)
                {
                    item.ItemID2 = string.Join(",", item.ItemID2.Split(',')
                                                                .Select(x => x.Trim())
                                                                .Where(x => !string.IsNullOrEmpty(x)));
                }
                if (item.DocGroupID != null)
                {
                    item.DocGroupID = string.Join(",", item.DocGroupID.Split(',')
                                                                      .Select(x => x.Trim())
                                                                      .Where(x => !string.IsNullOrEmpty(x)));
                }

                // Phân tách danh sách mã con và danh sách tài liệu mới
                var newListCon = ListItem2(item.ItemID2);
                var newListDoc = ListItem2(item.DocGroupID);

                // 1. Kiểm tra chồng lấn (Root, Child, Doc)
                var existingLinks = db.ItemSimilars.Where(x => x.ItemID1.Trim() == item.ItemID1 && x.TypeS.Trim() == item.TypeS && x.ApproveBy == null).ToList();
                // Chúng ta cũng nên kiểm tra cả những cái đã duyệt
                var approvedLinks = db.ItemSimilars.Where(x => x.ItemID1.Trim() == item.ItemID1 && x.TypeS.Trim() == item.TypeS && x.Status == true).ToList();
                
                var allRelevantLinks = existingLinks.Concat(approvedLinks).ToList();

                foreach (var ex in allRelevantLinks)
                {
                    var exListCon = ListItem2(ex.ItemID2);
                    // Nếu có mã con nào trùng lấn
                    var intersectCon = newListCon.Intersect(exListCon).ToList();
                    if (intersectCon.Any())
                    {
                        var exListDoc = ListItem2(ex.DocGroupID);
                        // Kiểm tra chồng lấn tài liệu
                        var intersectDoc = newListDoc.Intersect(exListDoc).ToList();
                        
                        // Trường hợp đặc biệt: Một bên chọn "Tất cả" (Giả sử nếu DocGroupID rỗng hoặc có logic check All)
                        // Ở đây ta so sánh trực tiếp các ID tài liệu
                        if (intersectDoc.Any())
                        {
                            return "0:Lỗi: Mã con (" + string.Join(",", intersectCon) + ") đã được liên kết với tài liệu (" + string.Join(",", intersectDoc) + ") trong một yêu cầu khác.";
                        }
                    }
                }

                // 2. Cảnh báo nếu mã gốc đã được chọn làm mã gốc trong một liên kết khác (đã duyệt)
                var isRoot = db.ItemSimilars.Any(x => x.ItemID1.Trim() == item.ItemID1 && x.Status == true);
                string msg = "1:Lưu thành công";
                if (isRoot) msg = "2:Cảnh báo: Mã " + item.ItemID1 + " đã từng được chọn làm mã gốc trong một liên kết khác. Bạn có muốn tiếp tục?";

                item.Status = false;
                item.ApproveBy = null;
                db.ItemSimilars.Add(item);
                db.SaveChanges();
                return msg;
            }
            catch { return "0:Lưu thất bại"; }
        }
        public ItemSimilar GetItemMain(string itemID)
        {
            var itemSimilar = new ItemSimilarDao();
            var model = itemSimilar.GetAll().FirstOrDefault(x => (itemSimilar.ListItem2(x.ItemID2).Contains(itemID) || x.ItemID1 == itemID));
            if(model == null) return null;
            var itemMain = itemSimilar.GetAll().FirstOrDefault(x => x.ItemID1 == model.ItemID1 );
            return itemMain;
        }
        public ItemSimilar ViewDetail(long id)
        {
            try
            {
                return db.ItemSimilars.Find(id);
            }
            catch { return null; }
        }
        public ItemSimilar ViewDetail(string itemID1, string itemID2, string typeS)
        {
            try
            {
                return db.ItemSimilars.FirstOrDefault(x => x.ItemID1 == itemID1 && x.ItemID2 == itemID2 && x.TypeS == typeS);
            }
            catch { return null; }
        }      
        public bool Update(ItemSimilar item)
        {
            try
            {
                // Chuẩn hóa và loại bỏ khoảng trắng dư thừa trước khi lưu
                item.ItemID1 = item.ItemID1?.Trim();
                item.TypeS = item.TypeS?.Trim();
                if (item.ItemID2 != null)
                {
                    item.ItemID2 = string.Join(",", item.ItemID2.Split(',')
                                                                .Select(x => x.Trim())
                                                                .Where(x => !string.IsNullOrEmpty(x)));
                }
                if (item.DocGroupID != null)
                {
                    item.DocGroupID = string.Join(",", item.DocGroupID.Split(',')
                                                                      .Select(x => x.Trim())
                                                                      .Where(x => !string.IsNullOrEmpty(x)));
                }

                var cate = db.ItemSimilars.Find(item.ID);
                if(cate.ApproveBy != null) return false;
                cate.DocGroupID = item.DocGroupID;
                cate.ItemID1 = item.ItemID1;
                cate.ItemID2 = item.ItemID2;
                cate.TypeS = item.TypeS;
                cate.Status = false;
                cate.ApproveBy = null;
                cate.ApproveDate = null;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        } 
        public bool Cancel(long id)
        {
            try
            {
                var cate = db.ItemSimilars.Find(id);
                db.ItemSimilars.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Approve(long id, string username)
        {
            try
            {
                var cate = db.ItemSimilars.Find(id);
                cate.Status = true;
                cate.ApproveBy = username;
                cate.ApproveDate = DateTime.Now;
              
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Reject(long id, string username)
        {
            try
            {
                var cate = db.ItemSimilars.Find(id);
                cate.Status = false;
                cate.ApproveBy = username;
                cate.ApproveDate = DateTime.Now;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public ItemSimilar GetItemSimilar(string item)
        {
            if (string.IsNullOrEmpty(item)) return null;
            string search = item.Trim();
            return GetAll().FirstOrDefault(x => ListItem2(x.ItemID2).Contains(search));
        }
        public List<ItemSimilar> GetGroups(string item)
        {
            if (string.IsNullOrEmpty(item)) return new List<ItemSimilar>();
            string search = item.Trim();
            return GetAll().Where(x => ListItem2(x.ItemID2).Contains(search)).ToList();
        }
        public ItemSimilar GetGroup(string item)
        {
            if (string.IsNullOrEmpty(item)) return null;
            string search = item.Trim();
            return GetAll().FirstOrDefault(x => ListItem2(x.ItemID2).Contains(search));
        }
        public IEnumerable<ItemSimilarPending> ListAllPending(string searching, int page, int pageSize)
        {
            // Sử dụng AsNoTracking() và Server-side Filtering, Paging
            var query = from i in db.ItemSimilars.AsNoTracking()
                        join u in db.Users.AsNoTracking() on i.ModifyBy equals u.Username
                        join p in db.Personals.AsNoTracking() on u.CodeID equals p.ID
                        join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID
                        where i.TypeS == "DocumentCore" && i.ApproveBy == null
                        orderby i.ModifyDate descending // Sắp xếp yêu cầu mới nhất lên đầu
                        select new ItemSimilarPending
                        {
                            ID = i.ID,
                            ApproveBy = i.ApproveBy,
                            ApproveDate = i.ApproveDate,
                            ModifyByName = p.Name,
                            ModifyBy = i.ModifyBy,
                            ModifyDate = i.ModifyDate,
                            ModifyByImage = p.Image,
                            ItemID1 = i.ItemID1,
                            ItemID2 = i.ItemID2,
                            TypeS = i.TypeS,
                            Status = i.Status,
                            ModifyByGroup = pg.Name
                        };
            
            if (!string.IsNullOrEmpty(searching))
            {
                query = query.Where(x => x.ItemID1.Contains(searching) || x.ItemID2.Contains(searching) || x.ModifyByGroup.Contains(searching) || x.ModifyByName.Contains(searching));
            }
            
            return query.ToPagedList(page, pageSize);
        }
        public IEnumerable<ItemSimilarApprove> ListItemNoneApprove(string searching, int page , int pageSize)
        {
            // Sử dụng AsNoTracking() và Server-side Filtering, Paging để tránh quá tải bộ nhớ
            var query = from d in db.ItemSimilars.AsNoTracking()
                         where d.Status == false && d.TypeS == "DocumentCore"
                         orderby d.ModifyDate descending // Sắp xếp yêu cầu mới nhất lên đầu
                         select new ItemSimilarApprove
                         {
                             ID = d.ID,
                             ItemID1 = d.ItemID1,
                             ItemID2 = d.ItemID2,
                             TypeS = d.TypeS,
                             ModifyBy = d.ModifyBy,
                             ModifyDate = d.ModifyDate,
                             Status = d.Status,
                         };
            if(!string.IsNullOrEmpty(searching))
            {
                query = query.Where(x=>x.ItemID1.Contains(searching) || x.ItemID2.Contains(searching));
            }
            return query.ToPagedList(page, pageSize);
        }
        public IEnumerable<ItemSimilarList> ListNameWithType2(string type2)
        {
            var model = (from a in db.Items
                         where a.Status == true && (a.Type2 == type2)
                         select new ItemSimilarList
                         {
                             ID2 = a.ID2,
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name,
                         });
            return model.ToList();
        }
        public IEnumerable<ItemSimilarIndex> ViewListPage(string searchString,string types, int page, int pageSize )
        {
            // Sử dụng AsNoTracking() tối ưu hóa đọc dữ liệu
            var model = (from a in db.ItemSimilars.AsNoTracking()
                          join a1 in db.Items.AsNoTracking()
                              on a.ItemID1 equals a1.ID
                         where a.Status == true
                          orderby a.ModifyDate descending
                          select new ItemSimilarIndex
                          {
                              ID = a.ID, 
                              ItemID1 = a.ItemID1,
                              ItemID2 = a.ItemID2,
                              ItemName1 = a1.Name +" "+ a1.ID2+" "+ a1.Name2,
                              ItemName2 = "",
                              ModifyBy = a.ModifyBy,
                              ModifyDate = a.ModifyDate,
                              TypeS = a.TypeS,
                          });
            if (!string.IsNullOrEmpty(types))
            {
                model = model.Where(x => x.TypeS == types);
            }
            if (!string.IsNullOrEmpty(searchString))
            {               
               model = model.Where(x => x.ItemID1.Contains(searchString) || x.ItemID2.Contains(searchString) || x.ItemName1.Contains(searchString) || x.ItemName2.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }

        public IEnumerable<ItemSimilarPending> ListMyRequests(string username, string searching, int page, int pageSize)
        {
            // Sử dụng AsNoTracking() và Server-side Filtering để tránh quá tải bộ nhớ
            var query = from i in db.ItemSimilars.AsNoTracking()
                        join u in db.Users.AsNoTracking() on i.ModifyBy equals u.Username
                        join p in db.Personals.AsNoTracking() on u.CodeID equals p.ID
                        join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID
                        where i.TypeS == "DocumentCore" && i.ModifyBy == username
                        orderby i.ModifyDate descending // Sắp xếp yêu cầu mới nhất lên đầu
                        select new ItemSimilarPending
                        {
                            ID = i.ID,
                            ApproveBy = i.ApproveBy,
                            ApproveDate = i.ApproveDate,
                            ModifyByName = p.Name,
                            ModifyBy = i.ModifyBy,
                            ModifyDate = i.ModifyDate,
                            ModifyByImage = p.Image,
                            ItemID1 = i.ItemID1,
                            ItemID2 = i.ItemID2,
                            TypeS = i.TypeS,
                            Status = i.Status,
                            ModifyByGroup = pg.Name
                        };

            if (!string.IsNullOrEmpty(searching))
            {
                query = query.Where(x => x.ItemID1.Contains(searching) || x.ItemID2.Contains(searching));
            }
            return query.ToPagedList(page, pageSize);
        }

        /// <summary>
        /// Tìm kiếm sản phẩm động với phân trang, no-tracking và server-side filtering
        /// </summary>
        public IEnumerable<Dropdownlist2> SearchItems(string searchTerm, int page, int pageSize, out int totalCount)
        {
            var groupIds = new List<string>
                {
                    "T13","V08","TGA","T01","T02","T03","T04","T05","T09","T10",
                    "T14","T15","N09","N10","N99","T07","T11"
                };

            // Tối ưu hóa đọc dữ liệu (No-Tracking) và Lọc phía Server (Server-side Filtering)
            var query = from a in db.Items.AsNoTracking()
                        join g in db.ItemGroups.AsNoTracking() on a.Type2 equals g.ID
                        where a.Status == true
                              && a.Type != "D"
                              && groupIds.Contains(g.ID)
                        select new { a, g };

            if (!string.IsNullOrEmpty(searchTerm))
            {
                string searchLower = searchTerm.ToLower();
                query = query.Where(x => x.a.ID.ToLower().Contains(searchLower) 
                                      || (x.a.Name != null && x.a.Name.ToLower().Contains(searchLower))
                                      || (x.a.ID2 != null && x.a.ID2.ToLower().Contains(searchLower))
                                      || (x.a.Name2 != null && x.a.Name2.ToLower().Contains(searchLower)));
            }

            totalCount = query.Count();

            // Phân trang (Paging) và Chỉ lấy đủ (Projection)
            var items = query.OrderBy(x => x.a.ID)
                             .Skip((page - 1) * pageSize)
                             .Take(pageSize)
                             .Select(x => new Dropdownlist2
                             {
                                 ID = x.a.ID,
                                 Name = x.a.ID + "-" + x.a.Name + "#" + x.g.Name + "(" + x.a.ID2 + " " + x.a.Name2 + ")"
                             })
                             .ToList();

            return items;
        }

        /// <summary>
        /// Lấy chi tiết các sản phẩm đang được liên kết phục vụ trang Edit
        /// </summary>
        public IEnumerable<Dropdownlist2> GetItemsByIDs(List<string> ids)
        {
            if (ids == null || !ids.Any())
            {
                return new List<Dropdownlist2>();
            }

            var groupIds = new List<string>
                {
                    "T13","V08","TGA","T01","T02","T03","T04","T05","T09","T10",
                    "T14","T15","N09","N10","N99","T07","T11"
                };

            // Tối ưu hóa đọc dữ liệu (No-Tracking) và Lọc phía Server (Server-side Filtering)
            var items = (from a in db.Items.AsNoTracking()
                         join g in db.ItemGroups.AsNoTracking() on a.Type2 equals g.ID
                         where a.Status == true
                               && a.Type != "D"
                               && groupIds.Contains(g.ID)
                               && ids.Contains(a.ID)
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.ID + "-" + a.Name + "#" + g.Name + "(" + a.ID2 + " " + a.Name2 + ")"
                         })
                         .ToList();

            return items;
        }
    }
}

