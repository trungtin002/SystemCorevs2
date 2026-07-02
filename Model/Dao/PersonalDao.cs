using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Entity;
using Model.EF;
using Model.View;
using PagedList;

using System.Data.Entity.Core.Objects;
using System.Net.Http.Headers;

namespace Model.Dao
{
    public class PersonalDao
    {
        DataAccess db = null;
        public PersonalDao()
        {
            db = new DataAccess();
        }
        public Personal ViewDetail(string id)
        {
            return db.Personals.Find(id);
        }
        public List<Personal> ListByGroup(long groupID)
        {
            try
            {
                return db.Personals.Where(x => x.GroupID == groupID && x.Status == true).ToList();
            }
            catch (Exception ex) { return null; }
  
        }
        public List<Personal> ListAll()
        {
            return db.Personals.ToList();
        }
        public IEnumerable<Personal> ListAlla()
        {
            return db.Personals.ToList();
        }
        public string GetFullName(string id)
        {
            try { return db.Personals.Find(id).Name; }
            catch { return ""; }
        }

        public List<PerNangSuat01> GetListBase(long idgroup)
        {
            var model = (from a in db.Personals
                         where a.GroupID == idgroup && a.Status == true
                         select new PerNangSuat01
                         {
                             ID = a.ID,
                             Name = a.Name,
                             Img = a.Image,
                             SumTime1 = 0,
                             SumTime2 = 0,
                         });
            return model.ToList();
        }
      
