using Model.EF;
using Org.BouncyCastle.Asn1.Ocsp;
using PagedList;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace Model.Dao
{
    public class PInOutCustomerDao
    {
        public DataAccess db;
        public PInOutCustomerDao()
        {
            db = new DataAccess();
        }

        public PInOutCustomer Find(long id)
        {
            return db.PInOutCustomers.Find(id);
        }
        public PInOutCustomerComfirm ViewComfirm(long id)
        {
            return (from d in db.DetailPInOutCus
                    join p in db.PInOutCustomers on d.PID equals p.ID
                    join u in db.Personals on p.CreateBy equals u.ID
                    join c in db.PersonalGroups on u.GroupID equals c.ID
                    where d.ID == id
                    select new PInOutCustomerComfirm
                    {
                        PID = p.ID,
                        CreateName = u.Name,
                        CreateDep = c.Name,
                        CreatePhoneNumber = u.Phone,
                        PlaceReception = p.PlaceReception,
                        CompanyName = p.CompanyName,
                        QtyPerson = p.QtyPerson,
                        TimeIn = p.TimeIn,
                        TimeOut = p.TimeOut,
                        ID = d.ID,
                        TimeInReal = d.InTimeReal,
                        TimeOutReal = d.OutTimeReal,
                        NameCus = d.Name,
                        PhoneNumber = d.PhoneNumber,
                        VehicleNumber = d.VehicleNumber,
                        CCCD = d.CCCDNumber,
                        IDCard = d.IDCard,
                        Description = p.Description,
                        DescriptionGoods = p.DescriptionGoods,
                        ImageGoods = p.ImageGoods,
                        IsGoods = p.IsGoods,
                    }).FirstOrDefault();
        }
        public long Insert(PInOutCustomer customer, string user, HttpPostedFileBase image)
        {
            customer.CreateDate = DateTime.Now;
            customer.CreateBy = user;
            string folder = "~/Data/PInOutCus";
            string fileBeforeName = SaveUploadedFile(image, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                customer.ImageGoods = $"{folder.Replace("~", "")}/{fileBeforeName}";

            db.PInOutCustomers.Add(customer);
            db.SaveChanges();
            return customer.ID;
        }
        public bool Update(PInOutCustomer customer, List<DetailPInOutCus> listCus)
        {
            var model = Find(customer.ID);
            
            model = customer;
            db.SaveChanges();
            return true;
        }
        public bool ApproveTBP(string user, long id, int type)
        {
            var model = Find(id);
            model.ApproveBy = user;
            if (type == 1)
            {
                model.ApproveTBP = true;
            }
            else
            {
                model.ApproveTBP = false;
            }
            model.ApproveDate = DateTime.Now;
            db.SaveChanges();
            return true;
        }
        public bool ApproveTBPNote(long id, string note)
        {
            var model = Find(id);
            model.ApproveNote = note + " (" + DateTime.Now + ")";
            db.SaveChanges();
            return true;
        }
        public int CountIsBack (long PID)
        {
            return db.DetailPInOutCus.Where(x => x.IsBack == true && x.PID == PID).Count();
        }
        public int CountTotal(DateTime? fromDate, DateTime? todate)
        {
            int model = 0;
            if (fromDate != null && fromDate != null)
                model = db.DetailPInOutCus.Count(x => x.InTimeReal.Value > fromDate.Value  && x.InTimeReal.Value < todate.Value);
            else
                model = db.DetailPInOutCus.Count();
            return model;
        }
        public int CountViolate(DateTime? fromDate, DateTime? todate)
        {
            int count = 0;
            var model = (from p in db.DetailPInOutCus
                         join d in db.PInOutCustomers on p.PID equals d.ID
                         select new
                         {
                             TimeIn = d.TimeIn,
                             TimeOut = d.TimeOut,
                             TimeInReal = p.InTimeReal,
                             TimeOutReal = p.OutTimeReal,
                         }).ToList();
            if(fromDate != null && todate != null)
            {
                count = model.Where(x => x.TimeInReal != null && (x.TimeInReal.Value - x.TimeIn).Duration() < TimeSpan.FromMinutes(15) && x.TimeInReal.Value > fromDate.Value && x.TimeInReal.Value < todate.Value).Count();
            }
            else
            {
                count = model.Where(x => x.TimeInReal != null && (x.TimeInReal.Value - x.TimeIn).Duration() < TimeSpan.FromMinutes(15)).Count();
            }
            return count;
        }
        public int CountIsNullCheckIn(DateTime? fromDate, DateTime? todate)
        {
            int count = 0;
            if (fromDate != null && todate != null)
            {
                count = db.DetailPInOutCus.Where(x => (x.InTimeReal == null || x.OutTimeReal == null) && x.InTimeReal.Value > fromDate.Value && x.InTimeReal.Value < todate.Value).Count();
            }
            else
            {
                count = db.DetailPInOutCus.Where(x => (x.InTimeReal == null || x.OutTimeReal == null)).Count();
            }
            return count;
        }
        public List<object> CountPurpose(DateTime? fromDate, DateTime? todate)
        {
            var counts = new List<object>();
            if (fromDate != null && todate != null)
            {
                counts = (from d in db.DetailPInOutCus
                         join p in db.PInOutCustomers on d.PID equals p.ID
                         where p.TimeIn >= fromDate && p.TimeIn <= todate
                         group d by p.TypeCustomer into g
                         select new
                         {
                             Purpose = g.Key,
                             Total = g.Count()
                         })
                        .ToList<object>();
            }
            else
            {
                counts = (from d in db.DetailPInOutCus
                          join p in db.PInOutCustomers on d.PID equals p.ID
                          group d by p.TypeCustomer into g
                          select new
                          {
                              Purpose = g.Key,
                              Total = g.Count()
                          })
                        .ToList<object>();
            }
            return counts;
        }
        public IEnumerable<PInOutCustomerIndex> GetAll(string searching,long? dep, int page, int pageSize)
        {
            var model = (from p in db.PInOutCustomers
                         join u in db.Personals on p.CreateBy equals u.ID
                         join d in db.PersonalGroups on u.GroupID equals d.ID
                         orderby p.ID descending
                         select new PInOutCustomerIndex
                         {
                             ID = p.ID,
                             CreateDate = p.CreateDate,
                             CreateDepId = d.ID,
                             CreateDep = d.Name,
                             CreateImage = u.Image,
                             CreateName = u.Name,
                             Purpose = p.Purpose,
                             CompanyName = p.CompanyName,
                             QtyPerson = p.QtyPerson,
                             TimeIn = p.TimeIn,
                             TimeOut = p.TimeOut,
                             CreateBy = p.CreateBy,
                             ApproveTBP = p.ApproveTBP,
                             Description = p.Description,
                         }).ToList();
            if (!string.IsNullOrEmpty(searching))
            {
                var keyword = RemoveDiacritics(searching);
                model = model.Where(x => x.ID.ToString() == searching || RemoveDiacritics(x.CompanyName).Contains(keyword)).ToList();
            }
            if(dep != null)
            {
                model = model.Where(x => x.CreateDepId == dep).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<PInOutCustomerComfirm> GetListComfirm(string idCard, string searching, DateTime? date)
        {
            var model = (from d in db.DetailPInOutCus
                         join p in db.PInOutCustomers on d.PID equals p.ID
                         join u in db.Personals on p.CreateBy equals u.ID
                         join c in db.PersonalGroups on u.GroupID equals c.ID
                         where p.ApproveTBP == true
                         select new PInOutCustomerComfirm
                         {
                             ID = d.ID,
                             PID = d.PID,
                             CreateName = u.Name,
                             CreateDep = c.Name,
                             NameCus = d.Name,
                             CreatePhoneNumber = u.Phone,
                             CompanyName = p.CompanyName,
                             QtyPerson = p.QtyPerson,
                             TimeIn = p.TimeIn,
                             TimeOut = p.TimeOut,
                             IDCard = d.IDCard,
                             PlaceReception = p.PlaceReception,
                             CountBack = 0
                         }).ToList();
            if (!string.IsNullOrEmpty(searching))
            {
                var keyword = RemoveDiacritics(searching);
                model = model.Where(x => x.PID.ToString() == searching || RemoveDiacritics(x.CompanyName).Contains(keyword)|| RemoveDiacritics(x.NameCus).Contains(keyword)).ToList();
            }
            if (!string.IsNullOrEmpty(idCard))
            {
                model = model.Where(x => x.IDCard == idCard).ToList();
            }
            if (date != null)
            {
                model = model.Where(x => x.TimeIn.Date == date.Value.Date).ToList();
            }
            return model;
        }
        public IEnumerable<PInOutCustomerReport> Report(string searching, long? type, DateTime? fromDate, DateTime? todate, int page, int pageSize)
        {
            var model = (from p in db.DetailPInOutCus
                         join d in db.PInOutCustomers on p.PID equals d.ID
                         join u in db.Personals on d.CreateBy equals u.ID
                         join c in db.PersonalGroups on u.GroupID equals c.ID
                         orderby p.ID descending
                         select new PInOutCustomerReport
                         {
                             ID = p.ID,
                             PID = p.PID,
                             CreateDep = c.Name,
                             CreateName = u.Name,
                             CreateDate = d.CreateDate,
                             PlaceReception = d.PlaceReception,
                             CompanyName = d.CompanyName,
                             NameCus = p.Name,
                             TimeIn = d.TimeIn,
                             TimeOut = d.TimeOut,
                             CreateDepId = c.ID,
                             CreateImg = u.Image,
                             Purpose = d.Purpose,
                             TimeInReal = p.InTimeReal,
                             TimeOutReal = p.OutTimeReal,
                             TypeCustomer = d.TypeCustomer,
                         }).ToList();
            if (fromDate != null && todate != null)
            {
                model = model.Where(x => x.TimeIn.Date > fromDate.Value && x.TimeIn.Date < todate.Value).ToList();
            }
            if (!string.IsNullOrEmpty(searching))
            {
                if(searching == "CountIsNullCheckIn")
                {
                    model = model.Where(x => x.TimeInReal == null || x.TimeOutReal == null).ToList();
                }
                else if(searching == "CountViolate")
                {
                    model = model.Where(x => x.TimeInReal != null && (x.TimeInReal.Value - x.TimeIn).Duration() < TimeSpan.FromMinutes(15)).ToList();

                }
                else
                {
                    model = model.Where(x => x.ID.ToString() == searching || x.CompanyName.ToLower().Contains(searching.ToLower()) || x.CreateName.Contains(searching) || x.Purpose.Contains(searching) || x.TypeCustomer.Contains(searching)).ToList();

                }
            }
            if (type > 0) 
            {
                model = model.Where(x=>x.CreateDepId == type).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        public string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "")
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

        public string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var ch in text)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            }

            return Regex.Replace(sb.ToString(), @"\s+", " ")
                         .Normalize(NormalizationForm.FormC)
                         .ToUpper();
        }
    }
}

