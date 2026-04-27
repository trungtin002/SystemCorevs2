using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class DetailPInOutCusDao
    {
        public DataAccess db;
        public DetailPInOutCusDao() { db = new DataAccess(); }
        public bool Insert(long PID, List<DetailPInOutCus> listCus)
        {
            foreach (var m in listCus)
            {
                var model = new DetailPInOutCus
                {
                    PID = PID,
                    Name = m.Name,
                    CCCDNumber = m.CCCDNumber,
                    PhoneNumber = m.PhoneNumber,
                    VehicleNumber = m.VehicleNumber,
                    IsBack = false,
                };
                db.DetailPInOutCus.Add(model);
            }
            db.SaveChanges();
            return true;
        }
        public bool Update(long id, DetailPInOutCusUpdate item)
        {
            var model = db.DetailPInOutCus.Find(id);
            model.PhoneNumber = item.PhoneNumber;
            model.VehicleNumber = item.VehicleNumber;
            model.Name = item.Name;
            model.CCCDNumber = item.CCCDNumber;
            model.Note = item.Note;
            db.SaveChanges();
            return true;
        }
        public DetailPInOutCus Find(long PID)
        {
            return db.DetailPInOutCus.FirstOrDefault(x => x.PID == PID);
        }
        public DetailPInOutCus FindId(long ID)
        {
            return db.DetailPInOutCus.Find(ID);
        }
        public bool CheckIn(long pId, string user, string idCard)
        {
            var item = db.DetailPInOutCus.FirstOrDefault(x => x.ID == pId);

            if(item.InTimeReal != null && item.OutTimeReal != null)
            {
                var newItem = new DetailPInOutCus();
                newItem = item;
                newItem.OutTimeReal = null;
                newItem.IDCard = idCard;
                newItem.InTimeReal = DateTime.Now;
                newItem.ComfirmInBy = user;
                newItem.IsBack = true;
                db.DetailPInOutCus.Add(newItem);
            }
            else
            {

                item.InTimeReal = DateTime.Now;
                item.IDCard = idCard;
                item.ComfirmInBy = user;

            }

            db.SaveChanges();
            return true;
        }
        public bool CheckOut(string pId, string user)
        {
            var model = db.DetailPInOutCus.FirstOrDefault(x => x.IDCard == pId);

            model.OutTimeReal = DateTime.Now;
            model.IDCard = null;
            model.ComfirmOutBy = user;

            db.SaveChanges();
            return true;
        }
        public List<DetailPInOutCus> GetAllPID(long PID)
        {
            return db.DetailPInOutCus.Where(x => x.PID == PID && !x.IsBack).ToList();
        }
        public List<DetailPInOutCusComfirm> GetAllPID1(long PID)
        {
            return (from d in db.DetailPInOutCus
                    join p in db.Personals on d.ComfirmInBy equals p.ID
                    join p1 in db.Personals on d.ComfirmOutBy equals p1.ID
                    where d.PID == PID
                    select new DetailPInOutCusComfirm
                    {
                        ID = d.ID,
                        Name = d.Name,
                        PhoneNumber = d.PhoneNumber,
                        InTimeReal = d.InTimeReal,
                        OutTimeReal = d.OutTimeReal,
                        ComfirmInBy = d.ComfirmInBy,
                        CCCDNumber = d.CCCDNumber,
                        VehicleNumber = d.VehicleNumber,
                        ComfirmOutBy = d.ComfirmOutBy,
                        ComfirmInName = p.Name,
                        ComfirmOutName = p1.Name,
                        Note = d.Note,
                    }).ToList();
        }
    }
}
