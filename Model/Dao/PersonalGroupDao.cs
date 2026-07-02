using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using Org.BouncyCastle.Bcpg;


namespace Model.Dao
{
    public class PersonalGroupDao
    {
        DataAccess db = null;
        public PersonalGroupDao()
        {
            db = new DataAccess();
        }
        public bool CheckNVinBP(long idGroupPer, string listIDGroup)
        {
            bool checkBPcon = false;
            try
            {
                List<long> tempIDs = listIDGroup.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries) // Tách và loại bỏ entries rỗng ngay lập tức
                                         .Select(s => {
                                             long parsedValue;
                                             return long.TryParse(s.Trim(), out parsedValue) ? parsedValue : (long?)null; // Trả về long? (nullable long)
                                         })
                                         .Where(val => val.HasValue) // Lọc bỏ các giá trị null
                                         .Select(val => val.Value) // Lấy giá trị thực từ nullable long
                                         .ToList();
                List<long> listID = db.PersonalGroups.Where(pg => tempIDs.Contains(pg.ID) || (pg.ParentID.HasValue && tempIDs.Contains(pg.ParentID.Value)))
                                           .SelectMany(pg => new long?[] { pg.ID }) // Tạo một tập hợp các ID và ParentID (có thể null)
                                           .Where(val => val.HasValue) // Lọc bỏ các giá trị null
                                           .Select(val => val.Value) // Lấy giá trị thực từ nullable long
                                           .Distinct() // Lấy các giá trị duy nhất
                                           .ToList();
                checkBPcon = listID.Contains(idGroupPer);
            }
            catch { }
            return checkBPcon;
        }
        public List<PersonalGroup> ListAll()
        {
            return db.PersonalGroups.Where(x => x.Name != "delete" && x.Name != "Chọn Nhóm" && x.ParentID == null).ToList();
        }
        public List<PersonalGroup> ListAll2()
        {
            return db.PersonalGroups.Where(x => x.Name != "delete" && x.Name != "Chọn Nhóm" ).ToList();
        }
        public PersonalGroup ViewDetail(long id)
        {
            return db.PersonalGroups.Find(id);
        }
        public PersonalGroup GroupUser(string user)
        {
            return (from u in db.Users
                         join p in db.Personals on u.CodeID equals p.ID
                         join g in db.PersonalGroups on p.GroupID equals g.ID
                         where u.Username == user
                         select g ).FirstOrDefault();
        }
        public string GetBPCha(long id)
        {
            var pid = db.PersonalGroups.Find(id).ParentID;
            if (pid != null && pid != 9999)
            {
                return db.PersonalGroups.Find(pid).Name;
            }
            else
            {
                return db.PersonalGroups.Find(id).Name;
            }
        }
        public List<string> GetAllPersonal(List<string> listId)
        {
            var groups = db.PersonalGroups.Where(x=> listId.Contains(x.ID.ToString())).Select(x=>x.ID).ToList();
            var groupParents = db.PersonalGroups.Where(x=>groups.Contains(x.ParentID.Value)).Select(x=>x.ID).ToList();
            groupParents.AddRange(groups);
            var users = db.Personals.Where(x => groupParents.Contains(x.GroupID) && x.Status ).Select(x => x.ID).ToList();
            return users;
        }   
        public List<User> GetAllSep2(List<string> listId)
        {
            var groups = db.PersonalGroups.Where(x => listId.Contains(x.ID.ToString())).Select(x => x.Sep2).ToList();
            var users = db.Users.Where(x => groups.Contains(x.CodeID) && x.Status).ToList();
            return users;
        }
        public List<Dropdownlist2> ListCostCenter(string manv)
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep1 == manv || a.Sep2 == manv || a.Sep3 == manv || a.Sep4 == manv 
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.CostID,
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListMyBP(string manv)
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep1 == manv || a.Sep2 == manv || a.Sep3 == manv || a.Sep4 == manv || a.QL1 == manv || a.QL2 == manv || a.QL3 == manv || a.QL4 == manv || a.QL5 == manv
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllCostCenter()
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep4 != null && a.Sep4 != ""
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.CostID,
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListCostCenter2(string manv)
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep1 == manv || a.Sep2 == manv || a.Sep3 == manv || a.Sep4 == manv
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.CostID + "," + a.ChildrenID,
                             Name = a.Name,
                         });

            return model.ToList();
        }
        //thay đổi
        public List<Dropdownlist2> ListAllBP()
        {
            var model = (from a in db.PersonalGroups
                         where a.ParentID == null
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllBP1()
        {
            var model = (from a in db.PersonalGroups
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name + " ( " + (a.ParentID == null ? "BP" : "Nhóm") + " ) "
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> GetListSep2()
        {
            var model = (from a in db.PersonalGroups
                         join b in db.Personals
                           on a.Sep2 equals b.ID
                         orderby a.Sep2
                         select new Dropdownlist2
                         {
                             ID = a.Sep2,
                             Name = b.Name,
                         }).Distinct();

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllBPPrimary()
        {
            var model = (from a in db.PersonalGroups
                         where a.Name != "chưa cập nhật" && a.ParentID == null
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllCostCenter2()
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep4 != null && a.Sep4 != ""
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.CostID+","+a.ChildrenID,
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListAllGroup()
        {
            var model = (from a in db.PersonalGroups
                         where a.ParentID == null
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListName()
        {
            var model = (from a in db.PersonalGroups
                         where a.Sep4 != null && a.Sep4 != ""
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name,
                         });

            return model.ToList();
        }
        public Dropdownlist2 CostCenter2(string manv)
        {
            var item = new Dropdownlist2();
            var temp = new PersonalDao().ViewDetail(manv).GroupID;
            item.ID = new PersonalGroupDao().ViewDetail(temp).CostID + "," + new PersonalGroupDao().ViewDetail(temp).ChildrenID;
            item.Name = new PersonalGroupDao().ViewDetail(temp).Name;
            return item;
        }
        public Dropdownlist2 CostCenter(string manv)
        {
            var item = new Dropdownlist2();
            var temp= new PersonalDao().ViewDetail(manv).GroupID;
            item.ID = new PersonalGroupDao().ViewDetail(temp).CostID;
            item.Name = new PersonalGroupDao().ViewDetail(temp).Name;
            return item;
        }
        public List<PersonaGroupView1> ListView1()
        {
            var model = (from a in db.PersonalGroups
                         join b in db.Personals
                             on a.Sep2 equals b.ID
                          where a.ParentID == null
                         orderby a.Name
                         select new PersonaGroupView1
                         {
                             ID = a.ID,
                             DepName=a.Name,
                             Email=b.Email,
                             Image=b.Image,
                             PerID=a.Sep2,
                             PerName=b.Name,
                             //Phone=b.Phone,
                         });

            return model.ToList();
        }
        public bool UpdateQL12(long id, string ql1, string ql2)
        {
            try
            {
                var item = db.PersonalGroups.Find(id);
                item.QL1 = ql1;
                item.QL2 = ql2;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public List<PerGroup1> ListQL12()
        {
            var model = (from a in db.PersonalGroups                         
                         orderby a.Name
                         select new PerGroup1
                         {
                             ID = a.ID,
                             Name = a.Name,
                             QL1=a.QL1,
                             QL2=a.QL2,
                         });

            return model.ToList();
        }

        /// <summary>
        /// Lấy danh sách bộ phận cho dropdown select
        /// </summary>
        public List<Dropdownlist2> ListPersonalGroupsDropdown()
        {
            return db.PersonalGroups
                .AsNoTracking()
                .Where(x => x.Name != "delete" && x.Name != "Chọn Nhóm")
                .OrderBy(x => x.Name)
                .Select(x => new Dropdownlist2
                {
                    ID = x.ID.ToString(),
                    Name = x.Name
                })
                .ToList();
        }

        /// <summary>
        /// Ánh xạ ID bộ phận thành tên hiển thị
        /// </summary>
        public Dictionary<string, string> GetDeptNamesMapping(List<string> deptIds)
        {
            if (deptIds == null || !deptIds.Any())
            {
                return new Dictionary<string, string>();
            }

            var ids = new List<long>();
            foreach (var idStr in deptIds)
            {
                if (long.TryParse(idStr, out long val))
                {
                    ids.Add(val);
                }
            }

            var list = db.PersonalGroups
                .AsNoTracking()
                .Where(x => ids.Contains(x.ID))
                .Select(x => new { x.ID, x.Name })
                .ToList();

            return list.ToDictionary(x => x.ID.ToString(), x => x.Name);
        }

        /// <summary>
        /// Lấy tên nhóm/bộ phận theo ID
        /// </summary>
        public string GetGroupName(long? id)
        {
            if (!id.HasValue)
            {
                return string.Empty;
            }

            var name = db.PersonalGroups
                .AsNoTracking()
                .Where(x => x.ID == id.Value)
                .Select(x => x.Name)
                .FirstOrDefault();

            return name ?? string.Empty;
        }

        /// <summary>
        /// Lấy thông tin người phê duyệt cấp 2 (Sep2) của bộ phận (theo ID hoặc tên bộ phận)
        /// </summary>
        public object GetSep2ByDept(string deptName)
        {
            if (string.IsNullOrEmpty(deptName))
            {
                return new { status = false };
            }

            if (long.TryParse(deptName, out long deptId))
            {
                var resultById = (from pg in db.PersonalGroups.AsNoTracking()
                                  join p in db.Personals.AsNoTracking() on pg.Sep2 equals p.ID
                                  where pg.ID == deptId
                                  select new
                                  {
                                      status = true,
                                      id = p.ID,
                                      name = p.Name
                                  }).FirstOrDefault();
                if (resultById != null)
                {
                    return resultById;
                }
            }

            var resultByName = (from pg in db.PersonalGroups.AsNoTracking()
                                join p in db.Personals.AsNoTracking() on pg.Sep2 equals p.ID
                                where pg.Name == deptName
                                select new
                                {
                                    status = true,
                                    id = p.ID,
                                    name = p.Name
                                }).FirstOrDefault();

            return resultByName ?? (object)new { status = false };
        }
    }
}
