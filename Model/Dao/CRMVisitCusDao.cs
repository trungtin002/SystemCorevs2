using Model.Code;
using Model.EF;
using Model.View;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using static iTextSharp.text.pdf.AcroFields;


namespace Model.Dao
{
    public class CRMVisitCusDao
    {
        DataAccess db = null;
        public CRMVisitCusDao()
        {
            db = new DataAccess();
        }
        public List<Dropdownlist1> ListAllName(long id)
        {
            var model = (from a in db.CRMContacts
                         where a.IDCus == id
                         orderby a.Name
                         select new Dropdownlist1
                         {
                             ID = a.ID,
                             Name = a.Name + " - " + a.Function,
                         }).ToList();
            return model.ToList();
        }
        //Thêm tên khách
        public string NameCuss(long id)
        {
            var model = db.CRMContacts.Find(id);
            return model.Name;
        }
        public CRMVisitCus Find(long id)
        {
            return db.CRMVisitCuses.Find(id);
        }
        public List<CRMContact> GetInfoCus()
        {
            return db.CRMContacts.ToList();
        }
        public bool Create(CRMVisitCus1 model, string user)
        {
            var result = new CRMVisitCus();
            result.CustomerID = model.CustomerID;
            result.VisitTime = model.VisitTime;
            result.Location = model.Location;
            result.PIC = model.PIC;
            result.OrientedGroup = model.OrientedGroup;
            result.TypeGift = model.TypeGift;
            result.QuantityGift = model.QuantityGift;
            result.ContentVisit = model.ContentVisit;
            string t1 = model.VisitTime.ToString("MM/dd/yyyy") + " " + model.TimeFrom;
            string t2 = model.VisitTime.ToString("MM/dd/yyyy") + " " + model.TimeTo;
            result.TimeFrom = Convert.ToDateTime(t1);
            result.TimeTo = Convert.ToDateTime(t2);
            result.CreateDate = DateTime.Now;
            result.CreateBy = user;
            result.AttendVisit = model.AttendVisit;
            result.InfoCus = model.InfoCus;
            result.Note = model.Note;
            result.Frequency = model.Frequency;
            db.CRMVisitCuses.Add(result);
            db.SaveChanges();
            SendMail(result.ID);
            return true;
        }
        public bool Edit(long id , CRMVisitCus1 viewModel)
        {
            var model = Find(id);
            model.CustomerID = viewModel.CustomerID;
            model.VisitTime = viewModel.VisitTime;
            string t1 = viewModel.VisitTime.ToString("MM/dd/yyyy") + " " + viewModel.TimeFrom;
            string t2 = viewModel.VisitTime.ToString("MM/dd/yyyy") + " " + viewModel.TimeTo;
            model.TimeFrom = Convert.ToDateTime(t1);
            model.TimeTo = Convert.ToDateTime(t2);
            model.Location = viewModel.Location;
            model.PIC = viewModel.PIC;
            model.OrientedGroup  = viewModel.OrientedGroup;
            model.InfoCus =  viewModel.InfoCus ?? model.InfoCus;
            model.ContentVisit = viewModel.ContentVisit;
            model.AttendVisit = viewModel.AttendVisit ?? model.AttendVisit;
            model.TypeGift = viewModel.TypeGift;
            model.QuantityGift = viewModel.QuantityGift;
            model.Frequency = viewModel.Frequency;
            model.Note = viewModel.Note;
            model.CreateDate = DateTime.Now;
            db.SaveChanges();
            SendMail(model.ID);
            return true;
        }
        public IEnumerable<CRMVisitCus2> GetAll(string searching, int page, int pageSize) 
        {
            var model = (from c in db.CRMVisitCuses
                         join p in db.Personals on c.CreateBy equals p.ID
                         join m in db.CRMCustomers on c.CustomerID equals m.ID
                         join u in db.Users on c.PIC equals u.Username
                         orderby c.ID descending
                         select new CRMVisitCus2
                         {
                             ID = c.ID,
                             CusName = m.Name,
                             VisitTime = c.VisitTime,
                             TimeFrom = c.TimeFrom,
                             TimeTo = c.TimeTo,
                             Location = c.Location,
                             PIC = u.Username,
                             PICImage = "",
                             //PICID
                             PICID = u.CodeID,
                             PICFullName = u.FullName,
                             ContentVisit = c.ContentVisit,
                             CreateDate = c.CreateDate,
                         }).ToList();
            if (!string.IsNullOrEmpty(searching))
            {
                model = model.Where(x=>x.PICFullName.ToLower().Contains(searching)).ToList();
            }
            return model.ToPagedList(page, pageSize);
        }
        //mail
        public bool SendMail(long id)
        {
            var model = Find(id);
            var attend = (model.AttendVisit ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var infoCus = (model.InfoCus ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var PIC = new UserDao().ViewDetail(model.PIC);
            attend.Add(PIC.Username);
            var attends = new UserDao().GetListAllUser(attend);

            List<string> infoCuss = new List<string>();
            foreach (var att in infoCus)
            {
                var emailAtt = NameCuss(Convert.ToInt64(att));
                infoCuss.Add(emailAtt);
            }
            string infoCusString = string.Join(",", infoCuss);
            var cus = new CRMCustomerDao().ViewDetail(model.CustomerID);
            var user = new PersonalDao().ViewDetail(model.CreateBy);
            var mail1 = new SendEmail();
            meetingMail mail = new meetingMail();
           
            mail.FromMail = user.Email;
            mail.EndDate = model.TimeTo;
            mail.StartDate = model.TimeFrom;
            mail.Location = model.Location;
            
            mail.Subject = "[SYSTEM PTE] KẾ HOẠCH VIẾNG THĂM KHÁCH HÀNG";
            mail.UID = "PTEMEET" + id;
            mail.Method = "REQUEST";
            foreach(var item in attends)
            {
                mail.Email = item.Email;
                mail.Name = item.Email;
                mail.Body = $@"
                Anh/chị {item.FullName} ơi! Cũng đã khá lâu rồi team mình chưa gặp thăm khách {cus.Name}.<br/><br/>

                Anh/chị {item.FullName} có thể sắp xếp gặp Mr./Ms. {infoCusString} vào ngày {model.VisitTime:dd/MM/yyyy} không?<br/><br/>

                Thời gian: {model.TimeFrom:HH:mm} - {model.TimeTo:HH:mm}, Địa điểm: {model.Location}<br/><br/>

                Thông tin chi tiết nhờ anh/chị vui lòng xem thêm trên system tại đường link:<br/>
                https://system.pte.vn/CRMVisitCus/detail/{model.ID}<br/>

                Cảm ơn anh/chị.
                ";

                var kq = mail1.sendOutlookMeeting(mail);
            }
            
           
            return true;
        }

    }
}
