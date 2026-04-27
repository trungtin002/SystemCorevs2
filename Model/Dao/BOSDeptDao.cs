using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Model.Dao
{
    public class BOSDeptDao
    {
        DataAccess db = null;
        public BOSDeptDao()
        {
            db = new DataAccess();
        }
        public IEnumerable<BOSDept> ListAll()
        {
            return db.BOSDepts;
        }
        public IEnumerable<BOSDept> ListAllGanted()
        {
            return db.BOSDepts.Where(x => x.Type == 0);
        }
        public IEnumerable<BOSDept> ListAllGant()
        {
            return db.BOSDepts.Where(x => x.Type == 1);
        }
        public BOSDept ViewDetail(long ID)
        {
            return db.BOSDepts.Find(ID);
        }
    }
}
