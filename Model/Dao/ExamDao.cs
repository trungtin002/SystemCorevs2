using Model.EF;
using Model.View;
using PagedList;
using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.Dao
{
    public class ExamDao
    {
        DataAccess db = null;
        public ExamDao()
        {
            db = new DataAccess();
        }
        public bool CheckTimeToTake(long IDExam, string user)
        {
            var Exam = db.Exams.Find(IDExam);
            if (Exam.Status == 1) //Mở
            {
                return true;
            }
            if (Exam.Status == 0) // Đóng
            {
                return false;
            }
            if (Exam.Status == 2) //1 lần
            {
                if (new ExamAchievementDao().LastTimeAction(IDExam, user) > 0)
                {
                    return false;
                }
                return true;
            }
            if (Exam.Status == 3) // Hằng ngày
            {
                var Now = DateTime.Now.Date;
                var Start = Now.Add(Exam.StartTime);
                var End = Now.Add(Exam.EndTime);
                if (DateTime.Now >= Start && DateTime.Now <= End)
                {
                    return true;
                }
                else { return false; }
            }
            if (Exam.Status == 4) // Khoảng thời gian
            {
                var Start = Exam.EndDate.Date.Add(Exam.StartTime);
                var End = Exam.EndDate.Date.Add(Exam.EndTime);
                if (DateTime.Now >= Start && DateTime.Now <= End)
                {
                    return true;
                }
                else { return false; }
            }
            return true;
        }

        // Kiểm tra xem người dùng đã đọc toàn bộ tài liệu đính kèm của bài thi chưa
        public bool CheckAllDocumentsRead(long examId, string username)
        {
            var exam = db.Exams.Find(examId);
            if (exam == null || string.IsNullOrEmpty(exam.ListDocument))
            {
                return true;
            }

            var maNV = db.Users.AsNoTracking().FirstOrDefault(x => x.Username == username)?.CodeID;
            if (string.IsNullOrEmpty(maNV))
            {
                return false;
            }

            var docIds = exam.ListDocument.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                          .Select(str => {
                                              long.TryParse(str.Trim(), out long docId);
                                              return docId;
                                          })
                                          .Where(id => id > 0)
                                          .ToList();

            if (docIds.Count == 0)
            {
                return true;
            }

            // Đếm số lượng tài liệu đã đọc trong danh sách yêu cầu
            var readCount = db.DocumentPersonals.AsNoTracking()
                              .Count(dp => dp.PerID == maNV && dp.Readed && docIds.Contains(dp.DocID));

            return readCount == docIds.Count;
        }

        public IEnumerable<ExamIndex> ListAllPaging(string searchString, int page, int pageSize,string user)
        {
            // Lấy mã nhân viên (maNV/PerID) của người dùng hiện tại
            var maNV = db.Users.AsNoTracking().FirstOrDefault(x => x.Username == user)?.CodeID;

            var model = (from a in db.Exams.AsNoTracking()
                         where (a.CreateBy == user) || (a.IsPublic == true) || (!string.IsNullOrEmpty(maNV) && db.TrainingExamPlans.Any(plan => plan.IDExam == a.ID && plan.MaNV == maNV))
                         orderby a.CreateDate descending
                         select new ExamIndex
                         {
                             ID = a.ID,
                             Name = a.Name,
                             Benchmark = a.Benchmark,
                             CreateBy = a.CreateBy,
                             Desciption = a.Desciption,
                             ListDocument=a.ListDocument,
                             Status = a.Status,
                             Check = false,
                             CountDoc = 0,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.CreateBy.Contains(searchString) || x.Desciption.Contains(searchString));
            }

            var pagedList = model.ToPagedList(page, pageSize);

            // Thu thập các ID tài liệu cần hiển thị trên trang hiện tại để tối ưu truy vấn (1 query duy nhất, dùng AsNoTracking và Projection)
            var docIds = new HashSet<long>();
            foreach (var item in pagedList)
            {
                if (!string.IsNullOrEmpty(item.ListDocument))
                {
                    var strArray = item.ListDocument.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var str in strArray)
                    {
                        if (long.TryParse(str.Trim(), out long docId))
                        {
                            docIds.Add(docId);
                        }
                    }
                }
            }

            var readDocIds = new HashSet<long>();
            if (!string.IsNullOrEmpty(maNV))
            {
                readDocIds = new HashSet<long>(
                    db.DocumentPersonals.AsNoTracking()
                        .Where(dp => dp.PerID == maNV && dp.Readed)
                        .Select(dp => dp.DocID)
                );
            }

            var docDict = new Dictionary<long, DocumentView2>();
            if (docIds.Count > 0)
            {
                docDict = db.Documents.AsNoTracking()
                    .Where(d => docIds.Contains(d.ID))
                    .Select(d => new DocumentView2
                    {
                        ID = d.ID,
                        Name = d.Name,
                        Link = d.Link,
                        Link2 = d.Link2
                    })
                    .ToDictionary(d => d.ID);
            }

            foreach (var item in pagedList)
            {
                var lDoc = new List<DocumentView2>();
                if (!string.IsNullOrEmpty(item.ListDocument))
                {
                    var strArray = item.ListDocument.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (var str in strArray)
                    {
                        if (long.TryParse(str.Trim(), out long docId))
                        {
                            if (docDict.TryGetValue(docId, out var docView))
                            {
                                // Tạo bản sao DocumentView2 kèm trạng thái đã xem (Readed)
                                lDoc.Add(new DocumentView2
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
                item.ListDoc = lDoc;
            }

            return pagedList;
        }
        public IEnumerable<Exam> ListAll1(string user, string searchString, int page, int pageSize)
        {
            var model = db.Exams.Where(x => x.CreateBy == user);
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.Desciption.Contains(searchString));
            }
            foreach (var item in model)
            {

            }
            return model.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public IEnumerable<Exam1> ListAll(string user, string searchString, int page, int pageSize)
        {
            var model = db.Exams.Where(x => x.CreateBy == user);
            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.Desciption.Contains(searchString));
            }
            var model1 = new List<Exam1> { };
            foreach (var item in model)
            {
                var temp = new ExamAchievementDao().GetRecordList(item.ID);
                var newItem = new Exam1
                {
                    Benchmark = item.Benchmark,
                    Desciption = item.Desciption,
                    Name = item.Name,
                    ID = item.ID,
                    CountAll = temp[0],
                    CountPass = temp[1],
                    CountTime = item.CountTime,
                    IDExamSet = item.IDExamSet,
                    StartDate = item.StartDate,
                    Type = item.Type,
                    StartTime = item.StartTime,
                    EndDate = item.EndDate,
                    Status = item.Status,
                    EndTime = item.EndTime,
                };
                model1.Add(newItem);
            }
            return model1.OrderByDescending(x => x.ID).ToPagedList(page, pageSize);
        }
        public Exam ViewDetail(long id)
        {
            return db.Exams.Find(id);
        }
        public bool CheckPass(long id, int score)
        {
            return db.Exams.Find(id).Benchmark <= score;
        }
        public bool Update(Exam item)
        {
            try
            {
                var cate = ViewDetail(item.ID);
                cate.EditBy = item.EditBy;
                cate.EditDate = item.EditDate;
                cate.Name = item.Name;
                cate.Desciption = item.Desciption;
                cate.CountTime = item.CountTime;
                cate.StartTime = item.StartTime;
                cate.EndTime = item.EndTime;
                cate.StartDate = item.StartDate;
                cate.EndDate = item.EndDate;
                cate.Status = item.Status;
                cate.Type = item.Type;
                cate.IDExamSet = item.IDExamSet;
                cate.Benchmark = item.Benchmark;
                cate.IsPublic=item.IsPublic;
                cate.ListDocument = item.ListDocument;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public long Insert(Exam item)
        {
            db.Exams.Add(item);
            db.SaveChanges();
            return item.ID;
        }

        // Lấy danh sách toàn bộ bài thi dưới dạng ID và Name để hiển thị lên DropdownList (Tối ưu AsNoTracking và Projection)
        public IEnumerable<Dropdownlist5> ListNameAll()
        {
            var model = (from a in db.Exams.AsNoTracking()
                         orderby a.ID
                         select new Dropdownlist5
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
    }
}
