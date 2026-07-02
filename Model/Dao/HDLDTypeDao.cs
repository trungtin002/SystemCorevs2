using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using PagedList;

namespace Model.Dao
{
    public class HDLDTypeDao
    {
        private readonly DataAccess db = null;

        public HDLDTypeDao()
        {
            db = new DataAccess();
        }

        /// <summary>
        /// Lấy danh sách loại hợp đồng phân trang tối ưu
        /// </summary>
        public IPagedList<HDLDType> GetListPaged(string searchString, int page, int pageSize)
        {
            // Tối ưu hóa đọc dữ liệu với AsNoTracking và lọc phía Server
            var query = db.HDLDTypes.AsNoTracking().Where(x => x.Status == true);
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.Name.Contains(searchString));
            }
            return query.OrderBy(x => x.ID).ToPagedList(page, pageSize);
        }

        /// <summary>
        /// Lấy tất cả loại hợp đồng đang hoạt động
        /// </summary>
        public List<HDLDType> ListActive()
        {
            return db.HDLDTypes.AsNoTracking().Where(x => x.Status == true).OrderBy(x => x.ID).ToList();
        }

        /// <summary>
        /// Lấy chi tiết loại hợp đồng
        /// </summary>
        public HDLDType GetById(int id)
        {
            return db.HDLDTypes.Find(id);
        }

        /// <summary>
        /// Thêm mới loại hợp đồng
        /// </summary>
        public int Insert(HDLDType item)
        {
            item.Status = true;
            db.HDLDTypes.Add(item);
            db.SaveChanges();
            return item.ID;
        }

        /// <summary>
        /// Cập nhật loại hợp đồng
        /// </summary>
        public bool Update(HDLDType item)
        {
            try
            {
                var original = db.HDLDTypes.Find(item.ID);
                if (original == null) return false;

                original.Name = item.Name;
                if (item.ContractFile != null)
                {
                    original.ContractFile = item.ContractFile;
                }
                if (item.AppendixFile != null)
                {
                    original.AppendixFile = item.AppendixFile;
                }
                original.SignerID = item.SignerID;
                original.SignerName = item.SignerName;
                original.PositionID = item.PositionID;
                original.PositionName = item.PositionName;
                original.IsLabor = item.IsLabor;

                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Xóa mềm loại hợp đồng (Status = false)
        /// </summary>
        public bool Delete(int id)
        {
            try
            {
                var item = db.HDLDTypes.Find(id);
                if (item == null) return false;

                item.Status = false;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
