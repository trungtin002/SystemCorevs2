using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using System.Data.Entity;
using Model.EF;
using Model.ERP;

namespace Model.Dao
{
    public class jobroute_mstDao
    {
        DataAccess db = null;
        DataAccessERP dberp = null;
        public jobroute_mstDao()
        {
            db = new DataAccess();
            dberp = new DataAccessERP();
        }
        public jobroute_mst ViewDetail(string bom, int suffix)
        {
            return dberp.e_jobroute_mst.FirstOrDefault(x => x.job == bom && x.suffix == suffix);
        }
        public IEnumerable<jobroute_mst> ListByBOM(string bom, int suffix)
        {
            var query = dberp.e_jobroute_mst.Where(x=>x.job == bom && x.suffix == suffix);
            return query;
        }
        public bool CheckOpe(string job, string wc)
        {
            return dberp.e_jobroute_mst.Any(x => x.job == job && x.wc == wc);
        }
        public bool CheckFullOpe(string job)
        {
            return (dberp.e_jobroute_mst.Any(x => x.job == job && x.oper_num == 10) && dberp.e_jobroute_mst.Any(x => x.job == job && x.oper_num == 20)) ? true : false;
        }
        public List<string> GetListWC(string job)
        {
            return dberp.e_jobroute_mst.Where(x => x.job == job && x.oper_num == 10).Select(y => y.wc).ToList();
        }
        public int checkOpe(string job)
        {
            bool check10 = dberp.e_jobroute_mst.Any(x => x.job == job && x.oper_num == 10);
            bool check20 = dberp.e_jobroute_mst.Any(x => x.job == job && x.oper_num == 20);
            if (!check10 && !check20)
            {
                return 30;
            }
            else if (!check10)
            {
                return 10;
            }
            else if (!check20)
            {
                return 20;
            }
            else { return 0; }
        }
    }
}
