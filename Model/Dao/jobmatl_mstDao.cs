using Model.EF;
using Model.ERP;
using System.Collections.Generic;
using System.Linq;

namespace Model.Dao
{
    public class jobmatl_mstDao
    {
        DataAccess db = null;
        DataAccessERP dberp = null;
        public jobmatl_mstDao()
        {
            db = new DataAccess();
            dberp = new DataAccessERP();
        }
        public jobmatl_mst ViewDetail(string bom, int suffix)
        {
            return dberp.e_jobmatl_mst.FirstOrDefault(x => x.job == bom && x.suffix == suffix);
        }
        public List<jobmatl_mst> ListByBOM(string bom, int suffix)
        {
            return dberp.e_jobmatl_mst.Where(x => x.job == bom && x.suffix == suffix).ToList();
        }
        public List<jobmatl_mstJoinItem> ListByBOMJoinItem(string bom, int suffix)
        {
            var model = from a in dberp.e_jobmatl_mst
                        join b in dberp.e_item_mst
                        on a.item equals b.item
                        where a.job == bom && a.suffix == suffix
                        select new jobmatl_mstJoinItem
                        {
                            job = a.job,
                            suffix = a.suffix,
                            oper_num = a.oper_num,
                            sequence = a.sequence,
                            units = a.units,
                            item = a.item,
                            u_m = a.u_m,
                            description = a.description,
                            matl_cost_conv = a.matl_cost_conv,
                            matl_qty = a.matl_qty,
                            matl_qty_conv = a.matl_qty_conv,
                            scrap_fact = a.scrap_fact,
                            Uf_BarrelCleaningQty = a.Uf_BarrelCleaningQty,
                            Uf_Color = a.Uf_Color,
                            Uf_JobMatl_AdditionResFlag = a.Uf_JobMatl_AdditionResFlag,
                            Uf_JobMatl_AdjustResFlag = a.Uf_JobMatl_AdjustResFlag,
                            Uf_JobMatl_ControlSupply = a.Uf_JobMatl_ControlSupply,
                            Uf_JobMatl_ItemLongDesc = a.Uf_JobMatl_ItemLongDesc,
                            Uf_JobMatl_MulQty = a.Uf_JobMatl_MulQty,
                            Uf_JobMatl_MulQtyFlag = a.Uf_JobMatl_MulQty,
                            Uf_JobMatl_NonItemFlags = a.Uf_JobMatl_NonItemFlags,
                            Uf_JobMatl_PMTCode = a.Uf_JobMatl_PMTCode,
                            Uf_JobMatl_RefResNum = a.Uf_JobMatl_RefResNum,
                            Uf_JobMatl_RefResSeq = a.Uf_JobMatl_RefResSeq,
                            Uf_JobMatl_RefTask = a.Uf_JobMatl_RefTask,
                            Uf_JobMatl_TmpAdjQty = a.Uf_JobMatl_TmpAdjQty,
                            Uf_JobMatl_TmpInitQty = a.Uf_JobMatl_TmpInitQty,
                            Uf_JobMatl_TmpRetQty = a.Uf_JobMatl_TmpRetQty,
                            Uf_MatDesc = a.Uf_MatDesc,
                            Uf_MixingQty = a.Uf_MixingQty,
                            Uf_TrialQty = a.Uf_TrialQty,
                            site_ref = a.site_ref,
                            Uf_Size = b.Uf_Size
                        };
            return model.ToList();
        }
        public bool CheckNVL(string job, string matl)
        {
            var ListMatl = matl.Split(',').ToList();
            bool check = true;
            foreach (var Ma in ListMatl)
            {
                if (!dberp.e_jobmatl_mst.Any(x => x.job == job && x.item == Ma.Trim()))
                {
                    check = false;
                }
            }
            return check;
        }
        public bool CheckItemNG(string job)
        {
            return dberp.e_jobmatl_mst.Any(x => x.job == job && x.oper_num == 20 && x.item.Contains("NG"));
        }
        public List<string> GetListMatl(string job)
        {
            return dberp.e_jobmatl_mst.Where(x => x.job == job && x.oper_num == 10).Select(y => y.item).ToList();
        }
        public int CheckNVLNG(string job)
        {
            bool check20 = dberp.e_jobmatl_mst.Any(x => x.job == job && x.oper_num == 20 && x.item.Contains("NG"));
            bool check10 = dberp.e_jobmatl_mst.Any(x => x.job == job && x.oper_num == 10 && x.item.Contains("NG"));
            if (!check20 && check10)
            {
                return 30;
            }
            else if (!check20)
            {
                return 20;
            }
            else if (check10) { return 10; }
            else { return 0; }
        }
        public int checkOpe(string job)
        {
            bool check10 = dberp.e_jobmatl_mst.Any(x => x.job == job && x.oper_num == 10);
            bool check20 = dberp.e_jobmatl_mst.Any(x => x.job == job && x.oper_num == 20);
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
