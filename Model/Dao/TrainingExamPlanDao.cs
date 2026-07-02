using Model.EF;
using Model.View;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.Dao
{
    public class TrainingExamPlanDao
    {
        private DataAccess db = null;

        public TrainingExamPlanDao()
        {
            db = new DataAccess();
        }

        /// <summary>
        /// Lưu danh sách các kế hoạch đào tạo (phân bổ bài thi cho nhân viên)
        /// </summary>
        public bool InsertRange(List<TrainingExamPlan> items)
        {
            try
            {
                if (items != null && items.Count > 0)
                {
                    db.TrainingExamPlans.AddRange(items);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Xóa một bản ghi kế hoạch đào tạo theo ID
        /// </summary>
        public bool Delete(long id)
        {
            try
            {
                var item = db.TrainingExamPlans.Find(id);
                if (item != null)
                {
                    db.TrainingExamPlans.Remove(item);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Đánh dấu trạng thái đã hoàn thành (Status = true) khi nhân viên làm bài thi và đạt/hoàn thành
        /// </summary>
        public void MarkCompleted(string username, long examId)
        {
            try
            {
                // Lấy thông tin User để tìm CodeID (Mã nhân viên)
                var user = db.Users.AsNoTracking().FirstOrDefault(x => x.Username == username);
                if (user != null)
                {
                    string empCode = user.CodeID;
                    // Lọc các kế hoạch chưa hoàn thành của nhân viên với bài thi tương ứng
                    var plans = db.TrainingExamPlans.Where(x => x.MaNV == empCode && x.IDExam == examId && x.Status == false).ToList();
                    foreach (var plan in plans)
                    {
                        plan.Status = true;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception)
            {
                // Bỏ qua lỗi để không làm gián đoạn luồng nộp bài thi chính
            }
        }

        /// <summary>
        /// Lấy danh sách mã nhân viên đang hoạt động thuộc các bộ phận được chọn
        /// </summary>
        public List<string> GetActiveEmployeesInDepartments(List<long> deptIds)
        {
            try
            {
                return db.Personals.AsNoTracking()
                    .Where(x => deptIds.Contains(x.GroupID) && x.Status == true)
                    .Select(x => x.ID)
                    .ToList();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        /// <summary>
        /// Lấy danh sách mã nhân viên đang hoạt động giữ các vị trí chức vụ được chọn
        /// </summary>
        public List<string> GetActiveEmployeesInPositions(List<long> positionIds)
        {
            try
            {
                return db.Personals.AsNoTracking()
                    .Where(x => positionIds.Contains(x.IDPosition) && x.Status == true)
                    .Select(x => x.ID)
                    .ToList();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

        /// <summary>
        /// Lấy danh sách phân trang kế hoạch đào tạo sử dụng tối ưu hóa (No-Tracking, Server Filtering, Projection DTO)
        /// </summary>
        public IEnumerable<TrainingExamPlanView> ListAllPaging(string searchString, string status, int page, int pageSize)
        {
            var query = from a in db.TrainingExamPlans.AsNoTracking()
                        join p in db.Personals.AsNoTracking() on a.MaNV equals p.ID
                        join e in db.Exams.AsNoTracking() on a.IDExam equals e.ID
                        join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID into pgGroup
                        from pg in pgGroup.DefaultIfEmpty()
                        join pos in db.Positions.AsNoTracking() on p.IDPosition equals pos.ID into posGroup
                        from pos in posGroup.DefaultIfEmpty()
                        select new TrainingExamPlanView
                        {
                            ID = a.ID,
                            MaNV = a.MaNV,
                            EmployeeName = p.Name,
                            DepartmentName = pg != null ? pg.Name : "",
                            PositionName = pos != null ? pos.Name : "",
                            IDExam = a.IDExam,
                            ExamName = e.Name,
                            Deadline = a.Deadline,
                            Status = a.Status,
                            CreateBy = a.CreateBy,
                            CreateDate = a.CreateDate
                        };

            // Lọc phía Server
            if (!string.IsNullOrEmpty(status))
            {
                if (status == "true")
                {
                    query = query.Where(x => x.Status == true);
                }
                else if (status == "false")
                {
                    query = query.Where(x => x.Status == false);
                }
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.EmployeeName.Contains(searchString) ||
                                         x.MaNV.Contains(searchString) ||
                                         x.ExamName.Contains(searchString) ||
                                         x.DepartmentName.Contains(searchString));
            }

            return query.OrderByDescending(x => x.CreateDate).ToPagedList(page, pageSize);
        }

        /// <summary>
        /// Lấy thống kê đào tạo cá nhân cho nhân viên đang đăng nhập (Tối ưu hóa: No-Tracking, Projection)
        /// </summary>
        public UserTrainingDashboardView GetUserDashboardStats(string username, string searchString = null)
        {
            // Lấy thông tin tài khoản người dùng
            var user = db.Users.AsNoTracking().FirstOrDefault(x => x.Username == username);
            if (user == null) return null;

            string empCode = user.CodeID;

            // Lấy thông tin chi tiết nhân viên
            var personal = db.Personals.AsNoTracking().FirstOrDefault(x => x.ID == empCode && x.Status == true);
            string deptName = "";
            string posName = "";
            long positionId = 0;

            if (personal != null)
            {
                positionId = personal.IDPosition;
                var dept = db.PersonalGroups.AsNoTracking().FirstOrDefault(x => x.ID == personal.GroupID);
                if (dept != null) deptName = dept.Name;

                var pos = db.Positions.AsNoTracking().FirstOrDefault(x => x.ID == personal.IDPosition);
                if (pos != null) posName = pos.Name;
            }

            // --- THỐNG KÊ BÀI THI ---
            // Lấy các kế hoạch được giao cho người dùng này
            var examPlans = (from a in db.TrainingExamPlans.AsNoTracking()
                             join e in db.Exams.AsNoTracking() on a.IDExam equals e.ID
                             where a.MaNV == empCode
                             select new
                             {
                                 a.ID,
                                 a.IDExam,
                                 ExamName = e.Name,
                                 a.Deadline,
                                 a.Status
                             }).ToList();

            var today = DateTime.Today;

            // Danh sách bài thi đã hoàn thành theo kế hoạch giao
            var completedFromPlans = examPlans
                .Where(x => x.Status == true)
                .Select(x => new UserExamDetail
                {
                    ID = x.ID,
                    ExamID = x.IDExam,
                    ExamName = x.ExamName,
                    Deadline = x.Deadline
                }).ToList();

            // Lấy thêm các bài thi đã làm và đạt ngoài kế hoạch giao từ bảng ExamAchievement
            var completedFromAchievements = (from a in db.ExamAchievements.AsNoTracking()
                                             join e in db.Exams.AsNoTracking() on a.IDExam equals e.ID
                                             where a.CreateBy == username && a.isPass == true
                                             select new UserExamDetail
                                             {
                                                 ID = 0, // Không có ID kế hoạch
                                                 ExamID = a.IDExam,
                                                 ExamName = e.Name,
                                                 Deadline = e.EndDate // Dùng hạn chót của bài thi làm mặc định
                                             }).ToList();

            // Ghép hai danh sách và loại bỏ trùng lặp theo ExamID
            var allCompletedExams = completedFromPlans
                .Concat(completedFromAchievements)
                .GroupBy(x => x.ExamID)
                .Select(g => g.First())
                .ToList();

            // Bài thi chờ làm (Chưa hoàn thành và còn hạn) - Cho phép đếm cả bài cần làm lại (kế hoạch có Status = false)
            var pendingExams = examPlans
                .Where(x => x.Status == false && x.Deadline >= today)
                .Select(x => new UserExamDetail
                {
                    ID = x.ID,
                    ExamID = x.IDExam,
                    ExamName = x.ExamName,
                    Deadline = x.Deadline
                }).ToList();

            // Bài thi quá hạn (Chưa hoàn thành và quá hạn) - Cho phép đếm cả bài cần làm lại (kế hoạch có Status = false)
            var overdueExams = examPlans
                .Where(x => x.Status == false && x.Deadline < today)
                .Select(x => new UserExamDetail
                {
                    ID = x.ID,
                    ExamID = x.IDExam,
                    ExamName = x.ExamName,
                    Deadline = x.Deadline
                }).ToList();

            // --- THỐNG KÊ TÀI LIỆU ---
            var assignedDocs = new List<UserDocDetail>();
            
            // Lấy ID của các bài thi đã được phân bổ cho nhân viên này
            var assignedExamIds = examPlans.Select(x => x.IDExam).Distinct().ToList();
            if (assignedExamIds.Count > 0)
            {
                // Lấy chuỗi danh sách tài liệu đính kèm của các bài thi này
                var listDocsStrings = db.Exams.AsNoTracking()
                    .Where(e => assignedExamIds.Contains(e.ID) && !string.IsNullOrEmpty(e.ListDocument))
                    .Select(e => e.ListDocument)
                    .ToList();

                var docIds = new List<long>();
                foreach (var docStr in listDocsStrings)
                {
                    var parts = docStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var part in parts)
                    {
                        if (long.TryParse(part.Trim(), out long docId) && docId > 0)
                        {
                            docIds.Add(docId);
                        }
                    }
                }
                docIds = docIds.Distinct().ToList();

                if (docIds.Count > 0)
                {
                    assignedDocs = db.Documents.AsNoTracking()
                        .Where(d => docIds.Contains(d.ID) && d.Disable == false)
                        .Select(d => new UserDocDetail
                        {
                            DocID = d.ID,
                            DocName = d.Name,
                            Link = d.Link,
                            Link2 = d.Link2
                        }).ToList();
                }
            }

            // Lấy toàn bộ tài liệu đã đọc của người dùng trong hệ thống (kể cả ngoài kế hoạch phân bổ)
            var allReadDocs = new List<UserDocDetail>();
            var readDocIds = new HashSet<long>();
            if (!string.IsNullOrEmpty(empCode))
            {
                // Lấy danh sách ID tài liệu đã đọc
                var readIds = db.DocumentPersonals.AsNoTracking()
                    .Where(dp => dp.PerID == empCode && dp.Readed == true)
                    .Select(dp => dp.DocID)
                    .ToList();
                readDocIds = new HashSet<long>(readIds);

                if (readDocIds.Count > 0)
                {
                    allReadDocs = db.Documents.AsNoTracking()
                        .Where(d => readDocIds.Contains(d.ID) && d.Disable == false)
                        .Select(d => new UserDocDetail
                        {
                            DocID = d.ID,
                            DocName = d.Name,
                            Link = d.Link,
                            Link2 = d.Link2
                        }).ToList();
                }
            }

            // Tài liệu chưa đọc là tài liệu được giao nhưng ID chưa nằm trong danh sách đã đọc
            var unreadDocs = assignedDocs.Where(d => !readDocIds.Contains(d.DocID)).ToList();

            // --- TÌM KIẾM BÀI THI ---
            var searchResults = new List<UserExamDetail>();
            if (!string.IsNullOrEmpty(searchString))
            {
                searchResults = db.Exams.AsNoTracking()
                    .Where(e => e.Name.Contains(searchString) && e.Status == 1)
                    .Select(e => new UserExamDetail
                    {
                        ID = 0,
                        ExamID = e.ID,
                        ExamName = e.Name,
                        Deadline = e.EndDate
                    })
                    .ToList();
            }

            // Gán danh sách tài liệu tương ứng cho từng bài thi
            var allExamIds = allCompletedExams.Select(x => x.ExamID)
                .Concat(pendingExams.Select(x => x.ExamID))
                .Concat(overdueExams.Select(x => x.ExamID))
                .Concat(searchResults.Select(x => x.ExamID))
                .Distinct()
                .ToList();

            if (allExamIds.Count > 0)
            {
                var examDocsDict = db.Exams.AsNoTracking()
                    .Where(e => allExamIds.Contains(e.ID))
                    .Select(e => new { e.ID, e.ListDocument })
                    .ToDictionary(e => e.ID, e => e.ListDocument);

                var docIds = new HashSet<long>();
                foreach (var listDocStr in examDocsDict.Values)
                {
                    if (!string.IsNullOrEmpty(listDocStr))
                    {
                        var parts = listDocStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (long.TryParse(part.Trim(), out long docId) && docId > 0)
                            {
                                docIds.Add(docId);
                            }
                        }
                    }
                }

                var docDict = new Dictionary<long, DocumentView2>();
                if (docIds.Count > 0)
                {
                    docDict = db.Documents.AsNoTracking()
                        .Where(d => docIds.Contains(d.ID) && d.Disable == false)
                        .Select(d => new DocumentView2
                        {
                            ID = d.ID,
                            Name = d.Name,
                            Link = d.Link,
                            Link2 = d.Link2
                        })
                        .ToDictionary(d => d.ID);
                }

                foreach (var item in allCompletedExams)
                {
                    item.ListDoc = new List<DocumentView2>();
                    if (examDocsDict.TryGetValue(item.ExamID, out string docListStr) && !string.IsNullOrEmpty(docListStr))
                    {
                        var parts = docListStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (long.TryParse(part.Trim(), out long docId) && docDict.TryGetValue(docId, out var docView))
                            {
                                item.ListDoc.Add(new DocumentView2
                                {
                                    ID = docView.ID,
                                    Name = docView.Name,
                                    Link = docView.Link,
                                    Link2 = docView.Link2,
                                    Readed = readDocIds.Contains(docView.ID)
                                });
                            }
                        }
                    }
                }

                foreach (var item in pendingExams)
                {
                    item.ListDoc = new List<DocumentView2>();
                    if (examDocsDict.TryGetValue(item.ExamID, out string docListStr) && !string.IsNullOrEmpty(docListStr))
                    {
                        var parts = docListStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (long.TryParse(part.Trim(), out long docId) && docDict.TryGetValue(docId, out var docView))
                            {
                                item.ListDoc.Add(new DocumentView2
                                {
                                    ID = docView.ID,
                                    Name = docView.Name,
                                    Link = docView.Link,
                                    Link2 = docView.Link2,
                                    Readed = readDocIds.Contains(docView.ID)
                                });
                            }
                        }
                    }
                }

                foreach (var item in overdueExams)
                {
                    item.ListDoc = new List<DocumentView2>();
                    if (examDocsDict.TryGetValue(item.ExamID, out string docListStr) && !string.IsNullOrEmpty(docListStr))
                    {
                        var parts = docListStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (long.TryParse(part.Trim(), out long docId) && docDict.TryGetValue(docId, out var docView))
                            {
                                item.ListDoc.Add(new DocumentView2
                                {
                                    ID = docView.ID,
                                    Name = docView.Name,
                                    Link = docView.Link,
                                    Link2 = docView.Link2,
                                    Readed = readDocIds.Contains(docView.ID)
                                });
                            }
                        }
                    }
                }

                foreach (var item in searchResults)
                {
                    item.ListDoc = new List<DocumentView2>();
                    if (examDocsDict.TryGetValue(item.ExamID, out string docListStr) && !string.IsNullOrEmpty(docListStr))
                    {
                        var parts = docListStr.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (long.TryParse(part.Trim(), out long docId) && docDict.TryGetValue(docId, out var docView))
                            {
                                item.ListDoc.Add(new DocumentView2
                                {
                                    ID = docView.ID,
                                    Name = docView.Name,
                                    Link = docView.Link,
                                    Link2 = docView.Link2,
                                    Readed = readDocIds.Contains(docView.ID)
                                });
                            }
                        }
                    }
                }
            }

            // Khởi tạo DTO chứa dữ liệu Dashboard
            return new UserTrainingDashboardView
            {
                EmployeeId = empCode,
                EmployeeName = personal != null ? personal.Name : user.FullName,
                DepartmentName = deptName,
                PositionName = posName,
                CompletedExamsCount = allCompletedExams.Count,
                PendingExamsCount = pendingExams.Count,
                OverdueExamsCount = overdueExams.Count,
                ReadDocsCount = allReadDocs.Count,
                UnreadDocsCount = unreadDocs.Count,
                CompletedExams = allCompletedExams,
                PendingExams = pendingExams,
                OverdueExams = overdueExams,
                ReadDocs = allReadDocs,
                UnreadDocs = unreadDocs,
                SearchResults = searchResults
            };
        }

        /// <summary>
        /// Lấy thống kê đào tạo dành cho người quản lý/người đào tạo trong một năm (Tối ưu hóa: No-Tracking, Projection)
        /// </summary>
        public TrainerTrainingDashboardView GetTrainerDashboardStats(int year)
        {
            var today = DateTime.Today;

            // 1. Lấy toàn bộ kế hoạch thi trong năm chỉ định (No-Tracking, Projection DTO)
            var allPlans = (from a in db.TrainingExamPlans.AsNoTracking()
                            join p in db.Personals.AsNoTracking() on a.MaNV equals p.ID
                            join e in db.Exams.AsNoTracking() on a.IDExam equals e.ID
                            join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID into pgGroup
                            from pg in pgGroup.DefaultIfEmpty()
                            where a.CreateDate.Year == year
                            select new
                            {
                                a.ID,
                                a.MaNV,
                                EmployeeName = p.Name,
                                DepartmentId = p.GroupID,
                                DepartmentName = pg != null ? pg.Name : "Không rõ",
                                a.IDExam,
                                ExamName = e.Name,
                                a.Deadline,
                                a.Status,
                                a.CreateDate
                            }).ToList();

            // Lấy danh sách toàn bộ bộ phận từ database (AsNoTracking) để xây dựng cây phân cấp cha-con
            var personalGroups = db.PersonalGroups.AsNoTracking().ToList();
            var personalGroupsDict = personalGroups.ToDictionary(x => x.ID, x => x);

            // Hàm đệ quy/vòng lặp để tìm bộ phận cha cao nhất (root parent group) của một bộ phận con
            Func<long, PersonalGroup> findRootGroup = null;
            findRootGroup = (groupId) =>
            {
                if (!personalGroupsDict.TryGetValue(groupId, out var currentGroup))
                {
                    return null;
                }
                var visited = new HashSet<long>();
                while (currentGroup.ParentID.HasValue && 
                       currentGroup.ParentID.Value != 9999 && 
                       currentGroup.ParentID.Value != currentGroup.ID && 
                       !visited.Contains(currentGroup.ParentID.Value))
                {
                    visited.Add(currentGroup.ID);
                    if (personalGroupsDict.TryGetValue(currentGroup.ParentID.Value, out var parentGroup))
                    {
                        currentGroup = parentGroup;
                    }
                    else
                    {
                        break;
                    }
                }
                return currentGroup;
            };

            // Quy đổi toàn bộ kế hoạch về thông tin bộ phận cha cao nhất
            var plansWithParentGroup = allPlans.Select(x =>
            {
                long parentDeptId = x.DepartmentId;
                string parentDeptName = x.DepartmentName;

                var rootGroup = findRootGroup(x.DepartmentId);
                if (rootGroup != null)
                {
                    parentDeptId = rootGroup.ID;
                    parentDeptName = rootGroup.Name;
                }

                return new
                {
                    x.ID,
                    x.MaNV,
                    x.EmployeeName,
                    x.IDExam,
                    x.ExamName,
                    x.Deadline,
                    x.Status,
                    x.CreateDate,
                    DepartmentId = parentDeptId,
                    DepartmentName = parentDeptName
                };
            }).ToList();

            // 2. Tính toán các chỉ số tổng quan
            int totalAssigned = allPlans.Count;
            int totalCompleted = allPlans.Count(x => x.Status == true);
            int totalOverdue = allPlans.Count(x => x.Status == false && x.Deadline < today);
            double overallRate = totalAssigned > 0 ? Math.Round((double)totalCompleted * 100 / totalAssigned, 1) : 0;

            // 3. Danh sách người trễ hạn
            var lateEmployees = plansWithParentGroup
                .Where(x => x.Status == false && x.Deadline < today)
                .Select(x => new LateEmployeeDetail
                {
                    EmployeeId = x.MaNV,
                    EmployeeName = x.EmployeeName,
                    DepartmentName = x.DepartmentName,
                    ExamName = x.ExamName,
                    Deadline = x.Deadline
                })
                .OrderBy(x => x.Deadline)
                .ToList();

            // 4. Thống kê theo bộ phận (Gộp toàn bộ số liệu của bộ phận con vào bộ phận cha)
            var departmentStats = plansWithParentGroup
                .GroupBy(x => new { x.DepartmentId, x.DepartmentName })
                .Select(g => new DepartmentStatDetail
                {
                    DepartmentId = g.Key.DepartmentId,
                    DepartmentName = g.Key.DepartmentName,
                    AssignedCount = g.Count(),
                    CompletedCount = g.Count(x => x.Status == true),
                    OverdueCount = g.Count(x => x.Status == false && x.Deadline < today),
                    CompletionRate = g.Count() > 0 ? Math.Round((double)g.Count(x => x.Status == true) * 100 / g.Count(), 1) : 0
                })
                .OrderByDescending(x => x.AssignedCount)
                .ToList();

            // 5. Danh sách bài thi tổ chức trong năm
            var assignedExamIdsInYear = allPlans.Select(x => x.IDExam).Distinct().ToList();
            var examsInYear = db.Exams.AsNoTracking()
                .Where(e => e.CreateDate.Year == year || assignedExamIdsInYear.Contains(e.ID))
                .Select(e => new
                {
                    e.ID,
                    e.Name,
                    e.CreateBy,
                    e.CreateDate,
                    e.CountTime,
                    e.Benchmark
                })
                .ToList()
                .Select(e => new ExamStatDetail
                {
                    ExamId = e.ID,
                    ExamName = e.Name,
                    CreateBy = e.CreateBy,
                    CreateDate = e.CreateDate,
                    CountTime = e.CountTime,
                    Benchmark = e.Benchmark,
                    AssignedEmployeesCount = allPlans.Count(x => x.IDExam == e.ID)
                })
                .OrderByDescending(x => x.CreateDate)
                .ToList();

            return new TrainerTrainingDashboardView
            {
                CurrentYear = year,
                TotalAssignedExams = totalAssigned,
                TotalCompletedExams = totalCompleted,
                TotalOverdueExams = totalOverdue,
                OverallCompletionRate = overallRate,
                LateEmployees = lateEmployees,
                DepartmentStats = departmentStats,
                ExamsInYear = examsInYear
            };
        }

        /// <summary>
        /// Lấy danh sách chi tiết tiến độ đào tạo của từng nhân viên được giao theo một bài đào tạo cụ thể
        /// </summary>
        public List<TrainingExamPlanEmployeeDetailView> GetEmployeeDetailsByExam(long examId)
        {
            var today = DateTime.Today;

            // 1. Truy vấn các kế hoạch được giao cho bài đào tạo này (Tối ưu hóa: No-Tracking, Projection)
            var query = from a in db.TrainingExamPlans.AsNoTracking()
                        join p in db.Personals.AsNoTracking() on a.MaNV equals p.ID
                        join pg in db.PersonalGroups.AsNoTracking() on p.GroupID equals pg.ID into pgGroup
                        from pg in pgGroup.DefaultIfEmpty()
                        join u in db.Users.AsNoTracking() on a.MaNV equals u.CodeID into uGroup
                        from u in uGroup.DefaultIfEmpty()
                        where a.IDExam == examId
                        select new
                        {
                            a.ID,
                            a.MaNV,
                            EmployeeName = p.Name,
                            DepartmentName = pg != null ? pg.Name : "Không rõ",
                            a.Deadline,
                            a.Status,
                            Username = u != null ? u.Username : null
                        };

            var list = query.ToList();
            if (list.Count == 0)
            {
                return new List<TrainingExamPlanEmployeeDetailView>();
            }

            // 2. Lấy danh sách username để truy vấn điểm/kết quả từ bảng thành tích
            var usernames = list.Where(x => !string.IsNullOrEmpty(x.Username)).Select(x => x.Username).Distinct().ToList();

            // 3. Lấy kết quả làm bài thi cao nhất/mới nhất cho từng username
            var achievements = db.ExamAchievements.AsNoTracking()
                .Where(x => x.IDExam == examId && usernames.Contains(x.CreateBy))
                .ToList() // Đọc vào memory để group client-side tránh lỗi LINQ to Entities với GroupBy phức tạp
                .GroupBy(x => x.CreateBy)
                .Select(g => g.OrderByDescending(x => x.Score).FirstOrDefault())
                .ToDictionary(x => x.CreateBy, x => x);

            // 4. Ánh xạ sang DTO View Model
            var result = new List<TrainingExamPlanEmployeeDetailView>();
            foreach (var item in list)
            {
                int? score = null;
                DateTime? completedDate = null;

                if (!string.IsNullOrEmpty(item.Username) && achievements.TryGetValue(item.Username, out var ach))
                {
                    score = ach.Score;
                    completedDate = ach.CreateDate;
                }

                bool isOverdue = !item.Status && item.Deadline < today;

                result.Add(new TrainingExamPlanEmployeeDetailView
                {
                    PlanID = item.ID,
                    EmployeeId = item.MaNV,
                    EmployeeName = item.EmployeeName,
                    DepartmentName = item.DepartmentName,
                    Deadline = item.Deadline,
                    Status = item.Status,
                    IsOverdue = isOverdue,
                    Score = score,
                    CompletedDate = completedDate
                });
            }

            return result;
        }
    }
}

