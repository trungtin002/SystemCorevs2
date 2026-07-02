using Model.EF;
using Model.View;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Model.Dao
{
    public class M4MRequest3LotDao
    {
        private readonly DataAccess db = null;

        public M4MRequest3LotDao()
        {
            db = new DataAccess();
        }

        public M4MRequest3Lot FindById(long id)
        {
            // Trả về đối tượng tìm được theo ID
            return db.M4MRequest3Lots.Find(id);
        }

        public IPagedList<M4MRequest3LotView> GetListPaging(string searching, bool? type, long? requestId, int page, int pageSize)
        {
            IQueryable<M4MRequest3Lot> query = db.M4MRequest3Lots.AsNoTracking();

            // 2. Thực hiện lọc phía Server (Server-side Filtering)
            if (requestId.HasValue)
            {
                query = query.Where(x => x.IDRequest == requestId.Value);
            }

            if (!string.IsNullOrEmpty(searching))
            {
                var searchLower = searching.ToLower().Trim();
                query = query.Where(x => x.Content.ToLower().Contains(searchLower) 
                                      || x.CreateBy.ToLower().Contains(searchLower));
            }

            if (type.HasValue)
            {
                query = query.Where(x => x.Type == type.Value);
            }

            // 3. Sắp xếp và thực hiện chiếu dữ liệu (Projection) sang DTO để chỉ lấy đủ các cột cần thiết
            var projectedQuery = query.OrderByDescending(x => x.ID)
                                      .Select(x => new M4MRequest3LotView
                                      {
                                          ID = x.ID,
                                          IDRequest = x.IDRequest,
                                          Content = x.Content,
                                          File = x.File,
                                          Type = x.Type,
                                          CreateBy = x.CreateBy,
                                          CreateDate = x.CreateDate
                                      });

            // 4. Phân trang trực tiếp dưới database bằng ToPagedList (Server-side Paging)
            return projectedQuery.ToPagedList(page, pageSize);
        }

        public bool Insert(M4MRequest3Lot entity, HttpPostedFileBase fileUpload, string user)
        {
            try
            {
                // Xử lý upload file đính kèm lên server
                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    string safeFileName = SaveUploadedFile(fileUpload);
                    entity.File = safeFileName;
                }

                // Gán các giá trị kiểm soát hệ thống
                entity.CreateBy = user;
                entity.CreateDate = DateTime.Now;

                // Lưu vào cơ sở dữ liệu
                db.M4MRequest3Lots.Add(entity);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Update(M4MRequest3Lot entity, HttpPostedFileBase fileUpload)
        {
            try
            {
                var originalEntity = db.M4MRequest3Lots.Find(entity.ID);
                if (originalEntity == null)
                {
                    return false;
                }

                // Cập nhật thông tin nghiệp vụ
                originalEntity.Content = entity.Content;
                originalEntity.Type = entity.Type;

                // Xử lý upload file đính kèm mới nếu người dùng thay thế
                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    string safeFileName = SaveUploadedFile(fileUpload);
                    
                    // Nếu đã có file cũ, có thể tiến hành xóa file cũ trên server để dọn dẹp bộ nhớ
                    if (!string.IsNullOrEmpty(originalEntity.File))
                    {
                        DeletePhysicalFile(originalEntity.File);
                    }

                    originalEntity.File = safeFileName;
                }

                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(long id)
        {
            try
            {
                var entity = db.M4MRequest3Lots.Find(id);
                if (entity == null)
                {
                    return false;
                }

                // Xóa file vật lý tương ứng trên server nếu có
                if (!string.IsNullOrEmpty(entity.File))
                {
                    DeletePhysicalFile(entity.File);
                }

                db.M4MRequest3Lots.Remove(entity);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder = "~/Data/M4MRequest3Lots")
        {
            if (file == null || file.ContentLength == 0)
                return null;

            string originalFileName = Path.GetFileName(file.FileName);
            string extension = Path.GetExtension(originalFileName);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            
            // Chuẩn hóa tên file, chỉ giữ lại chữ, số và ký tự gạch dưới, gạch ngang
            string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");
            
            // Tạo tên file duy nhất kết hợp với timestamp để tránh trùng lặp đè file
            string safeFileName = $"{cleanName}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
            
            // Lấy đường dẫn vật lý trên server
            string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fullPath = Path.Combine(folderPath, safeFileName);
            file.SaveAs(fullPath);

            return safeFileName;
        }

        private void DeletePhysicalFile(string fileName, string relativeFolder = "~/Data/M4MRequest3Lots")
        {
            try
            {
                string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
                string fullPath = Path.Combine(folderPath, fileName);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            catch (Exception)
            {
                // Không throw exception khi lỗi xóa file để tránh gián đoạn luồng nghiệp vụ chính
            }
        }

        /// <summary>
        /// Cập nhật kết quả phê duyệt OK/NG cho bản ghi 3Lot
        /// </summary>
        /// <param name="id">Mã định danh bản ghi 3Lot</param>
        /// <param name="type">Trạng thái phê duyệt: True là OK, False là NG</param>
        /// <returns>True nếu thành công, False nếu có lỗi</returns>
        public bool UpdateType(long id, bool? type)
        {
            try
            {
                var entity = db.M4MRequest3Lots.Find(id);
                if (entity == null) return false;
                entity.Type = type;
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
