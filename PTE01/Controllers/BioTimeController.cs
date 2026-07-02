using ChamCong.Services;
using Model.EFBioTime;
using Model.GetDataBioTime;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Excel = Microsoft.Office.Interop.Excel;

namespace PTE01.Controllers
{
    public class BioTimeController : Controller
    {
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> ProgressDict = 
            new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> FileDict = 
            new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> ErrorDict = 
            new System.Collections.Concurrent.ConcurrentDictionary<string, string>();

        // GET: /BioTime/
        public ActionResult Index()
        {
            ViewBag.CurrentYear = DateTime.Now.Year.ToString();
            ViewBag.CurrentMonth = DateTime.Now.Month.ToString();
            return View();
        }

        // POST: /BioTime/StartExport
        [HttpPost]
        public ActionResult StartExport(HttpPostedFileBase attendanceFile, HttpPostedFileBase overtimeFile, HttpPostedFileBase employeeFile, string year, string month, string holidays)
        {
            if (attendanceFile == null || attendanceFile.ContentLength == 0)
            {
                return Json(new { success = false, message = "Vui lòng tải lên tệp tin chấm công Excel!" });
            }

            try
            {
                var fileService = new FileService();

                // Parse danh sách TimeKeeping từ Excel tải lên
                var timeKeepings = fileService.GetTimeKeepings(attendanceFile.InputStream);
                if (timeKeepings.Count == 0)
                {
                    return Json(new { success = false, message = "Không đọc được dữ liệu chấm công từ Sheet 1 của tệp tin Excel!" });
                }

                // Parse danh sách OverTime1 từ Excel
                var overTimes = new List<OverTime1>();
                if (overtimeFile != null && overtimeFile.ContentLength > 0)
                {
                    overTimes = fileService.GetOverTimes(overtimeFile.InputStream);
                }
                else
                {
                    // Thử tìm dữ liệu tăng ca ở Sheet 2 của tệp tin chấm công
                    overTimes = fileService.GetOverTimes(attendanceFile.InputStream);
                }

                // Parse danh sách Employee1 từ Excel tải lên nếu có
                var parsedEmployees = new List<Employee1>();
                if (employeeFile != null && employeeFile.ContentLength > 0)
                {
                    parsedEmployees = fileService.GetEmployees(employeeFile.InputStream);
                }

                string taskId = Guid.NewGuid().ToString();
                ProgressDict[taskId] = 0;
                ErrorDict[taskId] = null;

                // Khởi chạy tiến trình Interop Excel trong luồng chạy ngầm để không block Web Request
                Task.Run(() => DoExport(taskId, year, month, holidays, timeKeepings, overTimes, parsedEmployees));

                return Json(new { success = true, taskId = taskId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi xử lý file Excel: " + ex.Message });
            }
        }

        // GET: /BioTime/GetProgress
        [HttpGet]
        public ActionResult GetProgress(string taskId)
        {
            if (string.IsNullOrEmpty(taskId)) return Json(new { progress = 0 }, JsonRequestBehavior.AllowGet);

            ProgressDict.TryGetValue(taskId, out int progress);
            ErrorDict.TryGetValue(taskId, out string error);

            return Json(new { progress = progress, error = error }, JsonRequestBehavior.AllowGet);
        }

        // GET: /BioTime/DownloadFile
        [HttpGet]
        public ActionResult DownloadFile(string taskId)
        {
            if (string.IsNullOrEmpty(taskId) || !FileDict.TryGetValue(taskId, out string filePath))
            {
                TempData["Error"] = "Báo cáo không tồn tại hoặc đã bị xóa khỏi cache.";
                return RedirectToAction("Index");
            }

            if (!System.IO.File.Exists(filePath))
            {
                TempData["Error"] = "Tệp tin báo cáo Excel không tồn tại trên hệ thống.";
                return RedirectToAction("Index");
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            string fileDownloadName = Path.GetFileName(filePath);

            // Dọn dẹp cache
            string temp;
            FileDict.TryRemove(taskId, out temp);
            int tempProg;
            ProgressDict.TryRemove(taskId, out tempProg);
            string tempErr;
            ErrorDict.TryRemove(taskId, out tempErr);

            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileDownloadName);
        }

        // Tiến trình xử lý dữ liệu và ghi Excel Interop (Giữ nguyên logic gốc của người dùng)
        private void DoExport(string taskId, string year, string month, string holidays, List<TimeKeeping> timeKeepings, List<OverTime1> overTimes, List<Employee1> parsedEmployees)
        {
            var dataServices = new GetDataBioTime();
            var fileService = new FileService();

            List<Employee> employees = new List<Employee>();
            List<OverTime> overTime = new List<OverTime>();
            List<Iclock_transaction> iclockTransactions = new List<Iclock_transaction>();
            List<TemporarySchedule> temporarySchedules = new List<TemporarySchedule>();
            List<TimeInterval> timeIntervals = new List<TimeInterval>();
            List<AttEmployee> attEmployees = new List<AttEmployee>();
            List<AttDepartmentSchedule> attDepartmentSchedule = new List<AttDepartmentSchedule>();
            List<AttAttSchedule> attAttSchedules = new List<AttAttSchedule>();
            List<EmpolyeeSchedule> empolyeeSchedules = new List<EmpolyeeSchedule>();
            List<GroupSchedule> groupSchedules = new List<GroupSchedule>();

            string connectionString = "data source=192.168.1.5;initial catalog=Biotime;persist security info=True;user id=trungtin;password=1234509876;MultipleActiveResultSets=True;App=EntityFramework";

            try
            {
                using (SqlConnection conn = dataServices.OpenConnection(connectionString))
                {
                    // Lấy dữ liệu từ DB giống logic cũ
                    overTime = dataServices.GetOverTime(conn, year, month);
                    
                    if (parsedEmployees != null && parsedEmployees.Count > 0)
                    {
                        // Chuyển đổi dữ liệu nhân viên từ Excel sang định dạng Employee của hệ thống
                        employees = parsedEmployees.Select(e => new Employee
                        {
                            Id = e.Id,
                            EmployeeCode = e.Id,
                            Name = e.Name,
                            Department = e.Department,
                            WorkForm = e.WorkForm,
                            AcceptanceDate = e.AcceptanceDate
                        }).ToList();
                    }
                    else
                    {
                        // Lấy dữ liệu nhân viên từ database nếu không tải file Excel lên
                        employees = dataServices.GetEmployees(conn);
                    }

                    timeIntervals = dataServices.GetTimeIntervals(conn);
                    iclockTransactions = dataServices.GetIclock_Transactions(conn, year, month);
                    temporarySchedules = dataServices.GetTemporarySchedules(conn, year, month);
                    attEmployees = dataServices.GetAttEmployees(conn);
                    attDepartmentSchedule = dataServices.GetAttDepartmentSchedule(conn);
                    attAttSchedules = dataServices.GetAttAttSchedules(conn, month, year);
                    empolyeeSchedules = dataServices.GetEmpolyeeSchedules(conn);
                    groupSchedules = dataServices.GetGroupSchedules(conn);
                }

                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "File", "Template.xlsx");

                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                Excel.Workbook workbook = excelApp.Workbooks.Open(filePath);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                Excel.Worksheet worksheet2 = (Excel.Worksheet)workbook.Sheets[2];

                worksheet.Cells[6, 4].Value = month;
                worksheet.Cells[6, 6].Value = year;

                worksheet2.Cells[6, 4].Value = month;
                worksheet2.Cells[6, 6].Value = year;

                // Lọc danh sách employees dựa trên dữ liệu Excel import
                employees = employees.Where(x => timeKeepings.Any(t => t.Id == x.Id)).ToList();

                var employeeTimeKeeping = employees
                    .Join(
                        timeKeepings,
                        employee => employee.Id,
                        timeKeeping => timeKeeping.Id,
                        (employee, timeKeeping) => new
                        {
                            EmployeeId = employee.Id,
                            EmployeeName = employee.Name,
                            Department = employee.Department,
                            WorkForm = employee.WorkForm,
                            AcceptanceDate = employee.AcceptanceDate,
                            WorkDay = timeKeeping.WorkDay,
                            CheckIn = timeKeeping.CheckIn,
                            CheckOut = timeKeeping.CheckOut,
                            Shift = timeKeeping.Shift,
                            TotalOT = timeKeeping.TotalOT,
                            TotalOTT = timeKeeping.TotalOTT,
                        }
                    )
                    .GroupBy(x => x.EmployeeId)
                    .ToList();

                int startRow = 11;
                int totalRows = employeeTimeKeeping.Count;
                int maxCols = 6 + 31 * 2;

                object[,] data = new object[totalRows, maxCols];
                object[,] data2 = new object[totalRows, maxCols];

                int row = 0;
                foreach (var group in employeeTimeKeeping)
                {
                    var employeeData = group.First();

                    // Ghi thông tin cơ bản
                    data[row, 0] = employeeData.EmployeeId;
                    data[row, 1] = employeeData.EmployeeName;
                    data[row, 2] = employeeData.Department;
                    data[row, 3] = employeeData.WorkForm;
                    data[row, 4] = employeeData.AcceptanceDate;

                    data2[row, 0] = employeeData.EmployeeId;
                    data2[row, 1] = employeeData.EmployeeName;
                    data2[row, 2] = employeeData.Department;
                    data2[row, 3] = employeeData.WorkForm;
                    data2[row, 4] = employeeData.AcceptanceDate;

                    // Ghi thông tin chấm công hàng ngày
                    foreach (var timeKeeping in group)
                    {
                        int day = timeKeeping.WorkDay.Day;
                        int colIndexIn = 6 + (day - 1) * 2;
                        int colIndexOut = colIndexIn + 1;

                        var overtimeEntry = overTimes.FirstOrDefault(ot => ot.Id == timeKeeping.EmployeeId &&
                            ot.StartTime.Day == timeKeeping.WorkDay.Day &&
                            ot.StartTime.Month == timeKeeping.WorkDay.Month);

                        if (fileService.HandleHoliday(holidays).Contains(day))
                        {
                            data[row, colIndexIn] = "";
                        }
                        else if (timeKeeping.Shift.Contains("Bảo vệ"))
                        {
                            if (timeKeeping.CheckIn != "None" && timeKeeping.CheckOut != "None") { data[row, colIndexIn] = "D"; }
                            else if (timeKeeping.CheckIn == "None" && timeKeeping.CheckOut == "None") { data[row, colIndexIn] = "P"; }
                            else if (timeKeeping.CheckIn == "None" || timeKeeping.CheckOut == "None") { data[row, colIndexIn] = "P0"; }
                        }
                        else if (timeKeeping.Shift == "" && overtimeEntry != null && timeKeeping.CheckIn != "None" && timeKeeping.CheckOut != "None")
                        {
                            data[row, colIndexIn] = "CN";
                        }
                        else if (timeKeeping.WorkDay.DayOfWeek == DayOfWeek.Saturday && employeeData.WorkForm == "Gián tiếp" && timeKeeping.CheckIn == "None" && timeKeeping.CheckOut == "None")
                        {
                            data[row, colIndexIn] = "NT7";
                        }
                        else if (timeKeeping.Shift == "" || timeKeeping.Shift.Contains("Cuối tuần") || timeKeeping.WorkDay.DayOfWeek == DayOfWeek.Sunday)
                        {
                            data[row, colIndexIn] = "";
                        }
                        else
                        {
                            if (timeKeeping.CheckIn == "None" && timeKeeping.CheckOut == "None")
                            {
                                data[row, colIndexIn] = "P";
                            }
                            else if (timeKeeping.CheckIn == "None" || timeKeeping.CheckOut == "None")
                            {
                                data[row, colIndexIn] = "P0";
                            }
                            else
                            {
                                if (timeKeeping.Shift.Contains("Sản xuất Sáng") || timeKeeping.Shift.Contains("Bảo trì Sáng")) { data[row, colIndexIn] = "A"; }
                                else if (timeKeeping.Shift.Contains("Chính")) { data[row, colIndexIn] = "D"; }
                                else if (timeKeeping.Shift.Contains("Tối")) { data[row, colIndexIn] = "C"; }
                                else if (timeKeeping.Shift.Contains("Ca Chiều")) { data[row, colIndexIn] = "B"; }
                                TimeSpan checkIn = DateTime.Parse(timeKeeping.CheckIn).TimeOfDay;
                                TimeSpan checkOut = DateTime.Parse(timeKeeping.CheckOut).TimeOfDay;

                                TimeSpan timeDifference = (checkOut - checkIn).Duration();
                                if (timeDifference < TimeSpan.FromHours(2))
                                {
                                    data[row, colIndexIn] = "P";
                                }
                                else if (timeDifference < TimeSpan.FromHours(6) && checkOut > checkIn)
                                {
                                    data[row, colIndexIn] = "P5,D5";
                                }
                            }
                        }

                        // Xử lý tăng ca
                        if (!string.IsNullOrEmpty(timeKeeping.TotalOT))
                        {
                            string totalOTTStr = string.IsNullOrEmpty(timeKeeping.TotalOTT) ? "00:00" : timeKeeping.TotalOTT;
                            string totalOTTStr1 = string.IsNullOrEmpty(timeKeeping.TotalOT) ? "00:00" : timeKeeping.TotalOT;
                            string[] timeParts = totalOTTStr1.Split(':');
                            string[] timePartsT = totalOTTStr.Split(':');

                            double hourT = double.Parse(timePartsT[0]);
                            int minuteT = int.Parse(timePartsT[1]);
                            if (26 <= minuteT && minuteT <= 45)
                                hourT += 0.5;
                            else if (minuteT >= 46)
                                hourT += 1;

                            double hour = double.Parse(timeParts[0]);
                            int minute = int.Parse(timeParts[1]);
                            if (26 <= minute && minute <= 45)
                                hour += 0.5;
                            else if (minute >= 46)
                                hour += 1;
                            if (hour == 0
                                && !timeKeeping.Shift.Contains("Cuối tuần")
                                && timeKeeping.WorkDay.DayOfWeek != DayOfWeek.Sunday
                                && !fileService.HandleHoliday(holidays).Contains(day))
                            {
                                data[row, colIndexOut] = "";
                            }
                            else if (timeKeeping.Shift.Contains("Cuối tuần") || timeKeeping.WorkDay.DayOfWeek == DayOfWeek.Sunday || fileService.HandleHoliday(holidays).Contains(day))
                            {
                                data[row, colIndexIn] = hour > 0 ? hour.ToString() : "";
                                data[row, colIndexOut] = hourT > 0 ? hourT.ToString() : "";
                            }
                            else if ((timeKeeping.Shift.Contains("Bảo vệ") && !fileService.HandleHoliday(holidays).Contains(day)) || (timeKeeping.CheckIn == "None" || timeKeeping.CheckOut == "None"))
                            {
                                data[row, colIndexOut] = "";
                            }
                            else
                            {
                                data[row, colIndexOut] = hour > 0 ? hour.ToString() : "";
                            }
                        }

                        data2[row, colIndexIn] = timeKeeping.CheckIn == "None" ? "" : timeKeeping.CheckIn;
                        data2[row, colIndexOut] = timeKeeping.CheckOut == "None" ? "" : timeKeeping.CheckOut;
                    }

                    row++;
                    // Cập nhật tiến trình chạy: từ 0% đến 90%
                    ProgressDict[taskId] = (row * 90) / totalRows;
                }

                // Ghi mảng dữ liệu vào Excel
                Excel.Range targetRange = worksheet.Range[
                    worksheet.Cells[startRow, 1],
                    worksheet.Cells[startRow + totalRows - 1, maxCols]
                ];
                targetRange.Value = data;
                targetRange.NumberFormat = "General";
                Excel.Range dateCol = worksheet.Range[
                    worksheet.Cells[startRow, 5],
                    worksheet.Cells[startRow + totalRows - 1, 5]
                ];

                dateCol.NumberFormat = "m/d/yyyy";

                Excel.Range targetRange2 = worksheet2.Range[
                    worksheet2.Cells[startRow, 1],
                    worksheet2.Cells[startRow + totalRows - 1, maxCols]
                ];
                targetRange2.Value = data2;
                targetRange2.Columns.AutoFit();

                // Lưu tệp Excel kết quả
                string folder = @"D:\cham-cong";
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                var newFile = Path.Combine(folder, string.Format("Bảng công tháng {0} năm {1}.xlsx", month, year));
                workbook.SaveAs(newFile);
                workbook.Close(false);
                excelApp.Quit();

                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet2);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                FileDict[taskId] = newFile;
                ProgressDict[taskId] = 100; // Hoàn thành
            }
            catch (Exception ex)
            {
                ErrorDict[taskId] = ex.Message;
                ProgressDict[taskId] = -1; // Đánh dấu lỗi
            }
        }
    }
}
