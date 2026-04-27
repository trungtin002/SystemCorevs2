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
using System.Data.Entity;
using System.Web.Management;
using static System.Data.Entity.Infrastructure.Design.Executor;
using System.ComponentModel.Design;

namespace Model.Dao
{
    public class PInOutDao
    {
        DataAccess db = null;
        public PInOutDao()
        {
            db = new DataAccess();
        }
        public PInOut ViewDetail(long id)
        {
            return db.PInOuts.Find(id);
        }
        public long Insert(PInOut item)
        {
            db.PInOuts.Add(item);
            db.SaveChanges();

            return item.ID;
        }
        public long Insert(PInOut2 item)
        {
            var temp = new PInOut();
            temp.CreateBy = item.CreateBy;
            temp.CreateDate = DateTime.Now;
            temp.GImage = item.GImage;
            temp.GName = item.GName;
            temp.GNote = item.GNote;
            temp.Goods = item.Goods;
            temp.GType = item.GType;
            temp.GQuantity = item.GQuantity;
            temp.PerID = item.PerID;
            temp.Reason = item.Reason;
            temp.Type1 = item.Type1;
            temp.Type2 = item.Type2;
            DateTime d1 = item.Date;
            string t1 = item.Date.ToString("MM/dd/yyyy") + " " + item.Time1;
            string t2 = item.Date.ToString("MM/dd/yyyy") + " " + item.Time2;
            temp.TimeFrom = Convert.ToDateTime(t1);
            temp.TimeTo = Convert.ToDateTime(t2);
            temp.Approval = false;
            temp.Status = true;
            temp.GDate = item.GDate;
            temp.IsBack = item.IsBack;
            temp.FromTo = item.FromTo;
            temp.OtherPlace = item.OtherPlace;
            db.PInOuts.Add(temp);
            db.SaveChanges();

            return item.ID;
        }
        public bool Update(PInOut2 item)
        {
            try
            {

                var temp = db.PInOuts.Find(item.ID);
                if (temp.Approval == false)
                {
                    temp.ID = item.ID;
                    temp.GImage = item.GImage;
                    temp.GName = item.GName;
                    temp.GNote = item.GNote;
                    temp.Goods = item.Goods;
                    temp.GType = item.GType;
                    temp.PerID = item.PerID;
                    temp.Reason = item.Reason;
                    temp.FromTo = item.FromTo;
                    temp.OtherPlace = item.OtherPlace;
                    temp.GQuantity = item.GQuantity;
                    temp.Type1 = item.Type1;
                    temp.Type2 = item.Type2;
                    DateTime d1 = item.Date;
                    string t1 = item.Date.ToString("MM/dd/yyyy") + " " + item.Time1;
                    string t2 = item.Date.ToString("MM/dd/yyyy") + " " + item.Time2;
                    temp.TimeFrom = Convert.ToDateTime(t1);
                    temp.TimeTo = Convert.ToDateTime(t2);
                    temp.GDate = item.GDate;
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool UpdateNote(PInOut2 item)
        {
            try
            {
                var temp = db.PInOuts.Find(item.ID);
                temp.Note = item.Note;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Approval(long id, string name)
        {
            try
            {
                var temp = db.PInOuts.Find(id);
                temp.Approval = true;
                temp.ApprovalName = name;
                temp.ApprovalTime = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Delete(long id, string name)
        {
            try
            {
                var temp = db.PInOuts.Find(id);
                temp.Status = false;
                temp.GNote = temp.GNote + " " + name + " delete " + DateTime.Now.ToString();
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public PInOut4 ViewAll(DateTime? fromDate, DateTime? toDate)
        {
            var model = db.PInOuts
                .Where(x => DbFunctions.TruncateTime(x.TimeFrom) <= DbFunctions.TruncateTime(toDate)
                && DbFunctions.TruncateTime(x.TimeFrom) >= DbFunctions.TruncateTime(fromDate) && x.Status).ToList();

            var detailPInOuts = db.DetailPInOuts
                   .Where(x => DbFunctions.TruncateTime(x.Time) >= DbFunctions.TruncateTime(fromDate)
                            && DbFunctions.TruncateTime(x.Time) <= DbFunctions.TruncateTime(toDate))
                   .OrderBy(x => x.Time)
                   .ToList();
            var detail = (from t in detailPInOuts
                          join d in model
                                on t.ID equals d.ID
                          where d != null
                          select new PInOut4
                          {
                              ID = t.ID,
                              Type1 = d.Type1 ?? "",
                              FromTo = d.FromTo ?? "",
                              Type = t.Type,
                              Time = t.Time,
                              OtherPlace = d.OtherPlace
                          }).ToList();



            //Tìm đến những nơi bắt đầu đi và nơi đến
            var HP = detail.Where(x => x.FromTo.Contains("HP") && x.Type1.Contains("HP") && x.OtherPlace == null).ToList();
            var LH = detail.Where(x => x.FromTo.Contains("LH") && x.Type1.Contains("LH") && x.OtherPlace == null).ToList();
            var HPLH = detail.Where(x => (x.FromTo.Contains("HP") && x.Type1.Contains("LH")) || (x.FromTo.Contains("LH") && x.Type1.Contains("HP")) && x.OtherPlace == null).ToList();

            //Xử lý việc trừ thời gian di chuyển thực
            var countWarning = 0;
            var countWarGoods = 0;

            var list1 = new List<long>();
            //di chuyển không có hàng
            foreach (var type0 in detail.Where(x => x.Type == 0))
            {
                var nextType1 = detail
                    .Where(x => x.Type == 1 && x.ID == type0.ID && x.Time > type0.Time)
                    .OrderBy(x => x.Time)
                    .FirstOrDefault();
                if (nextType1 != null && (HP.Any() || LH.Any()))
                {
                    var duration = (nextType1.Time - type0.Time).Duration();
                    if (duration > TimeSpan.FromMinutes(10)) countWarning++;
                    list1.Add(type0.ID);
                }
                else if (nextType1 != null && HPLH.Any())
                {
                    var duration = (nextType1.Time - type0.Time).Duration();
                    if (duration > TimeSpan.FromMinutes(30)) countWarning++;
                    list1.Add(type0.ID);

                }
            }

            var list2 = new List<long>();
            //di chuyển có hàng
            foreach (var type0 in detail.Where(x => x.Type == 2))
            {
                var nextType1 = detail
                    .Where(x => x.Type == 3 && x.ID == type0.ID && x.Time > type0.Time)
                    .OrderBy(x => x.Time)
                    .FirstOrDefault();
                if (nextType1 != null && (HP.Any() || LH.Any()))
                {
                    var duration = (nextType1.Time - type0.Time).Duration();
                    if (duration > TimeSpan.FromMinutes(10)) countWarGoods++;
                    list2.Add(type0.ID);
                }
                else if (nextType1 != null && HPLH.Any())
                {
                    var duration = (nextType1.Time - type0.Time).Duration();
                    if (duration > TimeSpan.FromMinutes(30)) countWarGoods++;
                    list2.Add(type0.ID);
                }
            }

            //Đếm các thông số cần thiết
            var notGoods = model.Where(x => !x.Goods).Count();
            var goods = model.Where(x => x.Goods).Count();
            var goodsHaveback = model.Where(x => x.Goods && x.GType == 1).Count();
            var goodsNotBack = model.Where(x => x.Goods && x.GType == 0).Count();

            //Tới một nơi khác
            var other = model.Where(x => x.OtherPlace != null).Count();

            //Ra nhưng không về 
            var notBack = model.Where(x => !x.IsBack).Count();

            //Ra và mang về
            var back = model.Where(x => x.IsBack).Count();

            //Lý do "Cá nhân"
            var reason = model.Where(x => x.Type2 == 1).Count();

            var result = new PInOut4
            {
                Total = model.Count(),
                NotGoods = notGoods,
                Goods = goods,
                CountHaveGoods = goodsHaveback,
                CountNotGoods = goodsNotBack,
                CountWarning = countWarning,
                CountWarGoods = countWarGoods,
                CountOther = other,
                CountNotBack = notBack,
                CountBack = back,
                CountReason = reason,
                CountHP = model.Where(x =>!string.IsNullOrEmpty(x.FromTo) && !string.IsNullOrEmpty(x.Type1) && x.FromTo.Contains("HP") && x.Type1.Contains("HP") && x.OtherPlace == null).Count() ,
                CountHPLH = model.Where(x =>((!string.IsNullOrEmpty(x.FromTo) && !string.IsNullOrEmpty(x.Type1) && x.FromTo.Contains("HP") && x.Type1.Contains("LH")) || (!string.IsNullOrEmpty(x.FromTo) && !string.IsNullOrEmpty(x.Type1) && x.FromTo.Contains("LH") && x.Type1.Contains("HP"))) && x.OtherPlace == null).Count(),
                CountLH = model.Where(x => !string.IsNullOrEmpty(x.FromTo) && !string.IsNullOrEmpty(x.Type1) && x.FromTo.Contains("LH") && x.Type1.Contains("LH") && x.OtherPlace == null)?.Count(),
                WarningGoodsIDs = list1,
                WarningNoGoodsIDs = list2,

            };
            return result;
        }
        public IEnumerable<PInOut1> ViewListPage(string searchString, int page, int pageSize, string user, string manv, bool viewall, string type, DateTime? fromdate, DateTime? todate)
        {
            var model = (from a in db.PInOuts
                         join d in db.Personals
                             on a.PerID equals d.ID
                         join c in db.PersonalGroups
                            on d.GroupID equals c.ID
                         where (c.Sep1 == manv || c.Sep2 == manv || c.Sep3 == manv || c.QL4 == manv || c.QL5 == manv || a.CreateBy == user || viewall == true) && a.Status == true
                         orderby a.CreateDate descending
                         select new PInOut1
                         {
                             ID = a.ID,
                             TimeFrom = a.TimeFrom,
                             TimeTo = a.TimeTo,
                             CreateBy = a.CreateBy,
                             Reason = a.Reason,
                             PerName = d.Name,
                             DepName = c.Name,
                             PerID = a.PerID,
                             Image1 = "",
                             Image2 = "",
                             Approval = a.Approval,
                             Type2 = a.Type2,
                             Type1 = a.Type1,
                             FromTo = a.FromTo,
                             Goods = a.Goods,
                             FromPlace = "",
                             ToPlace1 = "",
                             OtherPlace = a.OtherPlace,
                             GType = a.GType,
                             IsBack = a.IsBack,
                         }).ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CreateBy.Contains(searchString) || x.PerName.Contains(searchString) || x.Reason.Contains(searchString) || x.DepName.Contains(searchString) || x.ID.ToString() == searchString).ToList();
            }

            if (!string.IsNullOrEmpty(type))
            {
                switch (type)
                {
                    case "Goods":
                        model = model.Where(x => x.Goods).ToList();
                        break;
                    case "NotGoods":
                        model = model.Where(x => !x.Goods).ToList();
                        break;
                    case "NotBack":
                        model = model.Where(x => x.Goods && x.GType == 0).ToList();
                        break;
                    case "Back":
                        model = model.Where(x => x.Goods && x.GType == 1).ToList();
                        break;
                    case "NB":
                        model = model.Where(x => !x.IsBack).ToList();
                        break;
                    case "B":
                        model = model.Where(x => x.IsBack).ToList();
                        break;
                    case "O":
                        model = model.Where(x => x.OtherPlace != null).ToList();
                        break;
                    case "Reason":
                        model = model.Where(x => x.Type2 == 1).ToList();
                        break;
                    case "HP":
                        model = model.Where(x => x.FromTo.Contains("HP") && x.Type1.Contains("HP") && x.OtherPlace == null).ToList();
                        break;
                    case "LH":
                        model = model.Where(x => x.FromTo.Contains("LH") && x.Type1.Contains("LH") && x.OtherPlace == null).ToList();
                        break;
                    case "HPLH":
                        model = model.Where(x => (x.FromTo.Contains("HP") && x.Type1.Contains("LH")) || (x.Type1.Contains("LH") && x.FromTo.Contains("HP")) && x.OtherPlace == null).ToList();
                        break;
                }
            }

            if (todate.HasValue && fromdate.HasValue)
            {
                model = model.Where(x => x.TimeFrom <= todate && x.TimeFrom >= fromdate).ToList();
            }

            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<PInOut3> ViewListWithTag(string tag, int page, int pageSize)
        {
            try
            {

                if (tag != null && tag.Length > 3)
                {
                    var model = (from b in db.Personals
                                 join a in db.PInOuts
                                     on b.ID equals a.PerID
                                 join c in db.PersonalGroups
                                 on b.GroupID equals c.ID
                                 where a.Status == true && a.Approval == true && (tag == b.Tag || b.ID == tag) && (a.TimeFrom.Day == DateTime.Now.Day && a.TimeFrom.Month == DateTime.Now.Month && a.TimeFrom.Year == DateTime.Now.Year && a.TimeFrom.Hour - 1 <= DateTime.Now.Hour && a.TimeTo.Hour + 2 >= DateTime.Now.Hour)
                                 orderby a.TimeTo descending
                                 select new PInOut3
                                 {
                                     ID = a.ID,
                                     TimeFrom = a.TimeFrom,
                                     TimeTo = a.TimeTo,
                                     Reason = a.Reason,
                                     PerName = b.Name,
                                     DepName = c.Name,
                                     PerID = a.PerID,
                                     Image1 = "",
                                     Image2 = a.GImage,
                                     GName = a.GName,
                                     GNote = a.GNote,
                                     Goods = a.Goods,
                                     PerTAG = b.Tag,

                                 });
                    return model.ToPagedList(page, pageSize);
                }
                else { return null; }
            }
            catch
            {
                return null;
            }
        }
    }
}
