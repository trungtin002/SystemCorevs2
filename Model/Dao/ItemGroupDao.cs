using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;


namespace Model.Dao
{
    public class ItemGroupDao
    {
        DataAccess db = null;
        public ItemGroupDao()
        {
            db = new DataAccess();
        }

        public List<ItemGroup> ListAll()
        {
            return db.ItemGroups.OrderBy(x=>x.Order).ToList();
        }
        public ItemGroup ViewDetail(string id)
        {
            return db.ItemGroups.Find(id);
        }
    }
}
