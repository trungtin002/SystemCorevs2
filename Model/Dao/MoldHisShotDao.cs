using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class MoldHisShotDao
    {
        DataAccess db = null;
        public MoldHisShotDao()
        {
            db = new DataAccess();
        }
        public bool CheckMold(string id)
        {
            return db.MoldHisShots.Any(x=>x.MoldID == id);
        }
        public MoldHisShot GetHisLast()
        {
            return db.MoldHisShots.OrderByDescending(m => m.ID).FirstOrDefault();
        }
        public MoldHisShot GetLastByMold(string moldID)
        {
            return db.MoldHisShots.Where(x => x.MoldID == moldID).OrderByDescending(m => m.ID).FirstOrDefault();
        }
        public bool Insert1(MoldHisShot item)
        {
            db.MoldHisShots.Add(item);
            db.SaveChanges();
            return true;
        }
        public bool Insert(string moldID,decimal quantity, int cavityMold, string itemID ,DateTime fromDate, DateTime toDate)
        {
            var cavity = new MoldAndProductDao().GetItem(moldID);
            var mold = new MoldHisShot();
            mold.MoldID = moldID;
            mold.ItemID = itemID;
            mold.DateFrom = fromDate;
            mold.DateTo = toDate;
            if(cavity != null)
            {
                mold.Quantity = (int)quantity / cavity.Cavity;
            }
            else
            {
                mold.Quantity = (int)quantity/cavityMold;
            }
            
            db.MoldHisShots.Add(mold);
            db.SaveChanges();
            return true;
        }
        public IEnumerable<MoldHisShotIndex> GetAllHis(string moldID) 
        {
            var model = (from m in db.MoldHisShots
                         join i in db.Items on m.ItemID equals i.ID
                         where m.MoldID == moldID
                         select new MoldHisShotIndex
                         {
                             ID = m.ID,
                             ItemID = i.ID + " - " + i.Name,
                             MoldID = moldID,
                             Quantity = m.Quantity,
                             DateFrom = m.DateFrom,
                             DateTo = m.DateTo,
                         }).OrderByDescending(x=>x.ID).Take(5).ToList();
            return model;
        }
    }
}
