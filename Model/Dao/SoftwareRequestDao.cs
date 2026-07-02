using Model.EF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using PagedList;
using System.IO;
using System.Web;
using System.Text.RegularExpressions;

namespace Model.Dao
{
    public class SoftwareRequestDao
    {
        private readonly DataAccess db;

        public SoftwareRequestDao()
        {
            db = new DataAccess();
        }

        /// <summary>
        /// Lấy chi tiết yêu cầu theo ID
        /// </summary>
        public SoftwareRequest GetById(long id)
        {
            return db.SoftwareRequests.Find(id);
        }

        /// <summary>
        /// Lấy danh sách yêu cầu phần mềm có phân trang, projection DTO, AsNoTracking và lọc phía Server
        /// </summary>
        public IPagedList<SoftwareRequestDto> GetListPaged(string searchString, int? status, int pageIndex, int pageSize)
        {
            // Sử dụng AsNoTracking để tối ưu hóa bộ nhớ chỉ đọc
            var query = db.SoftwareRequests.AsNoTracking().AsQueryable();

            // Lọc dữ liệu phía Server trước khi nạp vào RAM (.ToList())
            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.Title.Contains(searchString) || x.Reason.Contains(searchString));
            }

            var joinedQuery = from r in query
                              join u in db.Personals on r.RequestedBy equals u.ID into reqJoin
                              from requester in reqJoin.DefaultIfEmpty()
                              select new SoftwareRequestDto
                              {
                                  ID = r.ID,
                                  Title = r.Title,
                                  Status = r.Status,
                                  CreateBy = r.CreateBy,
                                  RequestedBy = r.RequestedBy,
                                  RequesterFullName = requester != null ? requester.Name : "",
                                  CreateDate = r.CreateDate,
                                  DefineteDate = r.DefineteDate
                              };

