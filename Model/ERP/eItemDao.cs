using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.EF;
using Model.Code;
using Model.Dao;

namespace Model.ERP
{
    public class eItemDao
    {
        DataAccessERP db = null;
      
        public eItemDao()
        {
            db = new DataAccessERP();
        }

        public IEnumerable<item_mst> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = db.e_item_mst.Where(x=>x.site_ref=="PTE");
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.item.Contains(searchString) || x.description.Contains(searchString) || x.overview.Contains(searchString) || x.Uf_ItemGroup.Contains(searchString));
            }
            model = model.OrderByDescending(x => x.item);
            return model.ToPagedList(page, pageSize);
        }

        public item_mst ViewItemDetail(string iditem)
        {
            return db.e_item_mst.Find("PTE", iditem);
        }
        public string GetName(string iditem)
        {
            return db.e_item_mst.Find("PTE", iditem).description;
        }
        //lấy tên khuôn
        public item_mst GetMold(string idmold)
        {
            return db.e_item_mst.FirstOrDefault(x=>x.Uf_Mold == idmold);
        }

        public item_mst ViewDetail1(string id)
        {
            return db.e_item_mst.FirstOrDefault(x => x.item == id);
        }
        public ItemTam ViewDetail(string id)
        {
            var itemE = db.e_item_mst.FirstOrDefault(x => x.item == id);
            var itemTam = new ItemTam
            {
                ABCCode = itemE.abc_code,
                CodeMethod = itemE.cost_method,
                CodeType = itemE.cost_type,
                ItemCode = itemE.item,
                Name = itemE.description,
                ProductCode = itemE.product_code,
                Source = itemE.p_m_t_code,
                UM = itemE.u_m,
                TypeItem = itemE.matl_type,
                ItemGroup = itemE.Uf_ItemGroup
            };
            return itemTam;
        }

       

    }
}
