using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;

namespace Model.Dao
{
    public class DetailPTBDao
    {
        DataAccess db = null;
        public DetailPTBDao()
        {
            db = new DataAccess();
        }
        public long Insert(DetailPTB item)
        {
            item.Bought = false;
            db.DetailPTBs.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public DetailPTB ViewDetail(long id, int stt)
        {
            try
            {
                return db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            }
            catch { return null; }
        }
        public double CheckLatestprice(string itemID)
        {
            try
            {
                var gia = db.DetailPTBs.Where(x => x.ItemID == itemID && x.Price > 0).OrderByDescending(x => x.ID).FirstOrDefault().Price;
                return Convert.ToDouble(gia);
            }
            catch { return 0; }
        }
        public int GetSTTMAX(long id)
        {
            try
            {
                var stt = db.DetailPTBs.Where(x => x.ID == id).OrderByDescending(x => x.No).FirstOrDefault().No;
                return stt;
            }
            catch
            { return 1; }
        }

        public bool Approve1(long id, int no, string user)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, no);
                cate.Approve1 = true;
                cate.Approve1N = user;
                cate.Approve1D = DateTime.Today;
                db.SaveChanges();
                return cate.Approve1;
            }
            catch (Exception)
            {
                return false;
            }

        }

        //public bool Approve1All(long id, string user)
        //{
        //    try
        //    {
        //        var cate = db.DetailPTBs.Find(id, no);
        //        cate.Approve1 = true;
        //        cate.Approve1N = user;
        //        cate.Approve1D = DateTime.Today;
        //        db.SaveChanges();
        //        return cate.Approve1;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }

        //}
        public bool Update(DetailPTB item)
        {
            try
            {
                var cate = db.DetailPTBs.Find(item.ID);
                cate = item;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public decimal? GetItemCost(string ids, int? no)
        {
            try
            {
                if (no == null)
                { return null; }
                else
                {
                    long id = Convert.ToInt64(ids);
                    var cate = db.DetailPTBs.Find(id, no);
                    return cate.Price;
                }
            }
            catch (Exception)
            {
                return null;
            }

        }
        public bool PDUpdate(DetailPTB item)
        {
            try
            {
                var cate = db.DetailPTBs.Find(item.ID);
                cate.ExpectedDate = item.ExpectedDate;
                cate.VendorID = item.VendorID;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        //public bool UpdateCost(long id, int No, string linktype, string cost1, string cost2, string costSP)
        //{
        //    try
        //    {
        //        var cate = db.DetailPTBs.Find(id, No);
        //        cate.LinkType1 = linktype;
        //        cate.ID01 = cost1;
        //        cate.ID02 = cost2;
        //        cate.IDSP = costSP;
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch{  return false;}
        //}
        public string GetItemID(long id, int No)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                return cate.ItemID;
            }
            catch { return null; }
        }
        public bool UpdateMH(long id, int No, DateTime? ngay1, string vendor, decimal? price, string noteMH)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                if (cate.Approve1 == false)
                {
                    cate.ExpectedDate = ngay1;
                    cate.VendorID = vendor;
                    cate.Price = price;
                    cate.NoteMH = noteMH;
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    cate.NoteMH = noteMH;
                    db.SaveChanges();
                    return false;
                }
            }
            catch 
            {
                return false;
            }

        }
        public void UpdateCreater(long id, int No, DateTime? deadline,string note)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                if (cate.Approve1 == false)
                {
                    cate.LimitedDate = deadline;      
                    cate.Note = note;
                    db.SaveChanges();
                }               
            }
            catch{}
        }


        public bool Delete(long id)
        {
            try
            {
                db.DetailPTBs.RemoveRange(db.DetailPTBs.Where(x => x.ID == id));
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public List<DetailPTB> ListID(long id)
        {
            return db.DetailPTBs.Where(x => x.ID == id).ToList();
        }

        public bool ChangeStatusBought(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                con.Bought = !con.Bought;
                db.SaveChanges();
                return con.Bought;

            }
            return false;
        }
        public bool ChangeStatusImported(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                var homnay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                con.Imported = !con.Imported;
                con.ImportDate = homnay;
                db.SaveChanges();
                return con.Imported;

            }
            return false;
        }
        public string UpdateNVMH(long id, int stt, string user)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                con.NvMH = user;
                db.SaveChanges();
                return user;
            }
            return "error";
        }
        public bool ChangeStatusImported(long id, int stt, DateTime ngaynhap)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                con.Imported = !con.Imported;
                con.ImportDate = ngaynhap;
                db.SaveChanges();
                return con.Imported;
            }
            return false;
        }
        public bool ChangeStatusRecived(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                con.Recived = !con.Recived;
                db.SaveChanges();
                return con.Recived;

            }
            return false;
        }
        public bool CheckStatusBought(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                return con.Bought;

            }
            return false;
        }
        public bool CheckStatusImport(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                return con.Imported;

            }
            return false;
        }
        public bool CheckStatusRecive(long id, int stt)
        {
            var con = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            if (con != null)
            {
                return con.Recived;

            }
            return false;
        }
        public int Boughtcountnot()
        {
            return db.DetailPTBs.Where(x => x.Bought == false).Count();
        }
        public int Importcountnot()
        {
            return db.DetailPTBs.Where(x => x.Imported == false).Count();
        }
        public DetailPTB1 GetUserandMaterial(long id, long stt)
        {
            DetailPTB1 temp = new DetailPTB1();
            var con1 = db.DetailPTBs.FirstOrDefault(x => x.ID == id && x.No == stt);
            var con2 = db.ProposalToBuys.FirstOrDefault(x => x.ID == id);
            temp.MaterialName = con1.MaterialName;
            temp.CreateBy = con2.CreateBy;
            return temp;
        }
        //public Report7 GetPrice(string mavt, int thang, int nam)
        //{
        //    Report7 temp = new Report7();
        //    temp.Name = mavt;
        //    temp.Name2 = "T" + thang;
        //    try
        //    {
        //        temp.Value1 = Convert.ToDouble(db.DetailPTBs.Where(x => x.ItemID == mavt && x.ExpectedDate.Value.Month == thang && x.ExpectedDate.Value.Year == nam).FirstOrDefault().Price.Value);

        //    }
        //    catch
        //    {
        //        temp.Value1 = 0;
        //    }

        //    return temp;
        //}
        //public Report7 GetPrice(string mavt, int nam)
        //{
        //    Report7 temp = new Report7();
        //    temp.Name = mavt;
        //    temp.Name2 = nam.ToString();
        //    try
        //    {
        //        temp.Value1 = Convert.ToDouble(db.DetailPTBs.Where(x => x.ItemID == mavt && x.ExpectedDate.Value.Year == nam).OrderByDescending(x => x.ID).FirstOrDefault().Price.Value);

        //    }
        //    catch
        //    {
        //        temp.Value1 = 0;
        //    }

        //    return temp;
        //}
        public IEnumerable<ProposalToBuyView4> ViewListPO1(string searchString, int page, int pageSize)
        {

            var model = (from a in db.DetailPTBs
                         join b in db.Vendors
                             on a.VendorID equals b.ID
                         join c in db.ProposalToBuys
                         on a.ID equals c.ID
                         where c.BOSSApproval == true
                         orderby a.VendorID descending
                         select new ProposalToBuyView4
                         {
                             ID = a.ID,
                             No = a.No,
                             CreateBy = c.CreateBy,
                             ExpectedDate = a.ExpectedDate,
                             LimitedDate = c.LimitedDate,
                             MaterialID = a.ItemID,
                             MaterialName = a.MaterialName,
                             Note = a.Note,
                             Price = a.Price,
                             Quantity = a.Quantity,
                             Unit = a.Unit,
                             VendorID = a.VendorID,
                             VendorName = b.Name,
                         });
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.CreateBy.Contains(searchString) || x.MaterialID.Contains(searchString) || x.MaterialName.Contains(searchString) || x.VendorName.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);

        }
        public IEnumerable<PRViewStatus2> Report2(string manv, string ngay1, string ngay2)
        {
            var model = (from de in db.DetailPTBs
                         join p in db.ProposalToBuys
                          on de.ID equals p.ID
                         where p.Status == true &&p.BOSSApproval==true
                         orderby p.CreateDate descending
                         select new PRViewStatus2
                         {
                             PRApprove=p.BOSSApproval,
                             PRCreateBy=p.CreateBy,
                             PRCreateDate=p.CreateDate,
                             PRID=de.ID,
                             PRLine=de.No,
                             QtyPR=de.Quantity,
                             ItemID=de.ItemID,
                             ItemName=de.MaterialName,
                             UM=de.Unit,
                         });

            if (manv != null && manv != "")
            {
                model = model.Where(x => x.PRCreateBy == manv);
            }
            if (ngay1 != null && ngay1 != "null" && ngay1 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay1);
                model = model.Where(x => x.PRCreateDate >= temp);
            }
            if (ngay2 != null && ngay2 != "null" && ngay2 != "")
            {
                DateTime temp = Convert.ToDateTime(ngay2);
                model = model.Where(x => x.PRCreateDate <= temp);
            }

            return model.ToList();

        }
        public IEnumerable<PRViewStatus2> CheckStatus(long id)
        {
            var model = (from de in db.DetailPTBs
                         join p in db.ProposalToBuys
                          on de.ID equals p.ID
                         where p.ID==id
                         select new PRViewStatus2
                         {
                             PRApprove = p.BOSSApproval,
                             PRCreateBy = p.CreateBy,
                             PRCreateDate = p.CreateDate,
                             PRID = de.ID,
                             PRLine = de.No,
                             QtyPR = de.Quantity,
                             ItemID = de.ItemID,
                             ItemName = de.MaterialName,
                             UM = de.Unit,
                             PRDeadline=p.LimitedDate,
                         });
            return model.ToList();

        }
        public IEnumerable<PRViewStatus2> CheckStatus(DateTime ngay1, DateTime ngay2)
        {
            var model = (from de in db.DetailPTBs
                         join p in db.ProposalToBuys
                          on de.ID equals p.ID
                         where p.CreateDate>= ngay1 && p.CreateDate <=ngay2 && p.Status==true && p.BOSSApproval1==true
                         select new PRViewStatus2
                         {
                             PRApprove = p.BOSSApproval,
                             PRCreateBy = p.CreateBy,
                             PRCreateDate = p.CreateDate,
                             PRID = de.ID,
                             PRLine = de.No,
                             QtyPR = de.Quantity,
                             ItemID = de.ItemID,
                             ItemName = de.MaterialName,
                             UM = de.Unit,
                             PRDeadline = p.LimitedDate,
                         });
            return model.ToList();
        }
        public IEnumerable<PRViewStatus2> CheckStatus(string nvmh,DateTime ngay1, DateTime ngay2)
        {
            if (nvmh == "all")
            {
                var model = (from de in db.DetailPTBs
                             join p in db.ProposalToBuys
                              on de.ID equals p.ID
                             where p.CreateDate >= ngay1 && p.CreateDate <= ngay2 && p.Status == true && p.BOSSApproval1 == true
                             select new PRViewStatus2
                             {
                                 PRApprove = p.BOSSApproval,
                                 PRCreateBy = p.CreateBy,
                                 PRCreateDate = p.CreateDate,
                                 PRID = de.ID,
                                 PRLine = de.No,
                                 QtyPR = de.Quantity,
                                 ItemID = de.ItemID,
                                 ItemName = de.MaterialName,
                                 UM = de.Unit,
                                 PRDeadline = p.LimitedDate,
                                 nvMHPIC=p.PurName,
                             });
                return model.ToList();
            }
            else
            {
                if(nvmh== "null") { nvmh = null; }
                var model = (from de in db.DetailPTBs
                             join p in db.ProposalToBuys
                              on de.ID equals p.ID
                             where p.CreateDate >= ngay1 && p.CreateDate <= ngay2 && p.Status == true && p.BOSSApproval1 == true && p.PurName==nvmh
                             select new PRViewStatus2
                             {
                                 PRApprove = p.BOSSApproval,
                                 PRCreateBy = p.CreateBy,
                                 PRCreateDate = p.CreateDate,
                                 PRID = de.ID,
                                 PRLine = de.No,
                                 QtyPR = de.Quantity,
                                 ItemID = de.ItemID,
                                 ItemName = de.MaterialName,
                                 UM = de.Unit,
                                 PRDeadline = p.LimitedDate,
                                 nvMHPIC = p.PurName,
                             });
                return model.ToList();
            }
        }
        public IEnumerable<DetailPTBProject> ViewListProject(string idPro)
        {

            var model = (from a in db.DetailPTBs
                         join c in db.ProposalToBuys
                         on a.ID equals c.ID
                         where a.LinkType1=="P" && a.ID01== idPro
                         orderby c.CreateDate descending
                         select new DetailPTBProject
                         {
                             ID = a.ID,
                             CreateBy = c.CreateBy,
                             MaterialCode= a.ItemID,
                             MaterialName = a.MaterialName,
                             Note = a.Note,
                             Price = a.Price,
                             Quantity = a.Quantity,
                             Unit = a.Unit,
                             CreateDate=c.CreateDate,
                             NvMH=a.NvMH,
                             Approve1=a.Approve1,
                             Approve1D=a.Approve1D,
                             Approve1N=a.Approve1N
                         });
            return model.ToList();
        }
        //public IEnumerable<DetailPTB3> ViewListPrice1(string searchString, int page, int pageSize)
        //{

        //    var model = (from a in db.DetailPTBs
        //                 join c in db.ProposalToBuys
        //                 on a.ID equals c.ID
        //                 where c.Status == true && a.Price > 0 && a.Approve1 == false
        //                 orderby c.CreateDate
        //                 select new DetailPTB3
        //                 {
        //                     ID = a.ID,
        //                     No = a.No,
        //                     MaterialName = a.MaterialName,
        //                     Note = a.Note,
        //                     Price = a.Price,
        //                     Quantity = a.Quantity,
        //                     Unit = a.Unit,
        //                     VendorID = a.VendorID,
        //                     ItemID = a.ItemID,
        //                     NoteMH = a.NoteMH,
        //                     NvMH = a.NvMH,
        //                     Reason = c.Reason,
        //                     Status = c.Status,
        //                     CreateBy = c.CreateBy,
        //                     CreateDate = c.CreateDate,
        //                 });
        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.CreateBy.Contains(searchString) || x.Reason.Contains(searchString) || x.NvMH.Contains(searchString) || x.MaterialName.Contains(searchString));
        //    }

        //    return model.ToPagedList(page, pageSize);

        //}
    }
}
