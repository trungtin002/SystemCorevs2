using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Dao
{
    public class AssetItemDao
    {
        private DataAccess db = null;

        public AssetItemDao()
        {
            db = new DataAccess();
        }

        public long Insert(AssetItem entity)
        {
            entity.CreateDate = DateTime.Now;
            db.AssetItems.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }

        public List<AssetItemViewModel> ListByAssetId(string assetId)
        {
            // AsNoTracking + Projection: chỉ lấy cột cần thiết, không EF tracking
            var query = from ai in db.AssetItems.AsNoTracking()
                        join i in db.Items.AsNoTracking() on ai.ItemID equals i.ID into joinedItems
                        from item in joinedItems.DefaultIfEmpty()
                        where ai.AssetID == assetId
                        orderby ai.CreateDate descending
                        select new AssetItemViewModel
                        {
                            ID = ai.ID,
                            ItemID = ai.ItemID,
                            ItemName = item != null ? item.Name : "Không xác định",
                            Reason = ai.Reason,
                            Cost = ai.Cost,
                            CreateBy = ai.CreateBy,
                            CreateDate = ai.CreateDate,
                            AssetID = ai.AssetID
                        };

            return query.Take(50).ToList(); // Giới hạn 50 bản ghi nâng cấp gần nhất
        }
        public object ListUpgradesDto(string assetId)
        {
            var list = ListByAssetId(assetId);
            return list.Select(x => new {
                x.ID,
                x.ItemID,
                x.ItemName,
                x.Reason,
                Cost = x.Cost.HasValue ? x.Cost.Value : 0,
                x.CreateBy,
                FormattedDate = x.CreateDate.HasValue ? x.CreateDate.Value.ToString("dd/MM/yyyy") : ""
            }).ToList();
        }
    }
}
