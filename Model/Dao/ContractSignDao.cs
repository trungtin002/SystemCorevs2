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
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Diagnostics.Contracts;
using System.IO;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Net.PeerToPeer;
using System.CodeDom;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.Crypto.Agreement;

namespace Model.Dao
{
    public class ContractSignDao
    {
        DataAccess db = null;
        public ContractSignDao()
        {
            db = new DataAccess();
        }
        public ContractSign ViewDetail(long id)
        {
            return db.ContractSigns.FirstOrDefault(x => x.ID == id);
        }
        public long Insert(ContractSign item, string user)
        {
            try
            {
                var existingCodes = db.ContractSigns.Select(x => x.Code);
                Random random = new Random();
                item.CreateDate = DateTime.Now;
                item.CreateBy = user;
                item.Status = "Active";
                do
                {
                    item.Code = random.Next(10000, 100000);
                } while (existingCodes.Contains(item.Code));

                db.ContractSigns.Add(item);
                db.SaveChanges();
                SendMail(item.ID, "[SYSTEM CONTRACT] Đơn Trình Ký Hợp Đồng");
                return item.ID;
            }
            catch { return 0; }
        }
        public bool UpdateApprove1(long id, bool yesno, string note1)
        {
            try
            {
                if (!yesno && string.IsNullOrEmpty(note1)) 
                {
                    return false;
                }
                var temp = db.ContractSigns.Find(id);
                if (!string.IsNullOrEmpty(note1) && note1 != temp.Note1)
                {
                    SendMailNote(id, $"[SYSTEM CONTRACT] {temp.Approve1Name} ghi chú trong đơn trình ký", note1, temp.Approve1Name);
                }
                temp.Approve1 = yesno;
                temp.Note1 = note1;
                temp.Approve1Date = DateTime.Now;
                db.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateApprove2(long id, bool yesno, string note2)
        {
            try
            {
                if (!yesno && string.IsNullOrEmpty(note2))
                {
                    return false;
                }
                var temp = db.ContractSigns.Find(id);
                if (!string.IsNullOrEmpty(note2) && note2 != temp.Note1)
                {
                    SendMailNote(id, $"[SYSTEM CONTRACT] {temp.Approve1Name} ghi chú trong đơn trình ký", note2, temp.Approve2Name);
                }
                temp.Approve2 = yesno;
                temp.Note2 = note2;
                temp.Approve2Date = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateApprove3(long id, bool yesno, string note3)
        {
            try
            {
                if (!yesno && string.IsNullOrEmpty(note3))
                {
                    return false;
                }
                var temp = db.ContractSigns.Find(id);
                if (!string.IsNullOrEmpty(note3) && note3 != temp.Note1)
                {
                    SendMailNote(id, $"[SYSTEM CONTRACT] {temp.Approve1Name} ghi chú trong đơn trình ký", note3, temp.Approve2Name);
                }
                temp.Approve3 = yesno;
                temp.Note3 = note3;
                temp.Approve3Date = DateTime.Now;
                db.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateApprove4(long id, bool yesno, string note4)
        {
            try
            {
                if (!yesno && string.IsNullOrEmpty(note4))
                {
                    return false;
                }
                var temp = db.ContractSigns.Find(id);
                if (!string.IsNullOrEmpty(note4) && note4 != temp.Note1)
                {
                    //SendMailNote(id, $"[SYSTEM CONTRACT] {temp.Approve4Name} ghi chú trong đơn trình ký", note4, temp.Approve4Name);
                }
                temp.Approve4 = yesno;
                temp.Note4 = note4;
                temp.Approve4Date = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateFile(long id, string file, string type)
        {
            try
            {
                var temp = db.ContractSigns.Find(id);
                if (type == "0") { temp.LinkFile0 = file; }
                if (type == "1") { temp.LinkFile1 = file; }
                if (type == "2") { temp.LinkFile2 = file; }
                if (type == "3") { temp.LinkFile3 = file; }
                if (type == "4") { temp.LinkFile4 = file; }
                if (type == "5") { temp.LinkFile5 = file; }
                if (type == "6") { temp.LinkFile6 = file; }
                if (type == "7") { temp.LinkFile7 = file; }
                if (type == "8") { temp.LinkFile8 = file; }

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public string Update(ContractSign item, string user)
        {
            try
            {
                var cate = db.ContractSigns.Find(item.ID);
                var log = new LogHistoryDao();

                log.LogAllChanges("ContractSign", cate.ID.ToString(), cate, item, user);

                cate.CusID = item.CusID;
                cate.ContractForm = item.ContractForm;
                cate.ContractType = item.ContractType;
                cate.DetailOther = item.DetailOther;
                cate.DetailTransation = item.DetailTransation;
                cate.StartDate = item.StartDate;
                cate.EndDate = item.EndDate;
                cate.DateDL = item.DateDL;
                cate.ContractValue = item.ContractValue;
                cate.DurationYear = item.DurationYear;
                cate.RiskLevel = item.RiskLevel;
                cate.MonetaryUnit = item.MonetaryUnit;
                cate.PaymentCondition = item.PaymentCondition;
                cate.ChangeContract = item.ChangeContract;
                cate.NumberOld = item.NumberOld;
                cate.DetailOld = item.DetailOld;
                cate.ContractTerms = item.ContractTerms;
                cate.MainRisks = item.MainRisks;
                cate.LinkFile = item.LinkFile;
                cate.Approve1 = null;
                cate.Approve2 = null;
                cate.Approve3 = null;
                cate.Approve4 = null;
                if (cate.Approve1 == null) { cate.Approve1Name = item.Approve1Name; }
                if (cate.Approve2 == null) { cate.Approve2Name = item.Approve2Name; }
                if (cate.Approve3 == null) { cate.Approve3Name = item.Approve3Name; }
                if (cate.Approve4 == null) { cate.Approve4Name = item.Approve4Name; }

                db.SaveChanges();
                SendMail(cate.ID, "[SYSTEM CONTRACT] Đơn trình ký đã có thay đổi");
                return cate.CreateBy;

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
                var cate = db.ContractSigns.Find(id);
                cate.Status = "Cancel";
                db.SaveChanges();
                return user;
            }
            catch
            {
                return "error";
            }
        }
        public List<Permission> PermissionContract(string per)
        {
            return db.Permissions.Where(x => x.ID.Contains(per)).ToList();
        }
        public IEnumerable<LogHistory1> GetAllHistory(string searchString, string status, int page, int pageSize)
        {
            var model = (from c in db.LogHistories
                         join t in db.ContractSigns on c.TypeID equals t.ID.ToString()
                         join a in db.Users on c.UpdateBy equals a.Username
                         join p in db.Personals on a.CodeID equals p.ID
                         join s in db.CRMCustomers on t.CusID equals s.ID
                         where t.Status != "Cancel" && (c.Type != null && c.Type.Contains("ContractSign"))
                         orderby c.ID descending
                         select new LogHistory1
                         {
                             ID = c.ID,
                             ContractId = t.ID,
                             ContractCode = t.Code,
                             Customer = s.FullName,
                             UpdateBy = c.UpdateBy,
                             ImageUser = p.Image,
                             ColumnName = c.ColumnName,
                             FullName = p.Name,
                             CreateDate = t.CreateDate,
                             UpdateContent = c.NewValue,
                             UpdateDate = c.UpdateDate,
                             OldContent = c.OldValue,
                         }).ToList();

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.ContractCode.ToString() == searchString).ToList();
            }

            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<LogHistory1> UpdateHistory(long Id)
        {
            var model = (from c in db.LogHistories
                         join t in db.ContractSigns on c.TypeID equals t.ID.ToString()
                         where t.Status != "Cancel" && (c.Type != null && c.Type.Contains("ContractSign"))
                         orderby c.ID descending
                         select new LogHistory1
                         {
                             ID = c.ID,
                             ContractId = t.ID,
                             ContractCode = t.Code,
                             UpdateBy = c.UpdateBy,
                             CreateDate = t.CreateDate,
                             UpdateContent = c.NewValue,
                             UpdateDate = c.UpdateDate,
                             OldContent = c.OldValue,
                             ColumnName = c.ColumnName,
                         }).ToList();

            if (Id != 0)
            {
                model = model.Where(x => x.ContractId.Equals(Id)).ToList();
            }

            return model;
        }
        public IEnumerable<ContractSignIndex> ViewListPage(string searchString, string status, int page, int pageSize)
        {
            if (status != "Cancel")
            {

                DateTime homnay = DateTime.Now;
                DateTime ngay60 = homnay.AddDays(60);
                var model = (from t in db.ContractSigns
                             join u in db.Users
                                on t.CreateBy equals u.Username
                             join p in db.Personals
                                on u.CodeID equals p.ID
                             join c in db.CRMCustomers
                                on t.CusID equals c.ID
                             where t.Status != "Cancel"
                             orderby t.ID descending
                             select new ContractSignIndex
                             {
                                 ID = t.ID,
                                 CreateDate = t.CreateDate,
                                 Approve1 = t.Approve1,
                                 Approve2 = t.Approve2,
                                 Approve3 = t.Approve3,
                                 Approve4 = t.Approve4,
                                 CusID = t.CusID,
                                 EndDate = t.EndDate,
                                 StartDate = t.StartDate,
                                 PerID = t.CreateBy,
                                 PerName = p.Name,
                                 Code = t.Code,
                                 PerImg = p.Image,
                                 CusName = c.FullName,
                                 tinhtrang = (t.EndDate < homnay) ? "Expired" : ((t.EndDate < ngay60) ? "Expiring Soon" : "Active"),
                                 LinkFile0 = t.LinkFile0,
                                 Approve1Name = t.Approve1Name,
                                 Approve4Name = t.Approve4Name,
                                 Approve3Name = t.Approve3Name,
                                 Approve2Name = t.Approve2Name,
                             });
                if (!string.IsNullOrEmpty(status))
                {
                    model = model.Where(x => x.tinhtrang == status);
                }
                if (!string.IsNullOrEmpty(searchString))
                {
                    model = model.Where(x => x.CusName.Contains(searchString) || x.PerName.Contains(searchString) || x.PerID == searchString || x.Code.ToString() == searchString);
                }
                return model.ToPagedList(page, pageSize);
            }
            else
            {
                var model = (from t in db.ContractSigns
                             join u in db.Users
                                on t.CreateBy equals u.Username
                             join p in db.Personals
                                on u.CodeID equals p.ID
                             join c in db.CRMCustomers
                                on t.CusID equals c.ID
                             where t.Status == "Cancel"
                             orderby t.ID descending
                             select new ContractSignIndex
                             {
                                 ID = t.ID,
                                 CreateDate = t.CreateDate,
                                 Approve1 = t.Approve1,
                                 Approve2 = t.Approve2,
                                 Approve3 = t.Approve3,
                                 Approve4 = t.Approve4,
                                 CusID = t.CusID,
                                 EndDate = t.EndDate,
                                 StartDate = t.StartDate,
                                 PerID = t.CreateBy,
                                 PerName = p.Name,
                                 PerImg = p.Image,
                                 CusName = c.Name,
                                 Code = t.Code,
                                 tinhtrang = "Cancel",
                                 LinkFile0 = t.LinkFile0,
                                 Approve1Name = t.Approve1Name,
                                 Approve4Name = t.Approve4Name,
                                 Approve3Name = t.Approve3Name,
                                 Approve2Name = t.Approve2Name,
                             });

                if (!string.IsNullOrEmpty(searchString))
                {
                    model = model.Where(x => x.CusName.Contains(searchString) || x.PerName.Contains(searchString) || x.PerID == searchString || x.Code.ToString() == searchString);
                }
                return model.ToPagedList(page, pageSize);
            }

        }
        public byte[] AddFooterToPdf(byte[] inputPdfPath, string noidung)
        {
            using (var ms = new MemoryStream())
            {
                var reader = new PdfReader(inputPdfPath);
                using (var stamper = new PdfStamper(reader, ms))
                {
                    int totalPages = reader.NumberOfPages;
                    var content = stamper.GetOverContent(totalPages);
                    // Load font Times New Roman từ máy tính
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf"); // Hoặc "timesnewroman.ttf" tùy máy
                    BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    Font font = new Font(baseFont, 6);
                    // Vị trí ghi footer
                    ColumnText.ShowTextAligned(
                        content,
                        Element.ALIGN_LEFT,
                        new Phrase(noidung, font),
                        40, 20, 0
                    );
                    int lastPage = reader.NumberOfPages;
                    PdfContentByte canvas = stamper.GetOverContent(lastPage); // Lấy content layer trên cùng của trang cuối

                    stamper.Close();
                }
                reader.Close();
                return ms.ToArray();
            }
        }
        public bool SendMail(long id, string subject)
        {
            try
            {
                var model = (from c in db.ContractSigns
                             join f in db.Users on c.CreateBy equals f.Username 
                             join s in db.CRMCustomers on c.CusID equals s.ID
                             where c.ID == id
                             select new ContractSignEmail
                             {
                                 ID = c.ID,
                                 UserName = f.FullName,
                                 CCEmail = f.Email,
                                 Approve1Name = c.Approve1Name,
                                 Approve2Name = c.Approve2Name,
                                 Approve3Name = c.Approve3Name,
                                 Approve4Name = c.Approve4Name,
                                 App1Email = "",
                                 App2Email = "",
                                 App3Email = "",
                                 App4Email = "",
                                 TypeContract = c.ContractType,
                                 Customer = s.FullName,
                                 DateDL = c.DateDL,
                                 Code = c.Code,
                             }).FirstOrDefault();
               
                var emailSend = new HashSet<string>();
                var user = new UserDao();

                model.App1Email = user.ViewDetail(model.Approve1Name).Email;
                model.App2Email = user.ViewDetail(model.Approve2Name).Email;
                if(model.Approve3Name != null)
                    model.App3Email = user.ViewDetail(model.Approve3Name).Email;
                if (model.Approve4Name != null)
                    model.App4Email = user.ViewDetail(model.Approve4Name).Email;

                if (!string.IsNullOrEmpty(model.App1Email)) emailSend.Add(model.App1Email);
                if (!string.IsNullOrEmpty(model.App2Email)) emailSend.Add(model.App2Email);
                if (!string.IsNullOrEmpty(model.App3Email)) emailSend.Add(model.App3Email);
                if (!string.IsNullOrEmpty(model.App4Email)) emailSend.Add(model.App4Email);
               
                var emailListString = string.Join(",", emailSend);


                string type = null;
                if(model.TypeContract == 1)
                {
                    type = "Nguyên tắc";
                }else if (model.TypeContract == 2)
                {
                    type = "Mua bán";
                }else if(model.TypeContract == 3)
                {
                    type = "Khuôn";
                }else if(model.TypeContract == 4){
                    type = "Khác";
                }
                var mail = new SendEmail();
                var body = $@"
                    <p>Dear all,</p>
                    <p>Phòng Kinh Doanh có Đơn Trình Ký Hợp Đồng với mã số <strong>{model.Code}</strong> ( https://system.pte.vn/ContractSign/Edit/{model.ID} ) như sau:</p>
                    <ul>
                        <li>- Khách hàng: 
                            <span style='color:deepskyblue;'>{model.Customer}</span>
                        </li>
                        <li>- Loại hợp đồng: 
                            <span style='color:deepskyblue;'>{type}</span>
                        </li>
                        <li>- Deadline: 
                            <span style='color:deepskyblue;'>{model.DateDL.ToString("dd/MM/yyyy")}</span>
                        </li>
                        
                    </ul>
                    <p>Liên hệ Sales PIC nếu cần thêm thông tin: 
                        
                        <span style='color:deepskyblue;'>{model.UserName} - email:{model.CCEmail}</span>
                    </p>";

                 mail.SendEmailHTML(emailListString, model.CCEmail, subject, body); 


                return true;
            }
            catch (Exception ex) { return false; }
        }
        public bool SendMailNote(long id, string subject, string note, string ApproveName)
        {
            try
            {


                var model = (from c in db.ContractSigns
                             join u in db.Users on c.CreateBy equals u.Username 
                             join s in db.CRMCustomers on c.CusID equals s.ID 
                             select new ContractSignEmail
                             {
                                 ID = c.ID,
                                 CCEmail = u.Email,
                                 UserName = u.Username,
                                 Customer = s.FullName,
                                 Code = c.Code,
                             }).ToList();
                var item = model.FirstOrDefault(x => x.ID == id);
                var mail = new SendEmail();
                var body = $@"
                    <p>Dear {item.UserName},</p>
                    <p>Thắc mắc của <strong>{ApproveName}</strong> về đơn trình ký hợp đồng có mã số <strong>{item.Code}</strong> ( https://system.pte.vn/ContractSign/Edit/{item.ID} ) và khách hàng <strong>{item.Customer}</strong>: </p>
                    <p>{note}</p>";
                mail.SendEmailHTML(item.CCEmail, item.CCEmail, subject, body);
                return true;
            }
            catch (Exception ex) { return false; }
        }
    }
}
