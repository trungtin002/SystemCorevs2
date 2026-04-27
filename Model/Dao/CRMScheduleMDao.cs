using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Model.Code;
using Model.EF;
using Model.View;
using PagedList;
using static iTextSharp.text.pdf.events.IndexEvents;

namespace Model.Dao
{
    public class CRMScheduleMDao
    {
        DataAccess db = null;
        public CRMScheduleMDao()
        {
            db = new DataAccess();
        }
        public CRMScheduleM ViewDetail(long id)
        {
            return db.CRMScheduleMs.Find(id);
        }

        public long Insert(CRMScheduleM entity, string user, HttpPostedFileBase LinkFile)
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            string folder = "~/Data/CRMScheduleM";

            string fileBeforeName = SaveUploadedFile(LinkFile, folder);
            if (!string.IsNullOrEmpty(fileBeforeName))
                entity.LinkFile = $"{folder.Replace("~", "")}/{fileBeforeName}";
            db.CRMScheduleMs.Add(entity);
            db.SaveChanges();
            SendMail(entity.ID, "[SYSTEM PTE] CÔNG TÁC TIẾP ĐÓN VÀ CHĂM SÓC KHÁCH HÀNG");
            return entity.ID;
        }
        public bool Update(CRMScheduleM en, HttpPostedFileBase LinkFile)
        {
            try
            {
                var item = db.CRMScheduleMs.Find(en.ID);
                item.Name = en.Name;
                item.IDCon = en.IDCon;
                item.IDPIC = en.IDPIC;
                item.Date1 = en.Date1;
                item.Note = en.Note;
                item.Location = en.Location;
                item.Website = en.Website;
                item.Time = en.Time;
                item.PCustomer = en.PCustomer;
                item.Gift = en.Gift;
                item.BookRes = en.BookRes;
                item.BookDish = en.BookDish;

                item.Customer1 = en.Customer1;
                item.Note1 = en.Note1;
                item.Customer2 = en.Customer2;
                item.Note2 = en.Note2;
                item.Customer3 = en.Customer3;
                item.Note3 = en.Note3;
                item.Customer4 = en.Customer4;
                item.Note4 = en.Note4;
                item.Customer5 = en.Customer5;
                item.Note5 = en.Note5;
                item.Customer6 = en.Customer6;
                item.Note6 = en.Note6;

                item.Employee1 = en.Employee1;
                item.Task1 = en.Task1;
                item.Employee2 = en.Employee2;
                item.Task2 = en.Task2;
                item.Employee3 = en.Employee3;
                item.Task3 = en.Task3;
                item.Employee4 = en.Employee4;
                item.Task4 = en.Task4;
                item.Employee5 = en.Employee5;
                item.Task5 = en.Task5;
                item.Employee6 = en.Employee6;
                item.Task6 = en.Task6;
                item.Employee7 = en.Employee7;
                item.Task7 = en.Task7;
                item.Employee8 = en.Employee8;
                item.Task8 = en.Task8;
                item.Employee9 = en.Employee9;
                item.Task9 = en.Task9;
                item.Employee10 = en.Employee10;
                item.Task10 = en.Task10;

                if(LinkFile != null)
                {
                    string folder = "~/Data/CRMScheduleM";

                    string fileBeforeName = SaveUploadedFile(LinkFile, folder);
                    if (!string.IsNullOrEmpty(fileBeforeName))
                        item.LinkFile = $"{folder.Replace("~", "")}/{fileBeforeName}";
                }

                db.SaveChanges();
                SendMail(en.ID, "[SYSTEM PTE] CẬP NHẬT CÔNG TÁC TIẾP ĐÓN VÀ CHĂM SÓC KHÁCH HÀNG");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<ScheduleM01> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = (from a in db.CRMScheduleMs
                         join b in db.CRMContacts
                             on a.IDCon equals b.ID
                         join c in db.CRMCustomers
                         on b.IDCus equals c.ID
                         orderby a.ID descending
                         select new ScheduleM01
                         {
                             ID = a.ID,
                             CustomerName = c.Name,
                             Date1 = a.Date1,
                             Action = a.Name,
                             ContactName = b.Name,
                             IDPIC = a.IDPIC,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CustomerName.Contains(searchString) || x.IDPIC.Contains(searchString) || x.ContactName.Contains(searchString));
            }

            return model.ToPagedList(page, pageSize);
        }
        public string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder )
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
        public bool SendMail(long id , string subject)
        {
            var model = ViewDetail(id);
            var user = new UserDao().ViewDetail(model.CreateBy);
            var usernames = new List<string>();
            var employees = new[]
            {
                model.Employee1,
                model.Employee2,
                model.Employee3,
                model.Employee4,
                model.Employee5,
                model.Employee6,
                model.Employee7,
                model.Employee8,
                model.Employee9,
                model.Employee10
            };

            foreach (var emp in employees)
            {
                if (!string.IsNullOrWhiteSpace(emp))
                    usernames.Add(emp.Trim());
               
            }
            usernames.Add(model.IDPIC);
            var attends = new UserDao().GetListAllUser(usernames);
            var mail1 = new SendEmail();
            meetingMail mail = new meetingMail();

            mail.FromMail = user.Email;
            mail.EndDate = model.Time.AddHours(1);
            mail.StartDate = model.Time;
            mail.Location = model.Location;

            mail.Subject = subject ;
            mail.UID = "PTEMEET" + id;
            mail.Method = "REQUEST";
            foreach (var item in attends)
            {
                mail.Email = item.Email;
                mail.Name = item.Email;
                mail.Body = $@"
                
                Kính gửi {item.FullName},<br/>
                Hệ thống xin thông báo về <strong style = 'color:blue'>CÔNG TÁC TIẾP ĐÓN VÀ CHĂM SÓC KHÁCH HÀNG</strong>
                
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
