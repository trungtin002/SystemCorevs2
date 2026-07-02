using Model.EFBioTime;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using OfficeOpenXml;

namespace ChamCong.Services
{
    public class FileService 
    {
        // Đọc sheet Excel thành DataTable dựa trên tên cột tiêu đề
        public DataTable ExcelSheetToDataTable(Stream fileStream, int sheetIndex, string headerName)
        {
            fileStream.Position = 0; // Đưa con trỏ đọc về đầu stream
            var dt = new DataTable();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage(fileStream))
            {
                if (package.Workbook.Worksheets.Count <= sheetIndex) return dt;
                var ws = package.Workbook.Worksheets[sheetIndex];
                
                int rows = ws.Dimension?.Rows ?? 0;
                int cols = ws.Dimension?.Columns ?? 0;
                if (rows == 0 || cols == 0) return dt;

                int headerRow = 1;
                for (int r = 1; r <= Math.Min(15, rows); r++)
                {
                    bool found = false;
                    for (int c = 1; c <= cols; c++)
                    {
                        if (ws.Cells[r, c].Text?.Trim() == headerName)
                        {
                            headerRow = r;
                            found = true;
                            break;
                        }
                    }
                    if (found) break;
                }

                for (int c = 1; c <= cols; c++)
                {
                    string colName = ws.Cells[headerRow, c].Text?.Trim();
                    if (string.IsNullOrEmpty(colName)) colName = "Column" + c;
                    
                    int count = 1;
                    string tempName = colName;
                    while (dt.Columns.Contains(tempName))
                    {
                        tempName = colName + "_" + count++;
                    }
                    dt.Columns.Add(tempName);
                }

                for (int r = headerRow + 1; r <= rows; r++)
                {
                    var row = dt.NewRow();
                    bool hasData = false;
                    for (int c = 1; c <= cols; c++)
                    {
                        string val = ws.Cells[r, c].Text?.Trim() ?? "";
                        row[c - 1] = val;
                        if (!string.IsNullOrEmpty(val)) hasData = true;
                    }
                    if (hasData) dt.Rows.Add(row);
                }
            }
            return dt;
        }

        // Lấy danh sách chấm công từ file stream Excel
        public List<TimeKeeping> GetTimeKeepings(Stream fileStream)
        {
            var dt = ExcelSheetToDataTable(fileStream, 0, "Mã nhân viên");
            return ConvertToTimeKeepingList(dt);
        }

        // Lấy danh sách tăng ca từ file stream Excel
        public List<OverTime1> GetOverTimes(Stream fileStream)
        {
            var dt = ExcelSheetToDataTable(fileStream, 1, "Mã nhân viên");
            return ConvertToOverTime(dt);
        }

        // Lấy danh sách nhân viên từ file stream Excel
        public List<Employee1> GetEmployees(Stream fileStream)
        {
            var dt = ExcelSheetToDataTable(fileStream, 0, "Mã nhân viên");
            return ConvertToEmployeeList(dt);
        }

        public List<Employee1> ConvertToEmployeeList(DataTable dataTable)
        {
            var list = new List<Employee1>();
            foreach (DataRow row in dataTable.Rows)
            {
                DateTime? acceptanceDate = null;
                string dateStr = row["Ngày thuê"]?.ToString();
                if (!string.IsNullOrWhiteSpace(dateStr) && DateTime.TryParse(dateStr, out DateTime parsedDate))
                {
                    acceptanceDate = parsedDate;
                }

                list.Add(new Employee1
                {
                    Id = row["Mã nhân viên"]?.ToString(),
                    Name = row["Tên nhân viên"]?.ToString(),
                    WorkForm = row["Tên địa phương"]?.ToString(),
                    Department = row["Bộ phận"]?.ToString(),
                    AcceptanceDate = acceptanceDate
                });
            }
            return list;
        }
        public List<TimeKeeping> ConvertToTimeKeepingList(DataTable dataTable)
        {
            var list = new List<TimeKeeping>();
            foreach (DataRow row in dataTable.Rows)
            {
                list.Add(new TimeKeeping
                {
                    Id = row["Mã nhân viên"].ToString(),
                    WorkDay = DateTime.Parse(row["Ngày"].ToString()),
                    Shift = row["Ca"].ToString(),
                    CheckIn = row["Giờ vào"].ToString(),
                    CheckOut = row["Giờ ra"].ToString(),                   
                    TotalOT = row["Total OT"].ToString(),
                    TotalOTT = row["Total OT(T)"].ToString(),
                });
            }
            return list;
        }
        public List<OverTime1> ConvertToOverTime(DataTable dataTable)
        {
            var list =new List<OverTime1>();
            foreach (DataRow row in dataTable.Rows)
            {
                list.Add(new OverTime1
                {
                    Id = row["Mã nhân viên"].ToString(),
                    Name = row["Tên nhân viên"].ToString(),
                    Department = row["Bộ phận"].ToString(),
                    StartTime = DateTime.Parse(row["Thời gian bắt đầu"].ToString()),
                    EndTime = DateTime.Parse(row["Thời gian kết thúc"].ToString()),
                });
            }
            return list;
        }
        public List<int> HandleHoliday(string txtHoliday)
        {
            List<int> holidayDays = new List<int>(); 

            if (!string.IsNullOrWhiteSpace(txtHoliday)) 
            {
                string[] dayStrings = txtHoliday.Split(','); 

                foreach (var dayStr in dayStrings)
                {
                    if (int.TryParse(dayStr.Trim(), out int day)) 
                    {
                        holidayDays.Add(day); 
                    }
                }
            }

            return holidayDays;
        }
    }
}
