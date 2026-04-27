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

namespace Model.Dao
{
    public class TicketITDao
    {
        DataAccess db = null;
        public TicketITDao()
        {
            db = new DataAccess();
        }
        public TicketIT ViewDetail(long id)
        {
            return db.TicketITs.Find(id);
        }
        public long Insert(TicketIT item, string user)
        {
            try
            {
                item.Status = "Open";
                item.CreateDate = DateTime.Now;
                item.CreateBy = user;
                item.SupportTime = 0;
                db.TicketITs.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch { return 0; }
        }

        public string SupporterUpdate(TicketIT item, string user)
        {
            try
            {
                var cate = db.TicketITs.Find(item.ID);
                if (String.IsNullOrEmpty(cate.Supporter))
                {
                    cate.Supporter = user;
                }
                if (cate.Supporter == user)
                {
                    cate.SupportNote = item.SupportNote;
                    cate.Status = item.Status;
                    cate.PromisedTime = item.PromisedTime;
                    cate.RootCause = item.RootCause;
                    cate.SupportTime = item.SupportTime;
                    cate.Feedback = item.Feedback;
                    db.SaveChanges();
                    return cate.Supporter;
                }
                else { return "error"; }
            }
            catch
            {
                return "error";
            }
        }
        public string CreaterUpdate(TicketIT item, string user)
        {
            try
            {
                var cate = db.TicketITs.Find(item.ID);
                if (cate.Status != "Solved")
                {
                    cate.Decription = item.Decription;
                    cate.RequestType = item.RequestType;
                    cate.UploadImg = item.UploadImg;
                    cate.ContactInfo = item.ContactInfo;
                    cate.Location = item.Location;
                    db.SaveChanges();
                    return user;
                }
                else { return "error"; }
            }
            catch
            {
                return "error";
            }
        }
        public string CreaterCancel(long id, string user)
        {
            try
            {
                var cate = db.TicketITs.Find(id);
                if (cate.Status != "Solved")
                {
                    cate.Status = "Cancel";
                    db.SaveChanges();
                    return user;
                }
                else { return "error"; }
            }
            catch
            {
                return "error";
            }
        }
        public string SupporterTicked(long idticket, string user)
        {
            try
            {
                var cate = db.TicketITs.Find(idticket);
                if (cate.Status != "Solved")
                {
                    cate.Supporter = user;
                    cate.SupportHistory = "ngày " + DateTime.Today.ToString("dd/MM/yy") + "" + user + " tick,";
                    db.SaveChanges();
                    return user;
                }
                else { return "error"; }
            }
            catch
            {
                return "error";
            }
        }
        public string UpdateRequestType(long idticket, string loai)
        {
            try
            {
                var cate = db.TicketITs.Find(idticket);
                cate.RequestType = loai;
                db.SaveChanges();
                return "OK";
            }
            catch
            {
                return "error";
            }
        }

        public IEnumerable<TicketITIndex> ViewListPage(string searchString, string typer, string status, int page, int pageSize)
        {
            var model = (from t in db.TicketITs
                         join p in db.Personals
                             on t.CreateBy equals p.ID
                         join gr in db.PersonalGroups
                          on p.GroupID equals gr.ID
                         orderby t.CreateDate descending
                         select new TicketITIndex
                         {
                             ID = t.ID,
                             CreateDate = t.CreateDate,
                             CreateBy = t.CreateBy,
                             CreateDeptName = gr.Name,
                             CreateImg = p.Image,
                             CreateName = p.Name,
                             Decription = t.Decription,
                             PromisedTime = t.PromisedTime,
                             RequestType = t.RequestType,
                             Status = t.Status,
                             Supporter = t.Supporter,
                             Feedback = t.Feedback,
                         });
            if (!string.IsNullOrEmpty(status))
            {
                model = model.Where(x => x.Status == status);
            }
            if (!string.IsNullOrEmpty(typer))
            {
                model = model.Where(x => x.RequestType == typer);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CreateBy.Contains(searchString) || x.CreateName.Contains(searchString) || x.Supporter.Contains(searchString) || x.CreateDeptName.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<TicketITReport1> Report1( int thang, int nam)
        {
            DateTime ngay1 = Convert.ToDateTime(thang + "/1/" + nam);
            DateTime ngay2 = ngay1.AddMonths(1);

            var model = (from t in db.TicketITs
                         join p in db.Personals
                             on t.CreateBy equals p.ID
                         join gr in db.PersonalGroups
                          on p.GroupID equals gr.ID
                          where t.Status== "Solved" && t.CreateDate>=ngay1 && t.CreateDate<ngay2
                         orderby t.CreateDate
                         select new TicketITReport1
                         {
                             ID = t.ID,
                             CreateDate = t.CreateDate,
                             CreateBy = t.CreateBy,
                             CreateDeptName = gr.Name,                            
                             Decription = t.Decription,                            
                             RequestType = t.RequestType,
                             Status = t.Status,
                             Supporter = t.Supporter,
                             Feedback = t.Feedback,
                             SupportTime=t.SupportTime,
                         });
            return model.ToList();

        }
    }

}
