using Model.Code;
using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;


namespace Model.Dao
{
    public class Mold1Dao
    {
        public DataAccess db;
        public Mold1Dao()
        {
            db = new DataAccess();
        }
        public IEnumerable<MoldIndex> GetMoldIndices(DateTime? selectDate)
        {
            
                var model = (from m in db.Mold1s
                             join c in db.Items on m.Code equals c.ID
                             join i in db.CRMCustomers on m.CustomerID equals i.ID
                             orderby m.ID descending
                             select new MoldIndex
                             {
                                 ID = m.ID,
                                 NameMold = c.ID + " - " + c.Name,
                                 CustomerID = i.ID,
                                 Customer = i.Name,
                                 CodeERP = "",
                                 Manufacture = m.Manufacture,
                                 Status = "",
                                 ShotWarranty = m.ShotWCur,
                                 ShotWar = m.ShotWarranty,
                                 ShotMain = m.ShotMaintance,
                                 ShotMaintenance = selectDate != null ? 0 : m.ShotMCur,
                                 ShotOld = m.ShotOld
                             }).ToList();
                foreach (var item in model)
                {
                    item.CodeERP = new MoldAndProductDao().GetItem(item.ID) != null ? new MoldAndProductDao().GetItem(item.ID).ItemID : new MoldAndProductDao().GetItems(item.ID);
                    
                    if (selectDate != null)
                    {
                        item.ShotWarranty = selectDate == DateTime.Now ? item.ShotWarranty : SumWaranty(item.ID, item.CodeERP, selectDate);
                        item.ShotMaintenance =  SumMaintenance(item.ID, selectDate);
                    }
                }
                return model;
           
          
        }
        public int ToTalMoldNormal(long? CusID, DateTime? selectDate)
        {
            try
            {
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID)  &&  x.ShotMaintenance < x.ShotMain && x.ShotWarranty < x.ShotWar).Count();
            }
            catch { return 0; }
        }
        public int TotalOverMain(long? CusID, DateTime? selectDate)
        {
            try
            {
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && x.ShotMaintenance > x.ShotMain).Count();
            }
            catch { return 0; }
        }
        public int TotalNearOverMain(long? CusID, DateTime? selectDate)
        {
            try
            {
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && x.ShotMaintenance <= x.ShotMain && x.ShotMaintenance >= x.ShotMain * 0.9).Count();
            }
            catch { return 0; }
        }
        public int TotalRepairDoing(long? CusID, DateTime? selectDate)
        {
            try
            {
                var repair = new MoldRepairDao().GetAll();
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && repair.Any(mt => mt.MoldID == x.ID && mt.TicketFinish == null)).Count();
            }
            catch { return 0; }
        }
        public int TotalMainDoing(long? CusID, DateTime? selectDate)
        {
            try
            {
                var maintenance = new MoldMaintenanceDao().GetAll();
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && maintenance.Any(mt => mt.MoldID == x.ID && mt.ComfirmBy == null)).Count();
            }
            catch { return 0; }
        }
        public int TotalRepairMonth(long? CusID, DateTime? selectDate)
        {
            try
            {
                var repair = new MoldRepairDao().GetAll();
                DateTime? date = selectDate != null ? selectDate : DateTime.Now;
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && repair.Any(mt => mt.MoldID == x.ID && mt.ComfirmDate.HasValue && mt.ComfirmDate.Value.Month == date.Value.Month)).Count();
            }
            catch { return 0; }

        }
        public int TotalMainMonth(long? CusID, DateTime? selectDate)
        {
            try
            {
                var mainMonth = new MoldMaintenanceDao().GetAll();
                DateTime? date = selectDate != null ? selectDate : DateTime.Now;
                return GetMoldIndices(selectDate).Where(x => (CusID == null || x.CustomerID == CusID) && mainMonth.Any(mt => mt.MoldID == x.ID && mt.ComfirmDate.HasValue && mt.ComfirmDate.Value.Month == date.Value.Month)).Count();
            }
            catch { return 0; }

        }
        public int SumWaranty(string moldID, string itemID, DateTime? selectDate)
        {
            try
            {
                return db.MoldHisShots.Where(x => x.MoldID == moldID  && (!selectDate.HasValue ||DbFunctions.TruncateTime(x.DateTo) <= DbFunctions.TruncateTime(selectDate.Value))).Sum(x => (int?)x.Quantity) ?? 0;
            }
            catch { return 0; }

        }
        public int SumMaintenance(string moldId, DateTime? selectDate)
        {
            try
            {
                var lastMaintenance = db.MoldMaintenances
               .Where(m => m.MoldID == moldId && m.TicketFinish != null && (!selectDate.HasValue || DbFunctions.TruncateTime(m.ComfirmDate) <= DbFunctions.TruncateTime(selectDate.Value)))
               .OrderByDescending(m => m.ComfirmDate)
               .Select(m => m.ComfirmDate)
               .FirstOrDefault();

                return db.MoldHisShots.Where(h => h.MoldID == moldId &&  h.DateTo > lastMaintenance).Sum(h => (int?)h.Quantity) ?? db.MoldHisShots.Where(h => h.MoldID == moldId ).Sum(h => (int)h.Quantity);
            }
            catch { return 0; }

        }
        public string Insert(Mold1 mold, string user)
        {
            var lastMold = db.Mold1s
                .OrderByDescending(m => m.ID)
                .FirstOrDefault();

            int nextNumber = 1;
            if (lastMold != null && !string.IsNullOrEmpty(lastMold.ID))
            {
                string numberPart = lastMold.ID.Substring(2);
                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }
            mold.ID = "MO" + nextNumber.ToString("D5");

            mold.CreateBy = user;
            mold.CreateDate = DateTime.Now;

            db.Mold1s.Add(mold);
            db.SaveChanges();

            return mold.ID;
        }
        public string Update(Mold1 mold, string id, string user)
        {
            var model = GetMold(id);
            model.Code = mold.Code;
            model.CustomerID = mold.CustomerID;
            model.Manufacture = mold.Manufacture;
            model.Own = mold.Own;
            model.ProductionDate = mold.ProductionDate;
            model.Size = mold.Size;
            model.Volume = mold.Volume;
            model.Cavity = mold.Cavity;
            model.Level = mold.Level;
            model.ShotMaintance = mold.ShotMaintance;
            model.ShotWarranty = mold.ShotWarranty;
            model.ShotMCur =  mold.ShotMCur;
            model.ShotWCur = mold.ShotWCur;
            model.ModifyBy = user;
            model.ModifyDate = DateTime.Now;
            db.SaveChanges();
            return mold.ID;
        }
        public bool NotIsMain(string id)
        {
            return db.MoldAndProducts.Any(x=>x.IsMain && x.MoldID == id);
        }
        public bool UpdateShotM(string id)
        {
            var mold = GetMold(id);
            if (mold == null) return false;
            mold.ShotWCur = SumWaranty(id, mold.Code, null);
            mold.ShotMCur = SumMaintenance(id, null);
            db.SaveChanges();
            return true;
        }
        // Reset số shot của khuôn sau khi hoàn thành bảo trì
        public bool ResetShot(string id, int? shotOld = null)
        {
            var mold = GetMold(id);
            if (mold != null)
            {
                // Cập nhật số shot old theo tham số truyền vào hoặc dùng ShotWCur hiện tại
                mold.ShotOld = shotOld ?? mold.ShotWCur;
                mold.ShotMCur = 0;
                db.SaveChanges();
                return true;
            }
            return false;
        }
        public bool LoadQtyShot()
        {
            var his = new MoldHisShotDao();
            var lastGlobal = his.GetHisLast();

            if (lastGlobal != null && lastGlobal.DateTo.Date == DateTime.Today)
            {
                return false;
            }

            var molds = GetAll();
            var toDate = DateTime.Now;
            var defaultDate = new DateTime(2026, 1, 2);

            var groupingByDate = new Dictionary<DateTime, List<MoldIndex>>();

            foreach (var item in molds)
            {
                var lastMoldHis = his.GetLastByMold(item.ID);
                DateTime fromDate = lastMoldHis?.DateTo ?? item.ProductionDate ?? defaultDate;

                if (fromDate.Date >= DateTime.Today) continue;

                if (!groupingByDate.ContainsKey(fromDate))
                {
                    groupingByDate[fromDate] = new List<MoldIndex>();
                }
                groupingByDate[fromDate].Add(item);
            }

            foreach (var entry in groupingByDate)
            {
                var currentFromDate = entry.Key;
                var currentMolds = entry.Value;
                var itemIdsString = string.Join(",", currentMolds.Select(x => x.ItemMolds).Distinct());

                var status = new APIERP().CallStoredMold(itemIdsString, currentFromDate.ToString("yyyyMMdd"), toDate.ToString("yyyyMMdd"));

                foreach (var item in currentMolds)
                {
                    var st = status.FirstOrDefault(s => s.item == item.ItemMolds);
                    if (st != null)
                    {
                        his.Insert(item.ID, st.QtyCompleted, item.Cavity, item.ItemMolds, currentFromDate, toDate);
                        UpdateShotM(item.ID);
                    }
                }
            }

            return true;
        }
        public Mold1 GetMold(string moldID)
        {
            return db.Mold1s.Find(moldID);
        }
        public MoldReport Report(long? CusID, DateTime? selectDate)
        {
            return new MoldReport
            {
                MoldNormal = ToTalMoldNormal(CusID, selectDate),
                OverMain = TotalOverMain(CusID, selectDate),
                NearOverMain = TotalNearOverMain(CusID, selectDate),
                RepairDoing = TotalRepairDoing(CusID, selectDate),
                MainDoing = TotalMainDoing(CusID, selectDate),
                TotalRepairMonth = TotalRepairMonth(CusID, selectDate),
                TotalMainMonth = TotalMainMonth(CusID, selectDate)
            };
        }
        public string GetAllItem()
        {
            var model = (from m in db.Mold1s
                         join i in db.MoldAndProducts on m.ID equals i.MoldID
                         //where i.IsMain == true
                         select new
                         {
                             ID = m.ID,
                             ItemID = i.ItemID,
                             IsMain = i.IsMain,
                         }).ToList();
            var stringItem = model.Where(x => !NotIsMain(x.ID) || x.IsMain == true).Select(x=>x.ItemID).ToList();
            return string.Join(",", stringItem);
        } 
        public IEnumerable<MoldIndex> GetAll()
        {
            var model = (from m in db.Mold1s
                    join i in db.MoldAndProducts on m.ID equals i.MoldID
                    select new MoldIndex
                    {
                        ID = m.ID,
                        ItemMolds = i.ItemID,
                        IsMain = i.IsMain,
                        Cavity = m.Cavity,
                        ProductionDate= m.ProductionDate,

                    }).ToList();
            
            model = model.Where(x => !NotIsMain(x.ID) || x.IsMain == true).ToList();
            return model;
        }
        public IEnumerable<MoldIndex> GetMolds(string searching, int? type, DateTime? selectDate, int page, int pageSize)
        {
            var model = GetMoldIndices(selectDate);
            DateTime? date = selectDate != null ? selectDate : DateTime.Now;
            if (!string.IsNullOrEmpty(searching))
            {
                model = model.Where(x => x.ID.Contains(searching) || x.Customer.Contains(searching)  || x.NameMold.Contains(searching)).ToList();
            }
            switch (type)
            {
                case 1:
                    model = model.Where(x => x.ShotMaintenance > x.ShotMain).ToList();
                    break;
                case 2:
                    model = model.Where(x => x.ShotMaintenance <= x.ShotMain && x.ShotMaintenance >= x.ShotMain * 0.9).ToList();
                    break;
                case 3:
                    var mold = new MoldMaintenanceDao().GetAll();
                    model = model.Where(x => mold.Any(mt => mt.MoldID == x.ID && mt.ComfirmBy == null)).ToList();
                    break;
                case 4:
                    model = model.Where(x => x.ShotMaintenance < x.ShotMain && x.ShotWarranty < x.ShotWar).ToList();
                    break;
                case 5:
                    var repair = new MoldRepairDao().GetAll();
                    model = model.Where(x => repair.Any(mt => mt.MoldID == x.ID && mt.ComfirmBy == null)).ToList();
                    break;
                case 6:
                    var repairMonth = new MoldRepairDao().GetAll();
                    model = model.Where(x => repairMonth.Any(mt => mt.MoldID == x.ID && (!selectDate.HasValue || mt.ComfirmDate.Value.Month <= date.Value.Month))).ToList();
                    break;
                case 7:
                    var mainMonth = new MoldMaintenanceDao().GetAll();
                    model = model.Where(x => mainMonth.Any(mt => mt.MoldID == x.ID && (!selectDate.HasValue || mt.ComfirmDate.Value.Month <= date.Value.Month))).ToList();
                    break;
            }
            return model.ToPagedList(page, pageSize);
        }
    }
}
