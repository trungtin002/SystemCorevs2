using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class BOMItemDetailDao
    {
        DataAccess db = null;
        public BOMItemDetailDao()
        {
            db = new DataAccess();
        }
        public List<BOMTree> BOMTraceability(string itemid)
        {
            try
            {
                List<BOMTree> listall = new List<BOMTree>();
                var bom = db.BOMItems.Where(x => x.TypeName == "B" && x.IDItem == itemid).OrderByDescending(x => x.ModifyDate).FirstOrDefault();

                var model = (from a in db.BOMItemDetails
                             join i in db.Items
                              on a.ItemID equals i.ID
                             where a.ID == bom.ID
                             select new BOMTree
                             {
                                 IDBOM = a.ID,
                                 ItemID = a.ItemID,
                                 ItemName = a.MaterialName,
                                 ItemUnit = a.Unit,
                                 Quatity = a.Quatity,
                                 ItemImg = i.Img,
                                 ItemParent = itemid,
                                 SLDoc = 0,
                                 QuatityDefault =0
                             }).Distinct();

                listall.AddRange(model);
                foreach (var item in model)
                {
                    try
                    {
                        listall.AddRange(BOMTraceability(item.ItemID));
                    }
                    catch { }
                }
                return listall;
            }
            catch { return null; }
        }
    }
}