        public Personal10 InfoCard(string id)
        {
            var model = (from a in db.Personals
                         join b in db.Positions
                             on a.IDPosition equals b.ID
                         where a.ID == id
                         select new Personal10
                         {
                             ID = a.ID,
                             Name = a.Name,
                             Image = a.Image,
                             Position = b.Name,
                             DepID = a.GroupID,
                         });
            return model.FirstOrDefault();

        }
        public string Insert(Personal entity, string user)
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            entity.Status = true;
            db.Personals.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public bool Update(Personal entity, string user)
        {
            try
            {
                if (entity.Name != "" && entity.StartDate != null)
                {
                    var item = db.Personals.Find(entity.ID);
                    item.AcademicLevel = entity.AcademicLevel;
                    item.Address = entity.Address;
                    item.BHXHCloseDate = entity.BHXHCloseDate;
                    item.BHXHCode = entity.BHXHCode;
                    item.BHXHReceiveDate = entity.BHXHReceiveDate;
                    item.BHXHReturnDate = entity.BHXHReturnDate;
                    item.Birthday = entity.Birthday;
                    item.City = entity.City;
                    item.CMNDCode = entity.CMNDCode;
                    item.CMNDDate = entity.CMNDDate;
                    item.CMNDPlace = entity.CMNDPlace;
                    item.CMNDCode2 = entity.CMNDCode2;
                    item.CMNDDate2 = entity.CMNDDate2;
                    item.CMNDPlace2 = entity.CMNDPlace2;
                    item.EndTryDate = entity.EndTryDate;
                    item.GroupID = entity.GroupID;
                    item.ModifyBy = user;
                    item.GroupID2 = entity.GroupID2;
                    item.ModifyDate = DateTime.Now;
                    item.Name = entity.Name;
                    item.Nation = entity.Nation;
                    item.Note = entity.Note;
                    item.Phone = entity.Phone;
                    item.Position = entity.Position;
                    item.Presenter = entity.Presenter;
                    item.Sex = entity.Sex;
                    item.StartDate = entity.StartDate;
                    item.Tag = entity.Tag;
                    item.Specialize = entity.Specialize;
                    item.InfoHotline = entity.InfoHotline;
                    item.IDPosition = entity.IDPosition;
                    item.IDRecuiment = entity.IDRecuiment;
                    item.TaxCode = entity.TaxCode;
                    item.Image = entity.Image;
                    item.BreakMode = entity.BreakMode;
                    item.Factory = entity.Factory;
                    item.OnlyYear = entity.OnlyYear;
                    item.Email = entity.Email;
                    item.Address2 = entity.Address2;
                    item.Type = entity.Type;
                    item.Type2 = entity.Type2;
                    item.Type3 = entity.Type3;
                    item.Warning = entity.Warning;
                    item.WarningNote = entity.WarningNote;
                    if (user == "admin")
                    {
                        item.ID = entity.ID;
                    }
                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool ChangeStatus(string id, string lydo, DateTime ngaynghi)
        {
            try
            {
                var item = db.Personals.Find(id);
                item.Status = false;
                item.EndDate = ngaynghi;
                item.ReasonQuit = item.ReasonQuit + " " + lydo;
                item.Tag = null;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public void UpdateTranfer(string id, long groupid, long posid)
        {
            try
            {
                var item = db.Personals.Find(id);
                item.GroupID = groupid;
                item.IDPosition = posid;
                db.SaveChanges();
            }
            catch { }

        }
        public void UpdateType2(string id, string type2, string username)
        {
            try
            {
                var item = db.Personals.Find(id);
                item.HistoryUpdate = item.HistoryUpdate + ", " + DateTime.Today + ":" + username + ": updated Type2=" + item.Type2 + "=>" + type2;
                item.Type2 = type2;
                db.SaveChanges();

            }
            catch
            { }

        }
        public bool Restore(string id)
        {
            try
            {
                var item = db.Personals.Find(id);
                item.Status = true;
                item.EndDate = null;
                item.ReasonQuit = item.ReasonQuit + " ; khôi phục lại ngày :" + DateTime.Now + " .";
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public IEnumerable<Personal> ListUsers(List<string> users)
        {
            return db.Personals.Where(x => users.Contains(x.ID)).ToList();
        }
        public IEnumerable<Personal1> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         join c in db.Positions
                             on a.IDPosition equals c.ID
                         orderby a.StartDate descending

                         select new Personal1
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             Status = a.Status,
                             Position = c.Name,
                             CMND = a.CMNDCode,
                             IDRecuiment = a.IDRecuiment,
                             StartDate = a.StartDate,
                             Type = a.Type2,
                             Warning = a.Warning,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.CMND.Contains(searchString) || x.GroupName.Contains(searchString) || x.ID.Contains(searchString));
            }

            return model.ToPagedList(page, pageSize);
        }
        public Personal9 BaseInfo1(string perID)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         where a.ID == perID
                         select new Personal9
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             Status = a.Status,
                         });

            return model.FirstOrDefault();
        }
        public PerProfile GetProfile(Personal per)
        {
            var nhanvien = new PerProfile();
            nhanvien.BHXHCode = per.BHXHCode;
            nhanvien.Birthday = per.Birthday.Value.ToString("dd/MM/yyyy");
            nhanvien.CMND = per.CMNDCode;
            nhanvien.GroupID2 = per.GroupID2;
            nhanvien.MaNV = per.ID;
            nhanvien.Name = per.Name;  
            nhanvien.Specialize = per.Specialize;
            nhanvien.StartDate = per.StartDate.Value.ToString("dd/MM/yyyy");
            nhanvien.TaxCode = per.TaxCode;
            nhanvien.AllowedYear = per.AllowedYear;
            nhanvien.Image = per.Image;
            return nhanvien;

        }
        public IEnumerable<Personal2> BirthDay(int month)
        {

            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         where a.Status == true && a.Birthday.Value.Month == month
                         orderby a.ID descending
                         select new Personal2
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             BirthDay = a.Birthday,
                             Position = a.Position,
                             StartDate = a.StartDate,
                         });
            return model.ToList();

        }
        public IEnumerable<Personal3> HumanResource1(int month, int year)
        {
            if (month != 0)
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                                  on a.IDPosition equals c.ID
                             where (a.Status == true && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year)) || (a.Status == false && ((a.EndDate.Value.Month >= month && a.EndDate.Value.Year == year) || a.EndDate.Value.Year > year) && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year))
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                                 EndTryDate = a.EndTryDate,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                                  on a.IDPosition equals c.ID
                             where a.Status == true && a.StartDate.Value.Year == year
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                                 EndTryDate = a.EndTryDate,
                             });
                return model.ToList();
            }
        }
        public IEnumerable<Personal3> HumanResource2(int month, int year)
        {
            if (month != 0)
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                             on a.IDPosition equals c.ID
                             where a.StartDate.Value.Month == month && a.StartDate.Value.Year == year
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                             on a.IDPosition equals c.ID
                             where a.StartDate.Value.Year == year
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                             });
                return model.ToList();
            }
        }
        public IEnumerable<Personal3> HumanResource3(int month, int year)
        {
            if (month != 0)
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                             on a.IDPosition equals c.ID
                             where a.Status == false && a.EndDate.Value.Month == month && a.EndDate.Value.Year == year
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Personals
                             join b in db.PersonalGroups
                                 on a.GroupID equals b.ID
                             join c in db.Positions
                             on a.IDPosition equals c.ID
                             where a.Status == false && a.EndDate.Value.Year == year
                             orderby a.StartDate
                             select new Personal3
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                                 GroupName = b.Name,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                                 Position = c.Name,
                                 GroupID2 = a.GroupID2,
                             });
                return model.ToList();
            }
        }
       
        public IEnumerable<Personal3> AcademicLevel99()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         where a.Status == true && a.AcademicLevel == 99
                         orderby a.ID descending
                         select new Personal3
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             StartDate = a.StartDate,
                             EndDate = a.EndDate,
                             Position = a.Position,
                         });
            return model.ToList();
        }
        public IEnumerable<Personal3> GroupID299()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         where a.Status == true && a.GroupID2 == "99"
                         orderby a.ID descending
                         select new Personal3
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             StartDate = a.StartDate,
                             EndDate = a.EndDate,
                             Position = a.Position,
                         });
            return model.ToList();
        }
        public IEnumerable<Personal3> GroupID99()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         where a.Status == true && a.GroupID == 99
                         orderby a.ID descending
                         select new Personal3
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             StartDate = a.StartDate,
                             EndDate = a.EndDate,
                             Position = a.Position,
                         });
            return model.ToList();
        }
       
       
       
        public int CountNVnhanviec(long perGroup, int month, int year)
        {
            int count = 0;
            try
            {
                count = db.Personals.Where(x => x.GroupID == perGroup && x.StartDate.Value.Month == month && x.StartDate.Value.Year == year).Count();
            }
            catch { }
            return count;
        }
        public int CountNVnghinviec(long perGroup, int month, int year)
        {
            int count = 0;
            try
            {
                count = db.Personals.Where(x => x.GroupID == perGroup && x.EndDate.Value.Month == month && x.EndDate.Value.Year == year).Count();
            }
            catch { }
            return count;
        }
       
        public int CountNVdauky(long perGroup, int month, int year)
        {
            int count = 0;
            try
            {
                DateTime dauthang = Convert.ToDateTime(year + "/" + month + "/1");
                count = db.Personals.Where(x => x.GroupID == perGroup && x.StartDate < dauthang && (x.Status == true || x.EndDate >= dauthang)).Count();
            }
            catch { }
            return count;
        }
        public int CountNVcuoiky(long perGroup, int month, int year)
        {
            int count = 0;
            try
            {
                DateTime cuoithang = Convert.ToDateTime(year + "/" + month + "/1").AddMonths(1);
                count = db.Personals.Where(x => x.GroupID == perGroup && x.StartDate < cuoithang && (x.Status == true || x.EndDate > cuoithang)).Count();
            }
            catch { }
            return count;
        }
        public int CountNVGroup(long depid)
        {
            int count = 0;
            var list = db.PersonalGroups.Where(x => x.ID == depid || x.ParentID == depid).ToList();

            foreach (var item in list)
            {
                var temp = db.Personals.Where(x => x.Status == true && x.GroupID == item.ID).Count();
                count = count + temp;
            }

            return count;
        }
        public int SumOnline()
        {
            return db.Personals.Where(x => x.Status == true).Count();
        }
        public int SumOnline(int month, int year)
        {
            try
            {
                var model = (from a in db.Personals
                             where (a.Status == true && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year)) || (a.Status == false && ((a.EndDate.Value.Month >= month && a.EndDate.Value.Year == year) || a.EndDate.Value.Year > year) && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year))
                             select new Dropdownlist2
                             {
                                 ID = a.ID,
                             });
                return model.Count();
            }
            catch { return 0; }
        }
        public List<Dropdownlist2> ListInGroup(long idg)
        {
            try
            {
                var model = (from a in db.Personals
                             where a.Status == true && a.GroupID == idg
                             select new Dropdownlist2
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                             });
                return model.ToList();
            }
            catch { return null; }
        }
        public List<Dropdownlist2> ListInGroup2(long idg)
        {
            try
            {
                DateTime homnay = DateTime.Today.AddDays(-60);
                var model = (from a in db.Personals
                             where a.GroupID == idg && (a.Status == true || a.EndDate.Value > homnay)
                             select new Dropdownlist2
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                             });
                return model.ToList();
            }
            catch { return null; }
        }
        public int HumanResource1C(int month, int year)
        {
            var count = db.Personals.Where(x => x.Status == true && ((x.StartDate.Value.Month < month && x.StartDate.Value.Year == year) || x.StartDate.Value.Year < year)).Count();
            return count;
        }
        public int HumanResource2C(int month, int year)
        {
            var count = db.Personals.Where(x => x.StartDate.Value.Month == month && x.StartDate.Value.Year == year).Count();
            return count;
        }
        public int HumanResource3C(int month, int year)
        {
            var count = db.Personals.Where(x => x.Status == false && x.EndDate.Value.Month == month && x.EndDate.Value.Year == year).Count();
            return count;
        }
        public IEnumerable<PersonalAll> ExportInputData()
        {

            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         join c in db.Positions
                         on a.IDPosition equals c.ID
                         join d in db.AcademicLevels
                         on a.AcademicLevel equals d.ID
                         join e in db.Citys
                         on a.CMNDPlace equals e.ID
                         join f in db.Citys
                         on a.City equals f.ID
                         orderby a.StartDate
                         select new PersonalAll
                         {
                             ID = a.ID,
                             IDBoPhan = a.GroupID,
                             BoPhan = b.Name,
                             ChucVu = c.Name,
                             DiaChi = a.Address,
                             DienThoai = a.Phone,
                             GioiTinh = a.Sex,
                             HoTen = a.Name,
                             NgayChinhThuc = a.EndTryDate,
                             NgaySinh = a.Birthday,
                             NgayVaoLam = a.StartDate,
                             NhomPL = a.GroupID2,
                             SoBHXH = a.BHXHCode,
                             SoCMND = a.CMNDCode,
                             TrinhDo = d.Name,
                             NgayCap = a.CMNDDate,
                             NoiCap = e.Name,
                             MaSoThue = a.TaxCode,
                             TinhTrang = a.Status,
                             NgayNghiViec = a.EndDate,
                             NghiCheDo = a.BreakMode,
                             OnlyYear = a.OnlyYear,
                             DiaChi2 = a.Address2,
                             LyDoNghi = a.ReasonQuit,
                             Tag = a.Tag,
                             Nation = a.Nation,
                             Presenter = a.Presenter,
                             CreateBy = a.CreateBy,
                             ModifyBy = a.ModifyBy,
                             Specialize = a.Specialize,
                             Hotline = a.InfoHotline,
                             IDRecuiment = a.IDRecuiment,
                             NoiSinh = f.Name,
                             Factory = a.Factory,
                             Email = a.Email,
                             GTTT = a.Type,
                             LoaiNV = a.Type3,
                         });
            return model.ToList();

        }
        public List<Personal2> ListUserOnline()
        {

            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         where a.Status == true
                         orderby a.GroupID
                         select new Personal2
                         {
                             ID = a.ID,
                             Name = a.Name ,
                             StartDate = a.StartDate,
                             GroupName = b.Name,
                             BirthDay = null,
                             Position = null,
                             DepID = b.ParentID ?? b.ID
                         });

            return model.ToList();

        }
        public IEnumerable<Personal7> ReportLeave(int year)
        {
            var model = (from a in db.Personals
                         where a.Status == false && a.EndDate.Value.Year == year
                         orderby a.ID descending
                         select new Personal7
                         {
                             ID = a.ID,
                             GroupID = a.GroupID,
                             StartDate = a.StartDate,
                             EndDate = a.EndDate,
                         });
            return model.ToList();
        }
        public IEnumerable<Personal7> ReportLeave(int year, int month)
        {
            if (month != 0)
            {
                var model = (from a in db.Personals
                             where a.Status == false && a.EndDate.Value.Year == year && a.EndDate.Value.Month == month
                             orderby a.ID descending
                             select new Personal7
                             {
                                 ID = a.ID,
                                 GroupID = a.GroupID,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                             });
                return model.ToList();
            }
            else
            {
                var model = (from a in db.Personals
                             where a.Status == false && a.EndDate.Value.Year == year
                             orderby a.ID descending
                             select new Personal7
                             {
                                 ID = a.ID,
                                 GroupID = a.GroupID,
                                 StartDate = a.StartDate,
                                 EndDate = a.EndDate,
                             });
                return model.ToList();
            }
        }
        public IEnumerable<UserView2> ListAllUser()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         orderby a.Status descending, b.Name
                         select new UserView2
                         {
                             UserName = a.ID,
                             FullName = b.Name + " - " + a.Name + " - " + a.ID + "-" + (a.Status ? "còn làm" : "đã nghỉ"),
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist2> DropdrowlistAllPersonal()
        {
            var model = (from a in db.Personals
                         join b in db.Positions
                           on a.IDPosition equals b.ID
                         orderby a.Status descending, b.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name + " - " + b.Name + " - " + a.ID + "-" + (a.Status ? "còn làm" : "đã nghỉ"),
                         });
            return model.ToList();
        }
        public IEnumerable<UserView2> ListAllUser(bool st)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         where a.Status == st
                         orderby b.Name
                         select new UserView2
                         {
                             UserName = a.ID,
                             FullName = b.Name + " - " + a.Name + " - " + a.ID,
                         });
            return model.ToList();
        }
        public IEnumerable<Dropdownlist6> FindNameNV(string searchString)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         where a.Status == true
                         orderby b.Name
                         select new Dropdownlist6
                         {
                             ItemId = a.ID,
                             ItemName = b.Name + " - " + a.Name,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ItemId.Contains(searchString) || x.ItemName.Contains(searchString));
            }
            return model.ToList();
        }
        public List<Dropdownlist2> FindIDName(string mahoacten)
        {
            try
            {
                if (mahoacten.Length > 3)
                {
                    var model = (from a in db.Personals
                                 where a.ID.Contains(mahoacten) || a.Name.Contains(mahoacten)
                                 orderby a.ID
                                 select new Dropdownlist2
                                 {
                                     ID = a.ID,
                                     Name = a.Name,
                                 });
                    return model.ToList();
                }
                else { return null; }
            }
            catch { return null; }
        }
        public bool Login(string userName, string passWord)
        {
            try
            {
                var result = db.Personals.SingleOrDefault(x => x.ID == userName && x.Tag == passWord);
                if (result == null)
                {
                    return false;
                }
                else
                {                   
                    return true;
                }
            }
            catch  { return false; }
        }
        public string Login2(string mathe)
        {
            try
            {
                if (mathe.Length > 5)
                {
                    var result = db.Personals.Where(x => x.Tag == mathe).FirstOrDefault();
                    if (result == null)
                    {
                        return null;
                    }
                    else
                    {
                        return result.ID;
                    }
                }
                else { return null; }
            }
            catch { return null; }
        }
        public Personal ViewDetailWithTag(string id)
        {
            return db.Personals.Find(id);
        }
        public List<Personal8> ListMyStaff(long mabp)
        {
            var model = (from a in db.PersonalGroups
                         join b in db.Personals
                             on a.ID equals b.GroupID
                         join c in db.Users
                         on b.ID equals c.CodeID
                         where b.Status == true && c.Username != "admin" && (a.ID == mabp || a.ParentID == mabp)
                         orderby a.ID, c.Username
                         select new Personal8
                         {
                             FullName = b.Name,
                             GroupID = a.ID,
                             GroupName = a.Name,
                             UserID = b.ID,
                             UserName = c.Username,
                             Image = b.Image,
                             value1 = 0,
                             value2 = 0,
                             value3 = 0,
                             value4 = 0,
                             value5 = 0,
                             value6 = 0,
                         });
            return model.ToList();
        }

        public List<Personal9> ListNvBP(long mabp)
        {
            var model = (from a in db.PersonalGroups
                         join b in db.Personals
                             on a.ID equals b.GroupID
                         where (b.Status == true || (b.Status == false && b.EndDate.Value > DateTime.Now)) && (a.ID == mabp || a.ParentID == mabp)
                         orderby a.ID
                         select new Personal9
                         {
                             ID = b.ID,
                             Name = b.Name,
                             GroupName = a.Name,
                         });
            return model.ToList();
        }

        public List<Personal9> ListMyNV1(string masep)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         where (a.Status == true || (a.Status == false && a.EndDate.Value > DateTime.Now)) && (b.Sep1 == masep || b.Sep2 == masep || b.Sep3 == masep || b.Sep4 == masep || b.QL1 == masep || b.QL2 == masep || b.QL3 == masep || b.QL4 == masep || b.QL5 == masep)
                         select new Personal9
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name
                         });
            return model.ToList();
        }
        public List<Personal9> ListMyNV1()
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                           on a.GroupID equals b.ID
                         where (a.Status == true || (a.Status == false && a.EndDate.Value > DateTime.Now))
                         select new Personal9
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name
                         });
            return model.ToList();
        }
        public bool CheckMyNvTP(string manv, string masep)
        {
            try
            {
                bool ketqua = false;
                var mabpnv = db.Personals.Find(manv).GroupID;
                var infobp = db.PersonalGroups.Find(mabpnv);
                if (masep == infobp.Sep2 || masep == infobp.Sep3 || masep == infobp.Sep4)
                { ketqua = true; }
                return ketqua;
            }
            catch
            {
                return false;
            }
        }
        public bool CheckIsTP(string manv)
        {
            try
            {
                bool ketqua = false;
                List<string> listSep = db.PersonalGroups.Select(x => x.Sep2).ToList();
                if (listSep.Contains(manv))
                { ketqua = true; }
                return ketqua;
            }
            catch
            {
                return false;
            }
        }
        public string CheckXuong(string manv)
        {
            return db.Personals.Find(manv).Factory;
        }
        public string GetImg(string manv)
        {
            try
            {
                return db.Personals.Find(manv).Image;
            }
            catch { return null; }
        }
        public IEnumerable<Personal11> ListNVDept(long dep)
        {
            var model = (from a in db.Personals
                         join b in db.PersonalGroups
                             on a.GroupID equals b.ID
                         join c in db.Positions
                             on a.IDPosition equals c.ID
                         where a.Status == true && (b.ID == dep || b.ParentID == dep)
                         orderby a.StartDate descending

                         select new Personal11
                         {
                             ID = a.ID,
                             Name = a.Name,
                             GroupName = b.Name,
                             Position = c.Name,
                             StartDate = a.StartDate,
                             Email = a.Email,
                             Image = a.Image,
                             //Phone=a.Phone,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> ListinMonth(int month, int year)
        {
            try
            {
                var model = (from a in db.Personals
                             where (a.Status == true && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year)) || (a.Status == false && ((a.EndDate.Value.Month >= month && a.EndDate.Value.Year == year) || a.EndDate.Value.Year > year) && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year))
                             orderby a.StartDate
                             select new Dropdownlist2
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                             });
                return model.ToList();
            }
            catch { return null; }
        }
        public List<Dropdownlist2> ListinMonth(long groupid, int month, int year)
        {
            try
            {
                var model = (from a in db.Personals
                             where a.GroupID==groupid &&( (a.Status == true && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year)) || (a.Status == false && ((a.EndDate.Value.Month >= month && a.EndDate.Value.Year == year) || a.EndDate.Value.Year > year) && ((a.StartDate.Value.Month <= month && a.StartDate.Value.Year == year) || a.StartDate.Value.Year < year)))
                             orderby a.StartDate
                             select new Dropdownlist2
                             {
                                 ID = a.ID,
                                 Name = a.Name,
                             });
                return model.ToList();
            }
            catch { return null; }
        }

        public Dictionary<string, string> GetNamesByIds(List<string> ids)
        {
            try
            {
                return db.Personals.Where(x => ids.Contains(x.ID)).Select(x => new { x.ID, x.Name }).ToDictionary(x => x.ID, x => x.Name);
            }
            catch { return new Dictionary<string, string>(); }
        }

        /// <summary>
        /// Lấy thông tin chi tiết người phụ trách (Tên và Bộ phận) phục vụ hiển thị Index (Tối ưu hóa AsNoTracking và Projection)
        /// </summary>
        public Dictionary<string, string> GetOwnerDetails(List<string> ownerIds)
        {
            try
            {
                return (from p in db.Personals.AsNoTracking()
                        join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID into joinedGroup
                        from pg in joinedGroup.DefaultIfEmpty()
                        where ownerIds.Contains(p.ID)
                        select new
                        {
                            p.ID,
                            p.Name,
                            GroupName = pg != null ? pg.Name : ""
                        })
                       .ToDictionary(x => x.ID, x => x.Name + " - " + x.GroupName);
            }
            catch { return new Dictionary<string, string>(); }
        }
    }
}
