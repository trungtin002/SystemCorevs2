using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class CRMCustomerNDADao
    {
        DataAccess db = null;
        public CRMCustomerNDADao()
        {
            db = new DataAccess();
        }
        public CRMCustomerNDA ViewDetail(long id)
        {
            return db.CRMCustomerNDAs.Find(id);
        }
        public IEnumerable<CRMCustomerNDA> GetList(long id)
        {
            var model = db.CRMCustomerNDAs.Where(x=>x.CustomerID == id).ToList();
            return model;
        }
        public bool Insert(long id, string description, string linkFile, string user) 
        {
            var model = new CRMCustomerNDA();
            model.CustomerID = id;
            model.Description = description;
            model.LinkFile  = linkFile;
            model.CreateDate = DateTime.Now;
            model.CreateBy = user;
            db.CRMCustomerNDAs.Add(model);
            db.SaveChanges();
            return true;
        }
    }
}
