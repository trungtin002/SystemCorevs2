using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.Dao
{
    public class AssetComponerDao
    {
        private DataAccess db = null;

        public AssetComponerDao()
        {
            db = new DataAccess();
        }

        // Tầng DAO: Thực hiện thêm mới linh kiện vào Database
        public long Insert(AssetComponer entity)
        {
            // Tự động sinh ID bằng cách lấy Max(ID) + 1 vì cột ID trong DB không phải Identity
            long maxId = 0;
            if (db.AssetComponers.Any())
            {
                maxId = db.AssetComponers.Max(x => x.ID);
            }
            entity.ID = maxId + 1;
            entity.CreateDate = DateTime.Now;
            db.AssetComponers.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }

        // Tầng DAO: Truy vấn danh sách linh kiện của tài sản
        // Áp dụng tối ưu AsNoTracking và Projection chỉ lấy đủ cột cần thiết
        public List<AssetComponerViewModel> ListByAssetId(string assetId)
        {
            var query = from ac in db.AssetComponers.AsNoTracking()
                        join i in db.Items.AsNoTracking() on ac.ItemID equals i.ID into joinedItems
                        from item in joinedItems.DefaultIfEmpty()
                        where ac.IDAsset == assetId
                        orderby ac.CreateDate descending
                        select new AssetComponerViewModel
                        {
                            ID = ac.ID,
                            ItemID = ac.ItemID,
                            ItemName = item != null ? item.Name : "Không xác định",
                            ProCode = ac.ProCode,
                            PO = ac.PO,
                            POLine = ac.POLine,
                            IDAsset = ac.IDAsset,
                            IDFast = ac.IDFast,
                            CreateBy = ac.CreateBy,
                            CreateDate = ac.CreateDate
                        };

            return query.Take(100).ToList(); // Giới hạn 100 bản ghi để tối ưu hiệu năng đọc
        }
    }
}
