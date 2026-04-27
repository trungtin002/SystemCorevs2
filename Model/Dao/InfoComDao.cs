using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using Model.Code;

namespace Model.Dao
{
    public class InfoComDao
    {
        DataAccess db = null;
        public InfoComDao()
        {
            db = new DataAccess();
        }
        public bool Update(InfoCom item)
        {
            try
            {
                var cate = db.InfoComs.Find(item.ID);

                cate.Background1 = item.Background1;
                cate.Background2 = item.Background2;
                cate.Name = item.Name;
                cate.FullName = item.FullName;
                cate.Logo1 = item.Logo1;
                cate.Logo2 = item.Logo2;
                cate.Logo3 = item.Logo3;
                cate.Address = item.Address;
                cate.TaxCode = item.TaxCode;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public InfoCom ViewDetail(string id)
        {
            return db.InfoComs.Find(id);
        }
    }
}
