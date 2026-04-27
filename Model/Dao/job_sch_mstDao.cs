using Model.EF;
using Model.ERP;
using System;
using System.Linq;

namespace Model.Dao
{
    public class job_sch_mstDao
    {
        
        DataAccessERP dberp = null;
        public job_sch_mstDao()
        {
            
            dberp = new DataAccessERP();
        }
        public job_sch_mst ViewDetail(string BOM, int suffix)
        {
            return dberp.e_job_sch_mst.FirstOrDefault(x => x.job == BOM && x.suffix == suffix);
        }
        public bool ChangeEndDateVersion(string BOM, int suffix, DateTime startDate, DateTime endDate)
        {
            try
            {
                var newBOM = ViewDetail(BOM, suffix);
                newBOM.start_date = startDate;
                newBOM.end_date = endDate;
                if (suffix != 0) 
                {
                    var oldBOM = ViewDetail(BOM, suffix - 1);
                    if (oldBOM.end_date > DateTime.Now)
                    {
                        oldBOM.end_date = startDate.AddMonths(1);
                    }
                }               
                dberp.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
       
    }

}
