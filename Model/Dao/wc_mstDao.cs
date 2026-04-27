
using Model.ERP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using System.Data.Entity;
using Model.EF;
using Model.Code;

namespace Model.Dao
{
    public class wc_mstDao
    {
        DataAccessERP db = null;
        DataAccess db1 = null;
        public wc_mstDao()
        {
            db = new DataAccessERP();
            db1 = new DataAccess();
        }
        public IEnumerable<wc_mst> ListAll()
        {
            return db.e_wc_mst;
        }
        public wc_mst ViewDetail(string wc)
        {
            return db.e_wc_mst.FirstOrDefault(x => x.wc == wc) ?? new wc_mst();
        }
    }
}
