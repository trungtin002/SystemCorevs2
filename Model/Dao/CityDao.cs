using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;


namespace Model.Dao
{
    public class CityDao
    {
        DataAccess db = null;
        public CityDao()
        {
            db = new DataAccess();
        }

        public List<City> ListAll()
        {
            return db.Citys.ToList();
        }
        public City ViewDetail(long id)
        {
            return db.Citys.Find(id);
        }
    }
}
