using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

                if (cate.BOSSApproval1 == false && item.BOSSApproval1 == true)
                { cate.NameApproval3 = userName; cate.BOSSDate = DateTime.Now; }
                if (cate.BOSSApproval == false && item.BOSSApproval == true)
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
            catch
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
                    if (cate.PDApproval == false && item.PDApproval == true)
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
                cate.LimitedHistory = cate.LimitedHistory + ", " + text;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public void HODUpdate(ProposalToBuy item, string userName)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.HODApproval == false)
                {
                    if (item.HODApproval == true)
                    {
                        cate.NameApproval1 = userName;
                        cate.HODDate = DateTime.Now;
                        cate.HODApproval = true;
                    }
                }
                else
                {
                    if (item.HODApproval == false && cate.BOSSApproval1 == false && cate.BGDApproval == false)
                    {
                        cate.HODApproval = false;
                    }
                }
                cate.Urgent = item.Urgent;
                db.SaveChanges();
              
            }
            catch {}

        }
        public bool BGDUpdateAuto(long idPR)
        {
            try
            {

                var cate = db.ProposalToBuys.Find(idPR);
                if (cate.BGDApproval == false)
                {
                    cate.BGDApproval = true;
                    cate.NameApproval = "system";
                    cate.BGDDate = DateTime.Now;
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
        public bool StaffUpdate(ProposalToBuy item, string user)
        {
            try
            {
                var cate = db.ProposalToBuys.Find(item.ID);
                if (cate.BOSSApproval == false)
                {
                    cate.Reason = item.Reason;
                    if (cate.LimitedDate != item.LimitedDate) { cate.LimitedHistory = cate.LimitedHistory + " edit limitdate" + item.LimitedDate + " by " + user + ", "; }
                    cate.LimitedDate = item.LimitedDate;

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
                             where p.Status == true && p.BOSSApproval == false && pg.Sep2 == manv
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
        public IEnumerable<ProposalToBuyView1> ViewListPageGD(string searchString, int page, int pageSize, string check)
        {
            if (check == "true")
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true && (p.BGDApproval == true || p.BOSSApproval1 == true) && p.BOSSApproval == false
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
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                    }
                }
                return model.ToPagedList(page, pageSize);
            }
            else
            {
                var model = (from p in db.ProposalToBuys
                             join u in db.Users
                                 on p.CreateBy equals u.Username
                             join pe in db.Personals
                                 on u.CodeID equals pe.ID
                             join pg in db.PersonalGroups
                             on pe.GroupID equals pg.ID
                             where p.Status == true && (p.BGDApproval == true || p.HODApproval == true || p.BOSSApproval1 == true) && p.BOSSApproval == false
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
                        model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                    }
                }
                return model.ToPagedList(page, pageSize);
            }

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
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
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
                    model = model.Where(x => x.FullName.Contains(searchString) || x.Department.Contains(searchString) || x.Reason.Contains(searchString) || x.nvMH == searchString);
                }
            }
            else
            {
                model = model.Where(x => x.BOSSApproval == false);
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
            catch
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
            catch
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


        public bool CheckPlaner(long id, string user)
        {
            try
            {
                var item = db.ProposalToBuys.Find(id);
                bool kq = item.CreateBy == user && item.HODApproval == false && item.PDApproval == false && item.BOSSApproval1 == false;
                return kq;
            }
            catch
            {
                return false;
            }

        }
    }
}
