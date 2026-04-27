using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class FactoryDao
    {
        DataAccess db;
        public FactoryDao() 
        {
            db = new DataAccess();
        }
        public Factory ViewDetail(string id)
        {
            return db.Factorys.Find(id);
        }
        public IEnumerable<Factory> ListAllFactory()
        {
            return db.Factorys.ToList();
        }
    }
}
