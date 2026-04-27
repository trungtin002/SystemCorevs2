using Model.EF;
using System.Collections.Generic;
using System.Linq;

namespace Model.Dao
{
    public class MoldAndProductDao
    {
        private DataAccess db = null;
        public MoldAndProductDao()
        {
            db = new DataAccess();
        }
        public List<MoldAndProduct> FindAllItem(string moldID)
        {
            return db.MoldAndProducts.Where(x => x.MoldID == moldID).ToList();
        }
        public MoldAndProduct GetItem(string moldID)
        {
            return db.MoldAndProducts.FirstOrDefault(x => x.MoldID == moldID && x.IsMain == true);
        }
        public string GetItems(string moldID)
        {
            var model =  db.MoldAndProducts.Where(x => x.MoldID == moldID && x.IsMain == false).Select(x=>x.ItemID).ToList();
            return string.Join(", ", model); 
        }
        public bool Insert(string moldID, List<MoldAndProductCreate> molds)
        {
            foreach (var p in molds)
            {
                var model = new MoldAndProduct
                {
                    MoldID = moldID,
                    ItemID = p.ItemID,
                    Cavity = p.Cavity,
                    IsMain = p.Main
                };
                db.MoldAndProducts.Add(model);
            }
            db.SaveChanges();
            return true;
        }
        public bool Update(string moldID, List<MoldAndProductCreate> molds)
        {
            var model = FindAllItem(moldID);
            db.MoldAndProducts.RemoveRange(model);
            db.SaveChanges();

            foreach (var p in molds)
            {
                var newItem = new MoldAndProduct()
                {
                    ItemID = p.ItemID,
                    MoldID = moldID,
                    Cavity = p.Cavity,
                    IsMain = p.Main
                };

                db.MoldAndProducts.Add(newItem);
            }
            db.SaveChanges();
            return true;
        }
        public List<MoldAndProductDetail> GetList(string moldID)
        {
            return (from m in db.MoldAndProducts
                         join i in db.Items on m.ItemID equals i.ID
                         where m.MoldID == moldID
                         select new MoldAndProductDetail
                         {
                             ItemID = m.ItemID,
                             ItemName = i.Name,
                             Cavity = m.Cavity,
                             IsMain = m.IsMain,
                         }).ToList();
           
        }
    }
}
