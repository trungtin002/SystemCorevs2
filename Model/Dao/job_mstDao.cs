using Model.EF;
using Model.ERP;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using static iTextSharp.text.pdf.AcroFields;

namespace Model.Dao
{
    public class job_mstDao
    {
        DataAccess db = null;
        DataAccessERP dberp = null;
        public job_mstDao()
        {
            db = new DataAccess();
            dberp = new DataAccessERP();
        }
        public List<job_mst> GetIDBOM(string item)
        {
            return dberp.e_job_mst.Where(x => x.item == item && (x.type == "S" || x.type == "E")).ToList();
        }
        public job_mst ViewDetail(string BOM, int suffix)
        {
            return dberp.e_job_mst.FirstOrDefault(x => x.job == BOM && x.suffix == suffix);
        }
        public List<job_mst> ListApprovePedding(string type)
        {
            return dberp.e_job_mst.Where(x => x.Uf_ApprovalStat.Contains("P") && x.job.Contains("82-")).ToList();
        }
        public IEnumerable<job_mstApprove> ListVersion(string searchString, string type, int page, int pageSize)
        {
            var query = (from job in dberp.e_job_mst
                        where job.type == "E" && job.job.Contains("82-")
                        select new job_mstApprove
                        {
                            job = job.job,
                            suffix = job.suffix,
                            Uf_BOMPhase  =job.Uf_BOMPhase,
                            item = job.item,
                            ItemName = "",
                            Uf_Note = job.Uf_Note,
                            Uf_ApprovalStat = job.Uf_ApprovalStat,
                            StartDate = null,
                            EndDate = null,
                        }).OrderByDescending(x=>x.job).ToList();
            switch (type)
            {
                case "A":
                    query = query.Where(x => x.Uf_ApprovalStat == "A").ToList(); 
                    break;
                case "R":
                    query = query.Where(x => x.Uf_ApprovalStat == "R").ToList();
                    break;
                case "P":
                    query = query.Where(x => x.Uf_ApprovalStat == "P").ToList();
                    break;

            }
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.item.Contains(searchString) || x.job.Contains(searchString)).ToList();
            }
            return query.ToPagedList(page, pageSize);
        }
        public bool ApproveBOM(string BOM, int suffix)
        {
            try
            {
                var item = ViewDetail(BOM, suffix);
                item.Uf_ApprovalStat = "A";
                dberp.SaveChanges();
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool RefuseBOM(string BOM, int suffix)
        {
            try
            {
                var item = ViewDetail(BOM, suffix);
                item.Uf_ApprovalStat = "P";
                dberp.SaveChanges();
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }
        public bool RejectedBOM(string BOM, int suffix)
        {
            try
            {
                var item = ViewDetail(BOM, suffix);
                item.Uf_ApprovalStat = "R";
                dberp.SaveChanges();
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public List<check_job> ListAll(string searchString)
        {
            var modelCurrent = dberp.e_job_mst.Where(x => x.type == "S");
            var modelJob = dberp.e_job_mst.Where(x => x.type == "J");
            var modelEstimate = dberp.e_job_mst.Where(x => x.type == "E");
            var modelcheck = new List<check_job> { };
            foreach (var BOMJ in modelJob)
            {
                int countJ = dberp.e_jobmatl_mst.Where(x => x.job == BOMJ.job).Count();
                var jobC = modelCurrent.Where(x => x.item == BOMJ.item);
                var jobE = modelEstimate.Where(x => x.item == BOMJ.item);
                int countC = 0;
                int countE = 0;

                if ((jobC.Count() > 0 || jobE.Count() > 0) && countJ > 0)
                {
                    foreach (var item in jobC)
                    {
                        countC = dberp.e_jobmatl_mst.Where(x => x.job == item.job).Count();
                        if (countJ != countC && countC != 0)
                        {
                            var check = new check_job { job = BOMJ.job, count_materialC = countJ };
                            check.jobC = item.job;
                            check.count_materialJ = countC;
                            modelcheck.Add(check);
                        }
                    }
                    foreach (var item in jobE)
                    {
                        countE = dberp.e_jobmatl_mst.Where(x => x.job == item.job).Count();
                        if (countJ != countE && countE != 0)
                        {
                            var check = new check_job { job = BOMJ.job, count_materialC = countJ };
                            check.jobE = item.job;
                            check.count_materialE = countE;
                            modelcheck.Add(check);
                        }
                    }
                }
            }
            return modelcheck;
        }
        public List<jobmatl_mst> checkBomDetail(string job)
        {
            var ListJob = job.Split(',');
            var model = new List<jobmatl_mst> { };
            var k1 = ListJob[0];
            var k2 = ListJob[1];
            var k3 = "       " + ListJob[2];
            var jobJ = dberp.e_jobmatl_mst.Where(x => x.job == k1).ToList();
            var jobE = dberp.e_jobmatl_mst.Where(x => x.job == k2).ToList();
            var jobC = dberp.e_jobmatl_mst.Where(x => x.job == k3).ToList();
            model.AddRange(jobJ);
            model.AddRange(jobE);
            model.AddRange(jobC);
            return model;
        }
    }

}
