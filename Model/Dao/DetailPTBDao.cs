using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using System.Runtime.Remoting.Contexts;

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
        public void UpdateNameUnit(string itemID, string itemName, string itemUM)
        {
            try
            {
                var listitem = db.DetailPTBs.Where(x =>x.ItemID == itemID).ToList();
                foreach (var i in listitem)
                {
                    i.MaterialName = itemName;
                    i.Unit = itemUM;
                }
                db.SaveChanges();
            }
            catch{ }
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
        public bool UpdateCost(long id, int No, string linktype, string cost1, string cost2, string costSP)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                cate.LinkType1 = linktype;
                cate.ID01 = cost1;
                cate.ID02 = cost2;
                cate.IDSP = costSP;
                db.SaveChanges();
                return true;
            }
            catch{  return false;}
        }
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
        public void UpdateCreater(long id, int No, DateTime? deadline, string note, decimal? price)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                if (cate.Approve1 == false)
                {
                    cate.LimitedDate = deadline;
                    cate.Note = note;
                }
                cate.EstimatePrice = price;
                db.SaveChanges();
            }
            catch { }
        }
        public void UpdateEstimate(long id, int No,decimal? price)
        {
            try
            {
                var cate = db.DetailPTBs.Find(id, No);
                cate.EstimatePrice = price;
                db.SaveChanges();
            }
            catch { }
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
      
        //Thêm
        /// <summary>
        /// Lấy danh sách yêu cầu mua hàng (PR) của dự án, liên kết với đơn mua hàng (PO) qua ItemID
        /// </summary>
        public IEnumerable<DetailPTBProject> ViewListProject(string idPro, int pageIndex = 1, int pageSize = 1000)
        {
            // Sử dụng AsNoTracking() để tối ưu hóa đọc dữ liệu
            var model = (from a in db.DetailPTBs.AsNoTracking()
                         join c in db.ProposalToBuys.AsNoTracking() on a.ID equals c.ID
                         // Thực hiện LEFT JOIN với DetailPO qua PRID và ItemID để lấy thông tin đơn mua hàng
                         join po in db.DetailPOs.AsNoTracking() on new { PRID = a.ID, ItemID = a.ItemID } equals new { PRID = po.PRID, ItemID = po.ItemID } into poGroup
                         from po in poGroup.DefaultIfEmpty()
                         where a.LinkType1 == "P" && a.ID01 == idPro
                         orderby c.CreateDate descending
                         select new DetailPTBProject
                         {
                             ID = a.ID,
                             CreateBy = c.CreateBy,
                             MaterialCode = a.ItemID,
                             MaterialName = a.MaterialName,
                             Note = a.Note,
                             Price = a.Price,
                             Quantity = a.Quantity,
                             Unit = a.Unit,
                             CreateDate = c.CreateDate,
                             NvMH = a.NvMH,
                             Approve1 = a.Approve1,
                             Approve1D = a.Approve1D,
                             Approve1N = a.Approve1N,
                             POID = po != null ? po.ID : (long?)null,
                             POLine = po != null ? po.No : (int?)null,
                             EstimatePrice = a.EstimatePrice,
                             PricePO = po != null ? po.ItemPrice : (decimal?)null
                         });
            // Áp dụng phân trang (Paging) phía Server để tối ưu hiệu năng
            return model.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        }
     
    }
}
