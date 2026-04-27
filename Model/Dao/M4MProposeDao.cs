using iTextSharp.text.pdf.codec;
using Model.Code;
using Model.EF;
using Model.View;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;


namespace Model.Dao
{
    public class M4MProposeDao
    {
        DataAccess db = null;
        public M4MProposeDao() { db = new DataAccess(); }
        public M4MPropose FindPropose(long proposeId)
        {
            return db.M4MProposes.Find(proposeId);
        }
        public bool CreatePropose(string content, long perGroup, long requestId, string user)
        {
            var request = db.M4MRequests.Find(requestId);
            if (request.Approve3 == null)
            {
                if (!string.IsNullOrEmpty(content))
                {
                    var propose = new M4MPropose();
                    propose.ContentPropose = content;
                    propose.PerGroupID = perGroup;
                    propose.RequestID = requestId;
                    propose.CreateDate = DateTime.Now;
                    propose.CreateBy = user;
                    propose.Status = true;
                    db.M4MProposes.Add(propose);
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

        }
        public bool DeletePropose(long proposeId)
        {
            var propose = db.M4MProposes.FirstOrDefault(x => x.ID == proposeId);
            propose.Status = false;
            db.SaveChanges();
            return true;
        }
        public bool AddTask(Task item, long proposeId, string user, long requestId)
        {
            try
            {
                var request = db.M4MRequests.Find(requestId);
                if (request.Approve3 == null)
                {
                    var propose = db.M4MProposes.Find(proposeId);
                    if (propose.AcceptQA == true)
                    {
                        DateTime homnay = DateTime.Now;

                        if (item.StartDate == null)
                        { item.StartDate = DateTime.Now; }
                        else
                        {
                            if (item.StartDate.Value.Hour == 0 && item.StartDate.Value.Minute == 0)
                            { item.StartDate = item.StartDate.Value.AddHours(8); }
                        }
                        if (item.Deadline < DateTime.Now)
                        { item.Deadline = DateTime.Now.AddHours(-homnay.Hour).AddMinutes(-homnay.Minute).AddSeconds(-homnay.Second).AddDays(3).AddHours(8); }
                        else
                        {
                            if (item.Deadline.Hour == 0 && item.Deadline.Minute == 0)
                            { item.Deadline = item.Deadline.AddHours(8); }
                        }
                        var dao = new TaskDao();
                        item.CreateBy = user;
                        item.CreateDate = DateTime.Now;
                        item.LinkType = "4M";
                        item.LinkID = proposeId;
                        item.LinkID2 = requestId;
                        item.Refuse = false;
                        item.Finish = false;
                        item.Canceled = false;
                        if (item.LogDL == "0")
                        { item.LogDL = null; }
                        bool result1 = dao.Insert(item);
                        if (result1)
                        { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }

                        if (item.LogDL == "D30")
                        {
                            for (int i = 1; i <= 30; i++)
                            {
                                item.StartDate = item.StartDate.Value.AddDays(1);
                                item.Deadline = item.Deadline.AddDays(1);
                                bool result = dao.Insert(item);
                                if (result)
                                { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                            }
                        }
                        if (item.LogDL == "W04")
                        {
                            for (int i = 1; i <= 4; i++)
                            {
                                item.StartDate = item.StartDate.Value.AddDays(7);
                                item.Deadline = item.Deadline.AddDays(7);
                                bool result = dao.Insert(item);
                                if (result)
                                { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                            }
                        }
                        if (item.LogDL == "M12")
                        {
                            for (int i = 1; i <= 12; i++)
                            {
                                item.StartDate = item.StartDate.Value.AddMonths(1);
                                item.Deadline = item.Deadline.AddMonths(1);
                                bool result = dao.Insert(item);
                                if (result)
                                { new NotificationDao().Insert(item.Owner, "Nhiệm Vụ mới", "Bạn nhận được nhiệm vụ mới với chủ đề: " + item.Subject, "../../Task/Edit/" + item.ID, 1); }
                            }
                        }
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool DeleteTask(long taskId)
        {

            var task = db.Tasks.FirstOrDefault(x => x.ID == taskId);
            task.Canceled = true;
            db.SaveChanges();
            return true;
        }
        public bool AccpectQA(long id, bool accpect)
        {
            var propose = db.M4MProposes.FirstOrDefault(x => x.ID == id);
            propose.AcceptQA = accpect;
            db.SaveChanges();
            return true;
        }
        public IEnumerable<M4MProposeIndex> GetAllIndex(long requestId)
        {

            var model = (from q in db.M4MProposes
                         join g in db.PersonalGroups on q.PerGroupID equals g.ID
                         join r in db.M4MRequests on q.RequestID equals r.ID into ff
                         from r in ff.DefaultIfEmpty()
                         join u in db.Users on q.CreateBy equals u.Username into uu
                         from u in uu.DefaultIfEmpty()
                         join p in db.Personals on u.CodeID equals p.ID into pp
                         from p in pp.DefaultIfEmpty()
                         where q.Status && r.ID == requestId
                         select new M4MProposeIndex
                         {
                             ID = q.ID,
                             PerGroupID = q.PerGroupID,
                             ContentPropose = q.ContentPropose,
                             RequestID = q.RequestID,
                             GroupName = g.Name,
                             AcceptQA = q.AcceptQA,
                             CreateName = u.FullName,
                             CreateImg = p.Image,
                             CreateCode = u.CodeID,
                             CreateDate = q.CreateDate,
                             Tasks = db.Tasks
                                 .Where(t => t.LinkID == q.ID && t.LinkType == "4M" && !t.Canceled)
                                 .Select(t => new TaskViewModel
                                 {
                                     Id = t.ID,
                                     Content = t.Subject,
                                     Owner = t.Owner,
                                     ExecuteDate = t.StartDate,
                                     Deadline = t.Deadline
                                 }).ToList()
                         }).ToList();
            return model;
        }
        public IEnumerable<M4MProposeViewModel> GetAllR(long requestId)
        {
            var proposes = (from q in db.M4MProposes
                            join r in db.M4MRequests on q.RequestID equals r.ID
                            where q.Status && r.ID == requestId && q.PerGroupID == null
                            select new M4MProposeViewModel
                            {

                                ID = q.ID,
                                PerGroupID = q.PerGroupID.Value,
                                ContentPropose = q.ContentPropose,
                                RequestID = q.RequestID,

                            }).ToList();

            return proposes;
        }
        public IEnumerable<TaskView1> GetExperiment(long requestId)
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.Tasks
                         where a.LinkType == "4M" && a.LinkID2 == requestId
                         orderby a.ID descending
                         select new TaskView1
                         {
                             ID = a.ID,
                             Description = a.Description,
                             CreateBy = a.CreateBy,
                             Subject = a.Subject,
                             CreateDate = a.CreateDate,
                             FinishDate = a.FinishDate,
                             Finish = a.Finish,
                             Owner = a.Owner,
                             Deadline = a.Deadline,
                             Refuse = a.Refuse,
                             Canceled = a.Canceled,
                             Paused = a.Paused,
                             Rate = a.Rate,
                             listTag = a.Tag,
                             LogDL = a.LogDL,
                             Imqualified = a.Imqualified,
                             Status = (a.FinishDate == null && a.Deadline < homnay) ? 0 : ((a.FinishDate == null && a.Deadline > homnay) ? 1 : ((a.FinishDate != null && a.FinishDate > a.Deadline) ? 2 : 3)),
                         });
            return model;
        }
        public IEnumerable<M4MProposeViewModel> GetAll(long requestId, string user, long perGroup)
        {
            var request = db.M4MRequests.FirstOrDefault(r => r.ID == requestId);
            if (request == null || string.IsNullOrWhiteSpace(request.PerGroup))
            {
                return new List<M4MProposeViewModel>();
            }
            List<long> groupIds = request.PerGroup
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id =>
                {
                    long result;
                    return long.TryParse(id.Trim(), out result) ? result : -1;
                })
                .Where(id => id > 0)
                .ToList();

            var questions = (from q in db.M4MProposes
                             join g in db.PersonalGroups on q.PerGroupID equals g.ID
                             join r in db.M4MRequests on q.RequestID equals r.ID into ff
                             from r in ff.DefaultIfEmpty()
                             where groupIds.Contains(q.PerGroupID.Value) && q.Status && r.ID == requestId
                             select new M4MProposeViewModel
                             {

                                 ID = q.ID,
                                 PerGroupID = q.PerGroupID.Value,
                                 ContentPropose = q.ContentPropose,
                                 RequestID = q.RequestID,

                             }).ToList();

            return questions;
        }
        public bool SendMail(long id, string subject)
        {
            try
            {
                var request = new M4MRequestDao().ViewDetail(id);
                var CustomerName = request.CustomerID != 0 ? new CRMCustomerDao().ViewDetail(request.CustomerID).Name : "N/A";
                var Item = request.ItemID != "N/A" ? new ItemDao().ViewDetail(request.ItemID).Name : "";

                var perGroup = (request.PerGroup1 ?? "")
                   .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(x => x.Trim())
                   .ToList();
                string emailString = new UserDao().GetAllEmail(perGroup);
                var email = new UserDao().ViewDetail2(request.CreateBy);
                var fromText = request.FromChange == "1" ? "Nội bộ"
                    : request.FromChange == "2" ? "Bên ngoài"
                    : "Không xác định";
                var typeText = request.ChangeType == "1" ? "Máy móc"
                    : request.ChangeType == "2" ? "NVL"
                    : request.ChangeType == "3" ? "Phương pháp"
                    : "Không xác định";
                var mail = new SendEmail();
                var body = $@"
                <p>Kính gửi các anh/chị,</p>
                <p>Phòng QAQC (QMS) xin thông báo đến các anh/chị về việc áp dụng các thay đổi theo Phiếu 4M + 1E sau:</p>

                <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Arial; font-size: 14px;'>
                    <thead>
                        <tr style='background-color: #f2f2f2;'>
                            <th>Ngày lập phiếu</th>
                            <th>Mã số</th>
                            <th>Người lập</th>
                            <th>Loại thay đổi</th>
                            <th>Hạng mục thay đổi</th>
                            <th>Mã/Tên sản phẩm</th>
                            <th>Khách hàng</th>
                            <th>Nội dung chi tiết</th>
                            <th>Ngày bắt đầu thay đổi</th>
                            <th>Phê duyệt</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>{request.CreateDate.ToString("dd/MM/yyyy")}</td>
                            <td>{request.ID}</td>
                            <td>{request.CreateBy}</td>
                            <td>{fromText}</td>
                            <td>{typeText}</td>
                            <td>{request.ItemID}-{Item}</td>
                            <td>{CustomerName}</td>
                            <td>
                                {request.ChangeBefore}<br/>
                                sang {request.ChangeAfter}<br/>
                                ⇒ {request.ChangeReason}
                            </td>
                            <td>{request.ExpectedDate.Value.ToString("dd/MM/yyyy")}</td>
                            <td>{request.Judge}</td>
                        </tr>
                    </tbody>
                </table>
                ";

                mail.SendEmailHTML(emailString, email.Email, subject, body);


                return true;
            }
            catch { return false; }
        }
    }
}