            // Phân trang kết hợp Projection bằng ToPagedList của thư viện PagedList
            return joinedQuery
                .OrderByDescending(x => x.ID)
                .ToPagedList(pageIndex, pageSize);
        }

        /// <summary>
        /// BƯỚC 1: Tạo yêu cầu
        /// </summary>
        public long CreateRequest(SoftwareRequest entity, string username)
        {
            entity.CreateBy = username;
            if (string.IsNullOrEmpty(entity.RequestedBy))
            {
                var user = db.Users.Find(username);
                entity.RequestedBy = user != null ? user.CodeID : username;
            }
            entity.CreateDate = DateTime.Now;
            entity.Status = 0; // Chờ TBP duyệt
            db.SoftwareRequests.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }

        /// <summary>
        /// BƯỚC 2: TBP Duyệt (hoặc Từ chối)
        /// </summary>
        public bool ApproveStep2(long id, bool isApproved, string note, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 0) return false;

            if (!CheckIsTbp(request.CreateBy, username)) return false;

            request.Approve1_By = username;
            request.Approve1_Date = DateTime.Now;
            request.Approve1_Note = note;
            request.Approve1_Status = isApproved;
            
            // Nếu duyệt chuyển sang 1 (Chờ IT duyệt), từ chối chuyển sang -1 (Hủy/Sửa)
            request.Status = isApproved ? 1 : -1;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 3: TBP IT Duyệt, Giao Dev & Chốt ước tính cùng lúc (tích hợp bước 4 cũ)
        /// </summary>
        public bool ApproveStep3WithEstimate(long id, bool isFeasible, string devId, string note,
            int? estimateHour, decimal? totalCost, string costDesc,
            HttpPostedFileBase requirementFile, DateTime? definiteDate, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 1) return false;

            // Kiểm tra quyền "Approve" của người dùng đang đăng nhập
            if (!new PermissionDao().CheckPermissionPRO("ApproveDev", username)) return false;

            request.AbilityIT = isFeasible;
            request.Approve2_By = username;
            request.Approve2_Date = DateTime.Now;
            request.Approve2_Note = note;
            request.Approve2_Status = isFeasible;

            if (isFeasible)
            {
                // Chỉ giao cho Dev nếu có quyền "ListDEV" 
                if (new PermissionDao().CheckPermissionPRO("ListDEV", username))
                {
                    request.Implementer = devId; 
                }

                // Lưu các thông số ước tính (từ bước 4 cũ)
                if (estimateHour.HasValue) request.EstimateHour = estimateHour;
                if (totalCost.HasValue) request.TotalMarti = totalCost;
                if (!string.IsNullOrEmpty(costDesc)) request.DescriptCost = costDesc;

                // Bỏ phần up file và chọn ngày dự kiến đi theo yêu cầu

                // Bỏ bước 4 cũ (status 2) → nhảy thẳng sang bước phê duyệt song phương (status 2)
                request.Status = 2;
            }
            else
            {
                request.Status = -2; // Không khả thi → Hủy
            }

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 3: Lưu khảo sát, thông số ước tính và phân công Dev (chưa phê duyệt)
        /// </summary>
        public bool SaveEvaluationStep3(long id, string devId, int? estimateHour, decimal? totalCost, string costDesc, string note, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 1) return false;

            // Kiểm tra quyền liệt kê Dev và đánh giá khảo sát
            if (!new PermissionDao().CheckPermissionPRO("ListDEV", username)) return false;

            // Lưu thông tin Dev phụ trách và các thông số kỹ thuật ước tính
            request.Implementer = devId;
            request.EstimateHour = estimateHour;
            request.TotalMarti = totalCost;
            request.DescriptCost = costDesc;
            request.Approve2_Note = note; // Ghi nhận ý kiến khảo sát ban đầu
            
            // Lưu thông tin người thực hiện đánh giá khảo sát
            request.ModifyBy = username;
            request.ModifyDate = DateTime.Now;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 4: IT Manager phê duyệt đồng ý thực hiện hoặc từ chối (Không khả thi)
        /// </summary>
        public bool ApproveStep4(long id, bool isApproved, string note, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            // Phải ở trạng thái 1 và đã được ghi nhận thông số đánh giá khảo sát ở Bước 3
            if (request == null || request.Status != 1 || !request.EstimateHour.HasValue) return false;

            // Kiểm tra quyền "ApproveDev" của người phê duyệt (IT Manager)
            if (!new PermissionDao().CheckPermissionPRO("ApproveDev", username)) return false;

            request.AbilityIT = isApproved;
            request.Approve2_By = username;
            request.Approve2_Date = DateTime.Now;
            request.Approve2_Status = isApproved;

            // Ghi nhận nhận xét của IT Manager
            if (!string.IsNullOrEmpty(note))
            {
                if (!string.IsNullOrEmpty(request.Approve2_Note))
                {
                    request.Approve2_Note = request.Approve2_Note + "\n[IT Manager]: " + note;
                }
                else
                {
                    request.Approve2_Note = "[IT Manager]: " + note;
                }
            }

            if (isApproved)
            {
                // Đồng ý thực hiện -> chuyển trạng thái 2 (Thống nhất yêu cầu)
                request.Status = 2;
            }
            else
            {
                // Từ chối (Không khả thi) -> Hủy bỏ yêu cầu (-2)
                request.Status = -2;
            }

            db.SaveChanges();
            return true;
        }



        /// <summary>
        /// BƯỚC 4: Thu thập yêu cầu, UI & Dev chốt Ngày dự kiến (hỗ trợ đính kèm File và các trường nullable)
        /// </summary>
        public bool UpdateEstimateStep4(long id, int? estimateHour, decimal? totalCost, string costDesc, HttpPostedFileBase requirementFile, DateTime? definiteDate, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 2) return false;

            if (!CheckIsDev(request.Implementer, username)) return false;

            // Xử lý upload file tài liệu yêu cầu nếu có
            if (requirementFile != null && requirementFile.ContentLength > 0)
            {
                string relativeFolder = "~/Data/SoftwareRequest";
                string safeFileName = SaveUploadedFile(requirementFile, relativeFolder);
                request.UIRequest = safeFileName; 
            }

            request.EstimateHour = estimateHour;
            request.TotalMarti = totalCost;
            request.DescriptCost = costDesc;
            request.DefineteDate = definiteDate;
            request.ModifyBy = username;
            request.ModifyDate = DateTime.Now;
            request.Status = 3; // Chờ Dev & Người tạo cùng click duyệt

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 4 (cũ Bước 5): Dev & Người tạo cùng Click Duyệt (Duyệt song phương) + cập nhật file/ngày dự kiến
        /// </summary>
        public bool ApproveStep5WithFileDate(long id, bool isApproved, string note,
            HttpPostedFileBase requirementFile, DateTime? definiteDate, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 2) return false;

            // Kiểm tra vai trò dựa trên người tạo và người thực hiện
            bool isDev = !string.IsNullOrEmpty(request.Implementer) &&
                         username.Equals(request.Implementer, StringComparison.OrdinalIgnoreCase);
            bool isCreator = username.Equals(request.CreateBy, StringComparison.OrdinalIgnoreCase);

            if (isDev)
            {
                request.Approve3_By = username;
                request.Approve3_Date = DateTime.Now;
                request.Approve3_Note = note;
                request.Approve3_Status = isApproved;
            }
            else if (isCreator)
            {
                request.Approve4_By = username;
                request.Approve4_Date = DateTime.Now;
                request.Approve4_Note = note;
                request.Approve4_Status = isApproved;
            }
            else
            {
                return false;
            }

            // Cập nhật file và ngày dự kiến hoàn thành nếu có truyền vào
            if (requirementFile != null && requirementFile.ContentLength > 0)
            {
                string relativeFolder = "~/Data/SoftwareRequest";
                request.UIRequest = SaveUploadedFile(requirementFile, relativeFolder);
            }
            if (definiteDate.HasValue)
            {
                request.DefineteDate = definiteDate;
            }

            // Nếu một trong hai bên từ chối
            if (isApproved == false)
            {
                request.Status = -1; // Hủy/Sửa
            }
            // Nếu cả hai bên đã duyệt thành công
            else if (request.Approve3_Status == true && request.Approve4_Status == true)
            {
                request.Status = 3; // Chuyển sang Dev thực hiện (status 3 thay vì 4)
            }

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 5 (cũ Bước 6): Dev thực hiện & Cập nhật chi phí thực tế
        /// </summary>
        public bool ImplementStep6(long id, int actualTime, decimal actualMoney, DateTime datePublish, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 3) return false; // Status 3 thay vì 4

            if (!CheckIsDev(request.Implementer, username)) return false;

            request.ActualTime = actualTime;
            request.ActualMoney = actualMoney;
            request.DatePublish = datePublish;
            request.Status = 4; // Hoàn thành, chờ IT Manager Close (status 4 thay vì 5)

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// BƯỚC 6 (cũ Bước 7): IT Manager Duyệt hoàn thành (Close)
        /// </summary>
        public bool CloseStep7(long id, bool isClosed, string note, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != 4) return false; // Status 4 thay vì 5

            if (!CheckIsItManager(username)) return false;

            request.Approve5_By = username;
            request.Approve5_Date = DateTime.Now;
            request.Approve5_Note = note;
            request.Approve5_Status = isClosed;
            
            // Nếu duyệt đóng -> chuyển trạng thái 6 (Closed), nếu không -> quay lại 3 (Yêu cầu làm lại)
            request.Status = isClosed ? 6 : 3;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Kiểm tra người dùng có phải là Trưởng bộ phận (TBP) của người tạo hay không (dựa trên Sep2 của PersonalGroup)
        /// </summary>
        public bool CheckIsTbp(string creatorUsername, string approvingUsername)
        {
            if (string.IsNullOrEmpty(creatorUsername) || string.IsNullOrEmpty(approvingUsername)) return false;
            if (approvingUsername.Equals("admin", StringComparison.OrdinalIgnoreCase)) return true;

            var creatorUser = db.Users.Find(creatorUsername);
            var creatorPersonal = creatorUser != null ? db.Personals.Find(creatorUser.CodeID) : null;
            var creatorGroup = creatorPersonal != null ? db.PersonalGroups.Find(creatorPersonal.GroupID) : null;
            string creatorTbpCode = creatorGroup?.Sep2;

            if (string.IsNullOrEmpty(creatorTbpCode)) return false;

            var approvingUser = db.Users.Find(approvingUsername);
            if (approvingUser == null) return false;

            return !string.IsNullOrEmpty(approvingUser.CodeID) && approvingUser.CodeID.Equals(creatorTbpCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Kiểm tra người dùng có phải là Trưởng bộ phận IT (IT Manager) hay không (dựa trên Sep2 của IT Group)
        /// </summary>
        public bool CheckIsItManager(string approvingUsername)
        {
            if (string.IsNullOrEmpty(approvingUsername)) return false;
            if (approvingUsername.Equals("admin", StringComparison.OrdinalIgnoreCase)) return true;

            var itGroup = db.PersonalGroups.Find(1L);
            string itTbpCode = itGroup?.Sep2;

            if (string.IsNullOrEmpty(itTbpCode)) return false;

            var approvingUser = db.Users.Find(approvingUsername);
            if (approvingUser == null) return false;

            return !string.IsNullOrEmpty(approvingUser.CodeID) && approvingUser.CodeID.Equals(itTbpCode, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Kiểm tra người dùng có phải là Dev (được phân công hoặc có quyền DEVSOFTWARE) hay không
        /// </summary>
        public bool CheckIsDev(string implementer, string username)
        {
            if (string.IsNullOrEmpty(username)) return false;
            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase)) return true;

            var user = db.Users.Find(username);
            string userCode = user != null ? user.CodeID : "";

            bool isAssigned = !string.IsNullOrEmpty(implementer) && 
                              (username.Equals(implementer, StringComparison.OrdinalIgnoreCase) || 
                               (!string.IsNullOrEmpty(userCode) && userCode.Equals(implementer, StringComparison.OrdinalIgnoreCase)));

            bool hasPermission = new PermissionDao().CheckPermissionPRO("DEVSOFTWARE", username);

            return isAssigned || hasPermission;
        }

        /// <summary>
        /// Lưu file tải lên máy chủ
        /// </summary>
        public static string SaveUploadedFile(HttpPostedFileBase file, string relativeFolder)
        {
            if (file == null || file.ContentLength == 0)
                return null;

            string originalFileName = Path.GetFileName(file.FileName);
            string extension = Path.GetExtension(originalFileName);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);
            string cleanName = Regex.Replace(nameWithoutExt, @"[^a-zA-Z0-9_-]", "_");
            
            // Thêm định danh Guid duy nhất để tránh xung đột trùng tên
            string safeFileName = cleanName + "_" + Guid.NewGuid().ToString().Substring(0, 8) + extension;

            string folderPath = HttpContext.Current.Server.MapPath(relativeFolder);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, safeFileName);
            file.SaveAs(fullPath);

            return safeFileName;
        }

        /// <summary>
        /// Sửa yêu cầu (quay lại từ bước Từ chối)
        /// </summary>
        public bool EditRequest(SoftwareRequest entity, string username)
        {
            var request = db.SoftwareRequests.Find(entity.ID);
            if (request == null || request.Status != -1) return false;

            // Kiểm tra quyền: Chỉ người tạo mới được sửa
            if (!request.CreateBy.Equals(username, StringComparison.OrdinalIgnoreCase)) return false;

            // Cập nhật các thông tin cơ bản
            request.Title = entity.Title;
            request.Reason = entity.Reason;
            request.SaveMoney = entity.SaveMoney;
            request.DescriptionSave = entity.DescriptionSave;
            request.HasDecision = entity.HasDecision;
            request.DecisionNo = entity.DecisionNo;
            request.ModifyBy = username;
            request.ModifyDate = DateTime.Now;

            // Đưa trạng thái về Chờ TBP duyệt (Status = 0)
            request.Status = 0;

            // Reset toàn bộ thông tin phê duyệt cũ của các bước
            request.Approve1_By = null;
            request.Approve1_Date = null;
            request.Approve1_Note = null;
            request.Approve1_Status = null;

            request.AbilityIT = null;
            request.CoU = null;
            request.Approve2_By = null;
            request.Approve2_Date = null;
            request.Approve2_Note = null;
            request.Approve2_Status = null;

            request.EstimateHour = null;
            request.TotalMarti = null;
            request.DescriptCost = null;
            request.UIRequest = null;
            request.DefineteDate = null;

            request.Approve3_By = null;
            request.Approve3_Date = null;
            request.Approve3_Note = null;
            request.Approve3_Status = null;

            request.Approve4_By = null;
            request.Approve4_Date = null;
            request.Approve4_Note = null;
            request.Approve4_Status = null;

            request.Implementer = null;
            request.ActualTime = null;
            request.ActualMoney = null;
            request.DatePublish = null;

            request.Approve5_By = null;
            request.Approve5_Date = null;
            request.Approve5_Note = null;
            request.Approve5_Status = null;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Hủy yêu cầu (khi bị Từ chối)
        /// </summary>
        public bool CancelRequest(long id, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null || request.Status != -1) return false;

            // Kiểm tra quyền: Chỉ người tạo mới được hủy
            if (!request.CreateBy.Equals(username, StringComparison.OrdinalIgnoreCase)) return false;

            // Chuyển sang trạng thái Không khả thi/Đã hủy (Status = -2)
            request.Status = -2;
            request.ModifyBy = username;
            request.ModifyDate = DateTime.Now;

            db.SaveChanges();
            return true;
        }

        /// <summary>
        /// Áp dụng bộ lọc cho báo cáo yêu cầu phần mềm
        /// </summary>
        private IQueryable<SoftwareRequest> ApplyReportFilters(int? status, int? month, int? year, long? departmentId, string devId)
        {
            var query = db.SoftwareRequests.AsNoTracking().AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (year.HasValue)
            {
                query = query.Where(x => x.CreateDate.HasValue && x.CreateDate.Value.Year == year.Value);
            }
            if (month.HasValue)
            {
                query = query.Where(x => x.CreateDate.HasValue && x.CreateDate.Value.Month == month.Value);
            }

            if (!string.IsNullOrEmpty(devId))
            {
                query = query.Where(x => x.Implementer == devId);
            }

            if (departmentId.HasValue)
            {
                query = from r in query
                        join u in db.Users on r.CreateBy equals u.Username
                        join p in db.Personals on u.CodeID equals p.ID
                        where p.GroupID == departmentId.Value
                        select r;
            }

            return query;
        }

        /// <summary>
        /// Lấy danh sách báo cáo yêu cầu phần mềm có phân trang, projection DTO và AsNoTracking
        /// </summary>
        public IPagedList<SoftwareRequestReportDto> GetReportPaged(int? status, int? month, int? year, long? departmentId, string devId, int pageIndex, int pageSize)
        {
            var query = ApplyReportFilters(status, month, year, departmentId, devId);

            var joinedQuery = from r in query
                              join u in db.Users on r.CreateBy equals u.Username into uJoin
                              from creatorUser in uJoin.DefaultIfEmpty()
                              
                              join p in db.Personals on creatorUser.CodeID equals p.ID into pJoin
                              from creatorPersonal in pJoin.DefaultIfEmpty()
                              
                              join g in db.PersonalGroups on creatorPersonal.GroupID equals g.ID into gJoin
                              from creatorGroup in gJoin.DefaultIfEmpty()
                              
                              join devUser in db.Users on r.Implementer equals devUser.Username into devUserJoin
                              from devU in devUserJoin.DefaultIfEmpty()
                              
                              join devPers in db.Personals on devU.CodeID equals devPers.ID into devPersJoin
                              from devP in devPersJoin.DefaultIfEmpty()

                              join reqPers in db.Personals on r.RequestedBy equals reqPers.ID into reqPersJoin
                              from reqPersonal in reqPersJoin.DefaultIfEmpty()
                              
                              select new SoftwareRequestReportDto
                              {
                                  ID = r.ID,
                                  Title = r.Title,
                                  Status = r.Status,
                                  CreateBy = r.CreateBy,
                                  RequestedBy = r.RequestedBy,
                                  RequesterFullName = reqPersonal != null ? reqPersonal.Name : "",
                                  CreateDate = r.CreateDate,
                                  DefineteDate = r.DefineteDate,
                                  CreatorFullName = creatorPersonal != null ? creatorPersonal.Name : "",
                                  DepartmentId = creatorPersonal != null ? (long?)creatorPersonal.GroupID : null,
                                  DepartmentName = creatorGroup != null ? creatorGroup.Name : "",
                                  Implementer = r.Implementer,
                                  DeveloperFullName = devP != null ? devP.Name : "",
                                  EstimateHour = r.EstimateHour,
                                  ActualTime = r.ActualTime,
                                  TotalMarti = r.TotalMarti,
                                  ActualMoney = r.ActualMoney,
                                  DatePublish = r.DatePublish
                              };

            return joinedQuery
                .OrderByDescending(x => x.ID)
                .ToPagedList(pageIndex, pageSize);
        }

        /// <summary>
        /// Lấy thống kê số lượng yêu cầu theo các trạng thái
        /// </summary>
        public SoftwareRequestReportStatsDto GetReportStatistics(int? status, int? month, int? year, long? departmentId, string devId)
        {
            var query = ApplyReportFilters(status, month, year, departmentId, devId);

            var statsList = query
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            var stats = new SoftwareRequestReportStatsDto();
            stats.TotalCount = statsList.Sum(x => x.Count);
            stats.ClosedCount = statsList.Where(x => x.Status == 6).Sum(x => x.Count);
            stats.ImplementingCount = statsList.Where(x => x.Status == 3 || x.Status == 4).Sum(x => x.Count);
            stats.EstimatingCount = statsList.Where(x => x.Status == 1 || x.Status == 2).Sum(x => x.Count);
            stats.DonePendingCloseCount = 0;
            stats.PendingApprovalCount = statsList.Where(x => x.Status == 0 || x.Status == 1 || x.Status == 2).Sum(x => x.Count);
            stats.RejectedCount = statsList.Where(x => x.Status == -1).Sum(x => x.Count);
            stats.CancelledCount = statsList.Where(x => x.Status == -2).Sum(x => x.Count);

            // Thống kê số lượng yêu cầu theo bộ phận (nhóm theo tên bộ phận)
            var deptStatsList = (from r in query
                                 join u in db.Users on r.CreateBy equals u.Username into uJoin
                                 from creatorUser in uJoin.DefaultIfEmpty()
                                 
                                 join p in db.Personals on creatorUser.CodeID equals p.ID into pJoin
                                 from creatorPersonal in pJoin.DefaultIfEmpty()
                                 
                                 join g in db.PersonalGroups on creatorPersonal.GroupID equals g.ID into gJoin
                                 from creatorGroup in gJoin.DefaultIfEmpty()
                                 
                                 select new { DeptName = creatorGroup != null ? creatorGroup.Name : "Chưa xác định" })
                                .GroupBy(x => x.DeptName)
                                .Select(g => new DepartmentStatsDto
                                {
                                    DepartmentName = g.Key ?? "Chưa xác định",
                                    Count = g.Count()
                                })
                                .OrderByDescending(x => x.Count)
                                .ToList();

            // Thống kê số lượng yêu cầu theo developer thực hiện
            var devStatsList = (from r in query
                                join devUser in db.Users on r.Implementer equals devUser.Username into devUserJoin
                                from devU in devUserJoin.DefaultIfEmpty()
                                
                                join devPers in db.Personals on devU.CodeID equals devPers.ID into devPersJoin
                                from devP in devPersJoin.DefaultIfEmpty()
                                
                                select new { DevName = devP != null ? devP.Name : "Chưa bàn giao" })
                               .GroupBy(x => x.DevName)
                               .Select(g => new DeveloperStatsDto
                               {
                                   DeveloperName = g.Key ?? "Chưa bàn giao",
                                   Count = g.Count()
                               })
                               .OrderByDescending(x => x.Count)
                               .ToList();

            stats.DepartmentStats = deptStatsList;
            stats.DeveloperStats = devStatsList;

            // Xác định năm thống kê của developer
            int targetYear = year ?? DateTime.Now.Year;
            stats.HighlightedDeveloperYear = targetYear;

            // Xác định developer nổi bật để hiển thị thông tin chi tiết và biểu đồ tháng
            string highlightedDevUsername = null;
            if (!string.IsNullOrEmpty(devId))
            {
                highlightedDevUsername = devId;
            }
            else
            {
                // Tìm developer có số lượng yêu cầu nhiều nhất từ kết quả đã lọc
                var topDev = query
                    .Where(x => !string.IsNullOrEmpty(x.Implementer))
                    .GroupBy(x => x.Implementer)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault();
                highlightedDevUsername = topDev;
            }

            // Lấy thông tin cá nhân của developer nổi bật
            if (!string.IsNullOrEmpty(highlightedDevUsername))
            {
                var devDetails = (from u in db.Users
                                  join p in db.Personals on u.CodeID equals p.ID into pJoin
                                  from p in pJoin.DefaultIfEmpty()
                                  where u.Username == highlightedDevUsername
                                  select new
                                  {
                                      u.Username,
                                      FullName = p != null ? p.Name : u.FullName,
                                      Image = p != null ? p.Image : null
                                  })
                                 .AsNoTracking()
                                 .FirstOrDefault();

                if (devDetails != null)
                {
                    stats.HighlightedDeveloperUsername = devDetails.Username;
                    stats.HighlightedDeveloperName = devDetails.FullName;
                    stats.HighlightedDeveloperImage = devDetails.Image;
                }
            }

            // Tính số lượng yêu cầu của developer nổi bật theo từng tháng trong targetYear
            var monthlyCounts = new List<int>(new int[12]);
            if (!string.IsNullOrEmpty(highlightedDevUsername))
            {
                var devMonthlyQuery = db.SoftwareRequests
                    .AsNoTracking()
                    .Where(x => x.Implementer == highlightedDevUsername && x.CreateDate.HasValue && x.CreateDate.Value.Year == targetYear);

                if (status.HasValue)
                {
                    devMonthlyQuery = devMonthlyQuery.Where(x => x.Status == status.Value);
                }

                if (departmentId.HasValue)
                {
                    devMonthlyQuery = from r in devMonthlyQuery
                                      join u in db.Users on r.CreateBy equals u.Username
                                      join p in db.Personals on u.CodeID equals p.ID
                                      where p.GroupID == departmentId.Value
                                      select r;
                }

                var monthlyData = devMonthlyQuery
                    .GroupBy(x => x.CreateDate.Value.Month)
                    .Select(g => new { Month = g.Key, Count = g.Count() })
                    .ToList();

                foreach (var item in monthlyData)
                {
                    if (item.Month >= 1 && item.Month <= 12)
                    {
                        monthlyCounts[item.Month - 1] = item.Count;
                    }
                }
            }
            stats.HighlightedDeveloperMonthlyCounts = monthlyCounts;

            return stats;
        }

        /// <summary>
        /// Lấy toàn bộ danh sách báo cáo yêu cầu phần mềm phục vụ xuất file Excel/CSV
        /// </summary>
        public List<SoftwareRequestReportDto> GetReportList(int? status, int? month, int? year, long? departmentId, string devId)
        {
            var query = ApplyReportFilters(status, month, year, departmentId, devId);

            var joinedQuery = from r in query
                              join u in db.Users on r.CreateBy equals u.Username into uJoin
                              from creatorUser in uJoin.DefaultIfEmpty()
                              
                              join p in db.Personals on creatorUser.CodeID equals p.ID into pJoin
                              from creatorPersonal in pJoin.DefaultIfEmpty()
                              
                              join g in db.PersonalGroups on creatorPersonal.GroupID equals g.ID into gJoin
                              from creatorGroup in gJoin.DefaultIfEmpty()
                              
                              join devUser in db.Users on r.Implementer equals devUser.Username into devUserJoin
                              from devU in devUserJoin.DefaultIfEmpty()
                              
                              join devPers in db.Personals on devU.CodeID equals devPers.ID into devPersJoin
                              from devP in devPersJoin.DefaultIfEmpty()

                              join reqPers in db.Personals on r.RequestedBy equals reqPers.ID into reqPersJoin
                              from reqPersonal in reqPersJoin.DefaultIfEmpty()
                              
                              select new SoftwareRequestReportDto
                              {
                                  ID = r.ID,
                                  Title = r.Title,
                                  Status = r.Status,
                                  CreateBy = r.CreateBy,
                                  RequestedBy = r.RequestedBy,
                                  RequesterFullName = reqPersonal != null ? reqPersonal.Name : "",
                                  CreateDate = r.CreateDate,
                                  DefineteDate = r.DefineteDate,
                                  CreatorFullName = creatorPersonal != null ? creatorPersonal.Name : "",
                                  DepartmentId = creatorPersonal != null ? (long?)creatorPersonal.GroupID : null,
                                  DepartmentName = creatorGroup != null ? creatorGroup.Name : "",
                                  Implementer = r.Implementer,
                                  DeveloperFullName = devP != null ? devP.Name : "",
                                  EstimateHour = r.EstimateHour,
                                  ActualTime = r.ActualTime,
                                  TotalMarti = r.TotalMarti,
                                  ActualMoney = r.ActualMoney,
                                  DatePublish = r.DatePublish
                              };

            return joinedQuery
                .OrderByDescending(x => x.ID)
                .Take(5000)
                .ToList();
        }

        /// <summary>
        /// Xuất dữ liệu báo cáo ra file CSV (sử dụng UTF-8 BOM để Excel hiển thị đúng tiếng Việt)
        /// </summary>
        public byte[] ExportReportToCsv(int? status, int? month, int? year, long? departmentId, string devId)
        {
            var data = GetReportList(status, month, year, departmentId, devId);
            
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Mã yêu cầu,Tiêu đề,Người tạo,Người yêu cầu,Bộ phận,Ngày tạo,Ngày dự kiến chốt,Người thực hiện,Trạng thái,Thời gian ước tính (giờ),Thời gian thực tế (giờ),Chi phí ước tính,Chi phí thực tế,Ngày hoàn thành");
            
            foreach (var item in data)
            {
                string statusText = GetStatusText(item.Status);
                
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\",\"{10}\",\"{11}\",\"{12}\",\"{13}\"",
                    item.ID,
                    item.Title?.Replace("\"", "\"\""),
                    (item.CreatorFullName + " (" + item.CreateBy + ")").Replace("\"", "\"\""),
                    !string.IsNullOrEmpty(item.RequesterFullName) ? (item.RequesterFullName + " (" + item.RequestedBy + ")").Replace("\"", "\"\"") : item.RequestedBy?.Replace("\"", "\"\""),
                    item.DepartmentName?.Replace("\"", "\"\""),
                    item.CreateDate.HasValue ? item.CreateDate.Value.ToString("dd/MM/yyyy HH:mm") : "",
                    item.DefineteDate.HasValue ? item.DefineteDate.Value.ToString("dd/MM/yyyy") : "",
                    !string.IsNullOrEmpty(item.Implementer) ? (item.DeveloperFullName + " (" + item.Implementer + ")").Replace("\"", "\"\"") : "",
                    statusText,
                    item.EstimateHour,
                    item.ActualTime,
                    item.TotalMarti,
                    item.ActualMoney,
                    item.DatePublish.HasValue ? item.DatePublish.Value.ToString("dd/MM/yyyy") : ""
                ));
            }
            
            var encoding = new System.Text.UTF8Encoding(true);
            return encoding.GetPreamble().Concat(encoding.GetBytes(sb.ToString())).ToArray();
        }

        /// <summary>
        /// Chuyển đổi mã trạng thái sang chuỗi hiển thị tiếng Việt
        /// </summary>
        private string GetStatusText(int status)
        {
            switch (status)
            {
                case -2: return "Không khả thi (Hủy)";
                case -1: return "Từ chối (Hủy/Sửa)";
                case 0: return "Chờ TBP duyệt";
                case 1: return "Xem xét và đánh giá";
                case 2: return "Thống nhất yêu cầu";
                case 3: return "Đang thực hiện";
                case 4: return "Đang thực hiện (Chờ đóng)";
                case 6: return "Đã hoàn thành";
                default: return "Không xác định";
            }
        }

        /// <summary>
        /// Cập nhật người yêu cầu (chỉ cho phép người tạo thực hiện)
        /// </summary>
        public bool UpdateRequestedBy(long id, string requestedBy, string username)
        {
            var request = db.SoftwareRequests.Find(id);
            if (request == null) return false;

            // Chỉ người tạo mới được chỉnh sửa
            if (!request.CreateBy.Equals(username, StringComparison.OrdinalIgnoreCase)) return false;

            request.RequestedBy = requestedBy;
            db.SaveChanges();
            return true;
        }
    }
}
