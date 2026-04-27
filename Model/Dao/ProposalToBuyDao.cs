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
using System.Data.Entity.Core.Objects;

namespace Model.Dao
{
    public class ProposalToBuyDao
    {
        DataAccess db = null;
        public ProposalToBuyDao()
        {
            db = new DataAccess();
        }
        public long Insert(ProposalToBuy item, string userName)
        {
            item.CreateDate = DateTime.Now;
            if (item.LimitedDate < DateTime.Now)
                item.LimitedDate = DateTime.Now.AddDays(7);
            item.CreateBy = userName;
            item.Urgent = false;
            db.ProposalToBuys.Add(item);
            db.SaveChanges();

            return item.ID;
        }
        public long HODInsert(ProposalToBuy item, string userName)
        {
            item.CreateDate = DateTime.Now;
            if (item.LimitedDate < DateTime.Now)
                item.LimitedDate = DateTime.Now.AddDays(7);
            item.CreateBy = userName;
            item.HODApproval = true;
            item.HODDate = DateTime.Now;
            item.NameApproval1 = userName;
            db.ProposalToBuys.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public long PGDInsert(ProposalToBuy item, string userName)
        {
            item.CreateDate = DateTime.Now;
            if (item.LimitedDate < DateTime.Now)
                item.LimitedDate = DateTime.Now.AddDays(7);
            item.CreateBy = userName;
            item.HODApproval = true;
            item.HODDate = DateTime.Now;
            item.NameApproval1 = userName;
            item.BGDApproval = true;
            item.BGDDate = DateTime.Now;
            item.NameApproval = userName;
            db.ProposalToBuys.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public long BOSSInsert(ProposalToBuy item, string userName)
        {
            item.CreateDate = DateTime.Now;
            if (item.LimitedDate < DateTime.Now)
                item.LimitedDate = DateTime.Now.AddDays(7);
            item.CreateBy = userName;
            item.BOSSApproval = true;
            item.BOSSDate = DateTime.Now;
            item.NameApproval3 = userName;
            db.ProposalToBuys.Add(item);
            db.SaveChanges();

            return item.ID;
        }
        public bool BOSSUpdate(ProposalToBuy item, string userName)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                
                if(cate.BOSSApproval1==false  && item.BOSSApproval1==true)
                { cate.NameApproval3 = userName; cate.BOSSDate = DateTime.Now; }
                if (cate.BOSSApproval == false && item.BOSSApproval==true)
                { cate.NameApproval4 = userName; cate.BOSSDate2 = DateTime.Now; }
                cate.BOSSApproval = item.BOSSApproval;
                cate.BOSSApproval1 = item.BOSSApproval1;
                cate.Urgent = item.Urgent;
                cate.Confirm = item.Confirm;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool UpdateNVMHP(long id, string nvmh)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(id);
                cate.PurName = nvmh;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        
        public bool ApprovalBuy(ProposalToBuy item, string userName)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval1 == false && item.BOSSApproval1 == true)
                { cate.NameApproval3 = userName; cate.BOSSDate = DateTime.Now; }              
                cate.BOSSApproval1 = item.BOSSApproval1;
                cate.Confirm = item.Confirm;
                db.SaveChanges();
                return true;
            }
            catch 
            {
                return false;
            }
        }
        public bool ApprovalPrice(ProposalToBuy item, string userName)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval == false && item.BOSSApproval == true)
                { cate.NameApproval4 = userName; cate.BOSSDate2 = DateTime.Now; }
                cate.BOSSApproval = item.BOSSApproval;
                cate.Confirm = item.Confirm;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool PDUpdate(ProposalToBuy item, string userName)
        {
            try
            {

                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval1 == true)
                {
                    if (cate.PDApproval == false && item.PDApproval==true)
                    { 
                        cate.NameApproval2 = userName;
                        cate.PURDate = DateTime.Now;
                    }
                    cate.LimitedDate = item.LimitedDate;
                    cate.PDApproval = item.PDApproval;                                      
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch
            {
                return false;
            }

        }
        public bool HistoryUpdate(long id, string text)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(id);
                    cate.LimitedHistory = cate.LimitedHistory+", "+ text;
                    db.SaveChanges();
                    return true;
            }
            catch
            {
                return false;
            }

        }
        public bool HODUpdate(ProposalToBuy item, string userName)
        {
            try
            {

                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval == false)
                {
                    if (cate.HODApproval == false && item.HODApproval == true)
                    {                        
                        cate.NameApproval1 = userName;
                        cate.HODDate = DateTime.Now;
                    }
                    cate.HODApproval = item.HODApproval;
                    cate.Urgent = item.Urgent;
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch (Exception)
            {
                return false;
            }

        }
       
        public bool BGDUpdate(ProposalToBuy item, string userName)
        {
            try
            {

                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BGDApproval == false)
                {
                    cate.BGDApproval = item.BGDApproval;
                    cate.NameApproval = userName;
                    cate.BGDDate = DateTime.Now;
                    cate.Urgent = item.Urgent;
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch
            {
                return false;
            }

        }
        public bool CreaterUpdate(ProposalToBuy item)
        {
            try
            {

                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BGDApproval == false)
                {
                    cate.Reason = item.Reason;
                    cate.LimitedDate2 = item.LimitedDate2;
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch 
            {
                return false;
            }

        }
        public bool StaffUpdate(ProposalToBuy item,string user)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval == false)
                {
                    cate.Reason = item.Reason;
                    if (cate.LimitedDate != item.LimitedDate) { cate.LimitedHistory = cate.LimitedHistory + " edit limitdate" + item.LimitedDate + " by "+user +", " ; }
                    cate.LimitedDate = item.LimitedDate;
                    
                    db.SaveChanges();
                    return true;
                }
                else { return false; }
            }
            catch (Exception)
            {
                return false;
            }

        }
        public int CountListPageBGD(string manv)
        {
            try
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true && p.BGDApproval == false && p.BOSSApproval1 == false && pg.Sep3 == manv
                             select new Dropdownlist5
                             {
                                 ID = p.ID,
                             });

                return model.Count();
            }
            catch { return 0; }          
        }
        public int CountListPageTBP(string manv)
        {
            try
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true &&  p.BOSSApproval == false && pg.Sep2 == manv 
                             select new Dropdownlist5
                             {
                                 ID = p.ID,
                             });

                return model.Count();
            }
            catch { return 0; }
        }
        public int CountListPageNV(string user)
        {
            try
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true && p.BOSSApproval == false && p.CreateBy == user
                             select new Dropdownlist5
                             {
                                 ID = p.ID,
                             });

                return model.Count();
            }
            catch { return 0; }
        }
        public int CountListPageGD(string manv)
        {
            try
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true && (p.BGDApproval == true || p.HODApproval == true || p.BOSSApproval1 == true) && p.BOSSApproval == false && pg.Sep4 == manv
                             select new Dropdownlist5
                             {
                                 ID = p.ID,
                             });

                return model.Count();
            }
            catch { return 0; }
        }
        public IEnumerable<ProposalToBuyView1> ViewListPageBGD(string searchString, int page, int pageSize, string manv)
        {

            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true && p.BGDApproval == false && pg.Sep3 == manv && p.BOSSApproval == false
                         orderby p.CreateDate, p.HODApproval descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             nvMH = p.PurName,
                             Urgent=p.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPageTBP(string searchString, int page, int pageSize, string manv)
        {

            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true  && ((pg.Sep2 == manv && p.BOSSApproval == false) ||pe.ID == manv)
                         orderby  p.ID descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             Urgent = p.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPageGD(string searchString, int page, int pageSize, string manv)
        {

            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true &&( p.BGDApproval == true || p.HODApproval==true || p.BOSSApproval1==true )&& p.BOSSApproval == false
                         orderby p.CreateDate, p.BGDApproval descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             nvMH=p.PurName,
                             Urgent = p.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPageNV(string searchString, int page, int pageSize, string user)
        {

            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true && p.CreateBy == user
                         orderby p.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             nvMH = p.PurName,
                             Urgent = p.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH==searchString);
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPage11(string searchString, int page, int pageSize, long deID)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                         on b.DeID equals c.ID
                         where b.DeID == deID
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type = a.Type,
                             FullName = b.FullName,                           
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1=c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BGDApproval=a.BGDApproval,
                             BOSSApproval = a.BOSSApproval,
                             PDApproval=a.PDApproval,
                             BOSSApproval1=a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status=a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPageBPMH(string searchString, int page, int pageSize)
        {

            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true 
                         orderby p.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             nvMH=p.PurName,
                             Urgent = p.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                }
            }
            else
            {
                model = model.Where(x=>x.BOSSApproval==false);
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> SearchAdvance(string user, string tbpduyet, string pgdduyet, string gdduyet, string mhduyet, string gdduyetg, string ngay1, string ngay2, string searchString)
        {       
            var model = (from p in db.ProposalToBuys
                         join u in db.Users
                             on p.CreateBy equals u.Username
                         join pe in db.Personals
                             on u.CodeID equals pe.ID
                         join pg in db.PersonalGroups
                         on pe.GroupID equals pg.ID
                         where p.Status == true 
                         orderby p.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = p.ID,
                             Type = p.Type,
                             FullName = pe.Name,
                             CreateBy = p.CreateBy,
                             Reason = p.Reason,
                             Department = pg.Name,
                             Sep1 = "",
                             Sep2 = "",
                             HODApproval = p.HODApproval,
                             BGDApproval = p.BGDApproval,
                             BOSSApproval = p.BOSSApproval,
                             PDApproval = p.PDApproval,
                             BOSSApproval1 = p.BOSSApproval1,
                             CreateDate = p.CreateDate,
                             Status = p.Status,
                             nvMH = p.PurName,
                             Urgent = p.Urgent,
                         });

                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (tbpduyet != null && tbpduyet != "null")
                    {
                        bool temp = Convert.ToBoolean(tbpduyet);
                        model = model.Where(x => x.HODApproval == temp);
                    }
                    if (pgdduyet != null && pgdduyet != "null")
                    {
                        bool temp = Convert.ToBoolean(pgdduyet);
                        model = model.Where(x => x.BGDApproval == temp);
                    }
                    if (gdduyet != null && gdduyet != "null")
                    {
                        bool temp = Convert.ToBoolean(gdduyet);
                        model = model.Where(x => x.BOSSApproval1 == temp);
                    }
                    if (mhduyet != null && mhduyet != "null")
                    {
                        bool temp = Convert.ToBoolean(mhduyet);
                        model = model.Where(x => x.PDApproval == temp);
                    }
                    if (gdduyetg != null && gdduyetg != "null")
                    {
                        bool temp = Convert.ToBoolean(gdduyetg);
                        model = model.Where(x => x.BOSSApproval == temp);
                    }
                    if (ngay1 != null && ngay1 != "null" && ngay1 != "")
                    {
                        DateTime temp = Convert.ToDateTime(ngay1);
                        model = model.Where(x => x.CreateDate >= temp);
                    }
                    if (ngay2 != null && ngay2 != "null" && ngay2 != "")
                    {
                        DateTime temp = Convert.ToDateTime(ngay2);
                        model = model.Where(x => x.CreateDate <= temp);
                    }
                    if (!string.IsNullOrEmpty(searchString))
                    {
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH.Contains(searchString));
                    }         
                }
  
            return model.ToList();

        }
        public IEnumerable<ProposalToBuyView1> ViewListDepartment(string searchString, int page, int pageSize, string user)
        {
            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                             on b.DeID equals c.ID
                         where (c.Sep1 == user || c.Sep2 == user) && a.Status == true 
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type = a.Type,
                             FullName = b.FullName,
                             CreateBy = a.CreateBy,
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1 = c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BGDApproval = a.BGDApproval,
                             BOSSApproval = a.BOSSApproval,
                             PDApproval = a.PDApproval,
                             BOSSApproval1 = a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPageDepartment(string searchString, int page, int pageSize, string user)
        {
            DateTime tempday = Convert.ToDateTime("2/20/2020");
            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                             on b.DeID equals c.ID
                         where (c.Sep1 == user || c.Sep2 == user) && a.Status==true && a.BOSSApproval==false && a.CreateDate>=tempday
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type = a.Type,
                             FullName = b.FullName,
                             CreateBy = a.CreateBy,
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1 = c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BGDApproval = a.BGDApproval,
                             BOSSApproval = a.BOSSApproval,
                             PDApproval = a.PDApproval,
                             BOSSApproval1 = a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                }
            }
            return model.ToPagedList(page, pageSize);

        }
      
        public IEnumerable<ProposalToBuyView1> ViewListPage12(string searchString, int page, int pageSize)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                         on b.DeID equals c.ID
                         where (a.HODApproval == true || a.BGDApproval == true) && a.Status==true
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type = a.Type,
                             CreateBy=a.CreateBy,
                             FullName = b.FullName,
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1 = c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BOSSApproval = a.BOSSApproval,
                             BGDApproval = a.BGDApproval,
                             PDApproval = a.PDApproval,
                             BOSSApproval1 = a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "da duyet")
                    {
                        model = model.Where(x => x.BOSSApproval == true);
                    }
                    else
                    {
                        model = model.Where(x => x.BOSSApproval == false);
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) );
                    }
                }
            }
            else
            { model = model.Where(x => x.BOSSApproval == false); }
            return model.ToPagedList(page, pageSize);

        }

        public IEnumerable<ProposalToBuyView1> ViewListPage13(string searchString, int page, int pageSize, string userName)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                         on b.DeID equals c.ID
                         where a.CreateBy == userName
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type = a.Type,
                             FullName = b.FullName,
                             CreateBy = a.CreateBy,
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1 = c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BGDApproval = a.BGDApproval,
                             BOSSApproval = a.BOSSApproval,
                             PDApproval = a.PDApproval,
                             BOSSApproval1 = a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                }
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView1> ViewListPage14(string searchString, int page, int pageSize)
        {
            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                         on b.DeID equals c.ID
                         where a.Status == true
                         orderby a.CreateDate descending
                         select new ProposalToBuyView1
                         {
                             ID = a.ID,
                             Type=a.Type,
                             FullName = b.FullName,
                             CreateBy = a.CreateBy,
                             Reason = a.Reason,
                             Department = c.Name,
                             Sep1 = c.Sep1,
                             Sep2 = c.Sep2,
                             HODApproval = a.HODApproval,
                             BGDApproval = a.BGDApproval,
                             BOSSApproval = a.BOSSApproval,
                             PDApproval = a.PDApproval,
                             BOSSApproval1 = a.BOSSApproval1,
                             CreateDate = a.CreateDate,
                             Status = a.Status,
                             Urgent = a.Urgent,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "da duyet")
                    {
                        model = model.Where(x => x.BOSSApproval == true);
                    }
                    else
                    {
                        model = model.Where(x => x.BOSSApproval == false);
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString));
                    }
                }
            }
            else
            { model = model.Where(x => x.BOSSApproval == false); }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView2> ViewListPage21(string searchString, int page, int pageSize, long deID)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                             on b.DeID equals c.ID
                         join d in db.DetailPTBs
                          on a.ID equals d.ID
                         where a.BOSSApproval == true && b.DeID == deID
                         orderby d.ID descending
                         select new ProposalToBuyView2
                         {
                             ID = a.ID,
                             No = d.No,
                             FullName = b.FullName,
                             Department = c.Name,
                             MaterialName = d.MaterialName,
                             MaterialID=d.ItemID,
                             Note = d.Note,
                             Unit = d.Unit,
                             LimitedDate = a.LimitedDate,
                             ImportDate=d.ImportDate,
                             Quantity = d.Quantity,
                             Bought = d.Bought,
                             Imported = d.Imported,
                             Recived = d.Recived,
                             NvMH = d.NvMH,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.MaterialName.Contains(searchString));
                }
            }

            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<ProposalToBuyView3> WaitImport(string ngay1, string ngay2, string searchstring)
        {

            var model = (from a in db.DetailPTBs
                         join b in db.Vendors
                             on a.VendorID equals b.ID
                         where a.ExpectedDate != null && a.VendorID != null 
                         orderby a.ExpectedDate descending
                         select new ProposalToBuyView3
                         {
                             ID = a.ID,
                             No = a.No,
                             VendorName = b.Name,
                             Price = 0,
                             MaterialName = a.MaterialName,
                             ItemID=a.ItemID,
                             Note = a.Note,
                             Unit = a.Unit,
                             ExpectDate = a.ExpectedDate,
                             ImportDate = a.ImportDate,
                             Quantity = a.Quantity,
                             Bought = a.Bought,
                             Imported = a.Imported,
                             Recived = a.Recived,
                         });
            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.ExpectDate >= temp);
            }
            else
            {
                DateTime temp = DateTime.Now.Date;
                model = model.Where(x => x.ExpectDate >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.ExpectDate <= temp);
            }
            else
            {
                DateTime temp = DateTime.Now.Date.AddHours(23).AddMinutes(59);
                model = model.Where(x => x.ExpectDate <= temp);
            }
            if (!string.IsNullOrEmpty(searchstring))
            {

                    model = model.Where(x => x.MaterialName.Contains(searchstring) || x.ItemID.Contains(searchstring) || x.VendorName.Contains(searchstring));
            }

            return model.ToList();

        }
        public IEnumerable<ProposalToBuyView2> ViewListPage22(string searchString, int page, int pageSize)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.Users
                             on a.CreateBy equals b.Username
                         join c in db.Departments
                             on b.DeID equals c.ID
                         join d in db.DetailPTBs
                          on a.ID equals d.ID
                         where a.BOSSApproval == true
                         orderby  a.ID descending
                         select new ProposalToBuyView2
                         {
                             ID = a.ID,
                             No = d.No,
                             FullName = b.FullName,
                             Department = c.Name,
                             MaterialName = d.MaterialName,
                             MaterialID = d.ItemID,
                             Note = d.Note,
                             Unit = d.Unit,
                             LimitedDate = a.LimitedDate,
                             ImportDate = d.ImportDate,
                             Quantity = d.Quantity,
                             Bought = d.Bought,
                             Imported=d.Imported,
                             Recived = d.Recived,
                             NvMH = d.NvMH,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                try
                {
                    double tid = Convert.ToDouble(searchString);
                    model = model.Where(x => x.ID == tid);
                }
                catch
                {
                    if (searchString == "chua mua")
                    {
                        model = model.Where(x => x.Bought == false).OrderBy(x => x.LimitedDate);
                    }
                    else
                    {
                        if (searchString == "chua nhap")
                        {
                            model = model.Where(x => x.Imported == false).OrderByDescending(x => x.Bought);
                        }
                        else
                        {
                            if (searchString == "tre han")
                            {
                                model = model.Where(x => x.ImportDate > x.LimitedDate || (x.ImportDate == null && x.LimitedDate> DateTime.Now)).OrderBy(x => x.Bought);
                            }
                            else
                            {
                                model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.MaterialName.Contains(searchString));
                            }
                        }
                    }

                }
            }
               
            return model.ToPagedList(page, pageSize);

        }
    
        public ProposalToBuy ViewDetail(long id)
        {
            return db.ProposalToBuys.Find(id);
        }
        public bool Delete(long id)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(id);
                db.ProposalToBuys.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool ChangeStatus(long id)
        {
            try
            {
            var temp = db.ProposalToBuys.Find(id);
            temp.Status = !temp.Status;
            db.SaveChanges();
            return temp.Status;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public List<ProposalToBuy> ListAll()
        {
            return db.ProposalToBuys.Where(x => x.HODApproval == true).ToList();
        }
        public int HODcountnot()
        {
            return db.ProposalToBuys.Where(x => x.HODApproval == false).Count();
        }
        public int BOSScountnot()
        {
            return db.ProposalToBuys.Where(x => x.HODApproval == true && x.BOSSApproval == false).Count();
        }

        public IEnumerable<ReportBuy1> ViewReport(int month, int year)
        {

            var model = (from a in db.ProposalToBuys
                         join b in db.DetailPTBs
                             on a.ID equals b.ID                     
                         where a.BOSSApproval==true && a.LimitedDate.Month == month && a.LimitedDate.Year==year
                         orderby a.LimitedDate,a.ID descending
                         select new ReportBuy1
                         {
                             ID = a.ID,
                             No = b.No,
                             MaterialName = b.MaterialName,
                             LimitedDate = a.LimitedDate,
                             ImportDate = b.ImportDate,
                             NvMH=b.NvMH,
                         });

            return model.ToList() ;

        }

        public IEnumerable<ERPPTB1> ExportToPO(string nguoitao, string mancc, string ngay1, string ngay2)
        {

            var model = (from a in db.ProposalToBuys
                         join d in db.DetailPTBs
                          on a.ID equals d.ID
                         where a.Status == true
                         orderby a.ID descending
                         select new ERPPTB1
                         {                             
                             Unit = d.Unit,
                             Quantity = d.Quantity,
                             CreateBy = a.CreateBy,
                             CreateDate = a.CreateDate,
                             Price = d.Price,
                             ItemID=d.ItemID,
                             ItemName=d.MaterialName,
                             PRID=d.ID,
                             PRLine=d.No,
                             PromiseDate=d.ExpectedDate,
                             VendorID=d.VendorID,
                             Sep1=a.BOSSApproval1,
                             Sep2=a.BOSSApproval,
                         });
            if (nguoitao != null && nguoitao != "")
            {
                model = model.Where(x => x.CreateBy == nguoitao); 
            }
            if (mancc != null && mancc != "")
            {
                model = model.Where(x => x.VendorID == mancc);
            }
            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.CreateDate >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.CreateDate <= temp);
            }


            return model.ToList();

        }
        public IEnumerable<PRtoPOView> ExportToPO2(string mancc, string ngay1, string ngay2)
        {

            var model = (from a in db.ProposalToBuys
                         join d in db.DetailPTBs
                          on a.ID equals d.ID
                         where a.Status == true && d.VendorID!=null
                         orderby a.ID descending
                         select new PRtoPOView
                         {
                             Unit = d.Unit,
                             Quantity = d.Quantity,
                             CreateBy = a.CreateBy,
                             CreateDate = a.CreateDate,
                             Price = d.Price,
                             ItemID = d.ItemID,
                             ItemName = d.MaterialName,
                             PRID = d.ID,
                             PRLine = d.No,
                             VendorID = d.VendorID,
                             Sep1 = a.BOSSApproval1,
                             Sep2 = a.BOSSApproval,
                             
                         });

            if (mancc != null && mancc != "")
            {
                model = model.Where(x => x.VendorID == mancc);
            }
            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.CreateDate >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.CreateDate <= temp);
            }

            return model.ToList();

        }
        public bool CheckPlaner(long id, string user)
        {
            try
            {
                var item = db.ProposalToBuys.Find(id);
                bool kq = item.CreateBy == user && item.HODApproval == false && item.PDApproval==false && item.BOSSApproval1==false;
                return kq;
            }
            catch
            {
                return false;
            }

        }
    }
}
