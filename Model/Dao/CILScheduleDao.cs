using iTextSharp.text;
using Model.EF;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;

namespace Model.Dao
{
    public class CILScheduleDao
    {
        DataAccess db = null;
        public CILScheduleDao()
        {
            db = new DataAccess();
        }
        public CILSchedule FindSchedule(long id)
        {
            var model = db.CILSchedules.Find(id);
            return model;
        }
        public bool Create(int month, int year, long DeviceID, string user)
        {
            try
            {

                var model = (from s in db.CILSetUps
                             join d in db.CILDevices on s.DeviceId equals d.Id into f
                             from d in f.DefaultIfEmpty()
                             where d.Id == DeviceID
                             select new
                             {
                                 SetId = s.ID,
                                 CILPoint = s.CILPoint,
                                 Component = s.InsStandard,
                                 Time = s.Time,
                                 Status = s.IsStatus,
                                 Freq = s.Freq,
                                 

                             }).ToList();

                int daysInMonth = DateTime.DaysInMonth(year, month);
                foreach (var item in model)
                {
                    List<DateTime> actionDates = new List<DateTime>();

                    switch (item.Freq)
                    {
                        case "D":
                            for (int day = 1; day <= daysInMonth; day++)
                                actionDates.Add(new DateTime(year, month, day));
                            break;

                        case "W":
                            for (int day = 1; day <= daysInMonth; day++)
                            {
                                var date = new DateTime(year, month, day);
                                if (date.DayOfWeek == DayOfWeek.Monday)
                                    actionDates.Add(date);
                            }
                            break;

                        case "BW":
                            for (int week = 0; week < 5; week += 2)
                            {
                                int day = 1 + (week * 7);
                                if (day <= daysInMonth)
                                    actionDates.Add(new DateTime(year, month, day));
                            }
                            break;

                        case "M":
                            actionDates.Add(new DateTime(year, month, 1));
                            break;

                        default:
                            continue;
                    }

                    foreach (var date in actionDates)
                    {
                        bool exists = db.CILSchedules.Any(x => x.SetId == item.SetId && x.ActionDate == date);
                        if (!exists)
                        {
                            var schedule = new CILSchedule
                            {
                                SetId = item.SetId,
                                ActionDate = date,
                                CreateDate = DateTime.Now,
                                CreateBy = user,
                            };

                            db.CILSchedules.Add(schedule);
                        }
                        else
                        {
                            return false;
                        }

                    }
                    db.SaveChanges();
                }
                return true;
            }
            catch { return false; }
        }
        public bool UpdatePlan(int type, long setId, int? month, int? year)
        {
            try
            {
                var lists = db.CILSchedules.Where(x => x.SetId == setId && x.ActionDate.Month == month && x.ActionDate.Year == year).ToList();
                if (type == 2)
                {
                    foreach (var list in lists)
                    {
                        list.ActionDate = list.ActionDate.AddDays(1);
                    }
                }
                else
                {
                    foreach (var list in lists)
                    {
                        list.ActionDate = list.ActionDate.AddDays(-1);
                    }
                }
                db.SaveChanges();
                return true;
            }
            catch { return false; }
        }
        public DateTime? StartTime(long id, string user)
        {
            var model = FindSchedule(id);

            if (model.StartTime == null)
            {
                model.StartTime = DateTime.Now;
                model.ActionUser = user;
                db.SaveChanges();
            }

            return model.StartTime;
        }
        public DateTime? EndTime(long id)
        {
            var model = FindSchedule(id);

            if (model.EndTime == null)
            {
                model.EndTime = DateTime.Now;

                db.SaveChanges();
            }

            return model.EndTime;
        }
        public bool Result(long id, string result)
        {
            try
            {
                var model = FindSchedule(id);
                if (model.StartTime != null && model.EndTime != null)
                {
                    model.Result = result;
                    db.SaveChanges();
                    return true;
                }
                else { return false; }

            }
            catch { return false; }
        }
        public Dictionary<int, int> GetTotalTimeByDay(IEnumerable<CILSchedule1> model)
        {
            var totalByDay = new Dictionary<int, int>();
            for (int i = 1; i <= 31; i++)
                totalByDay[i] = 0;

            foreach (var item in model)
            {
                if (item.DailyTime != null)
                {
                    foreach (var kv in item.DailyTime)
                    {
                        totalByDay[kv.Key] += kv.Value;
                    }
                }
            }

            return totalByDay;
        }
        public Dictionary<int, int> GetTotalRealTimeByDay(IEnumerable<CILSchedule1> model)
        {
            var totalByDay = new Dictionary<int, int>();
            for (int i = 1; i <= 31; i++)
                totalByDay[i] = 0;

            foreach (var item in model)
            {
                if (item.RealTimeByDay != null)
                {
                    foreach (var kv in item.RealTimeByDay)
                    {
                        totalByDay[kv.Key] += kv.Value;
                    }
                }
            }

            return totalByDay;
        }
        public IEnumerable<CILSchedule1> ViewPlan(long DeviceID, int? month, int? year)
        {
            var model = (from s in db.CILSchedules
                         join u in db.CILSetUps on s.SetId equals u.ID
                         join d in db.CILDevices on u.DeviceId equals d.Id
                         where d.Id == DeviceID && s.ActionDate.Month == month && s.ActionDate.Year == year
                         orderby u.CILPoint
                         group new { s, u } by u.CILPoint into g
                         select new CILSchedule1
                         {
                             CILPoint = g.Key,
                             Component = g.FirstOrDefault().u.InsStandard,
                             Time = g.FirstOrDefault().u.Time,
                             Status = g.FirstOrDefault().u.IsStatus,
                             ActionDate = g.Select(x => x.s.ActionDate).ToList(),
                             Freq = g.FirstOrDefault().u.Freq,
                             SetId = g.FirstOrDefault().u.ID

                         }).ToList();

            return model;
        }
        public IEnumerable<CILSchedule2> ViewWorkPlan(long DeviceID, DateTime? actionDate)
        {
            var model = (from s in db.CILSchedules
                         join u in db.CILSetUps on s.SetId equals u.ID
                         where u.DeviceId == DeviceID && s.Result == null
                         orderby u.CILPoint
                         select new CILSchedule2
                         {
                             Id = s.Id,
                             ActionDate = s.ActionDate,
                             CILPoint = u.CILPoint,
                             IsStatus = u.IsStatus,
                             InsStandard = u.InsStandard,
                             InsItem = u.InsItem,
                             Method = u.Method,
                             FileOPL = u.FileOPL,
                             Tool = u.Tool,
                             Time = u.Time,
                             SetId = u.ID
                         }).ToList();

            if (actionDate != null)
            {
                model = model.Where(x => x.ActionDate.Date == actionDate.Value.Date).ToList();
            }
            else
            {
                model = model.Where(x => x.ActionDate.Date == DateTime.Now.Date).ToList();
            }
            return model;
        }
        public IEnumerable<CILSchedule1> ReportByMachine(long DeviceID, int? month, int? year)
        {
            var raw = (from s in db.CILSchedules
                       join u in db.CILSetUps on s.SetId equals u.ID
                       join d in db.CILDevices on u.DeviceId equals d.Id
                       where d.Id == DeviceID && s.ActionDate.Month == month && s.ActionDate.Year == year
                       orderby u.CILPoint
                       select new
                       {
                           s.ActionDate,
                           s.StartTime,
                           s.EndTime,
                           s.Result,
                           u.Time,
                           u.Freq,
                           u.ID,
                           u.InsStandard,
                           u.IsStatus,
                           u.CILPoint
                       }).ToList();
            var model = raw
                    .GroupBy(x => x.CILPoint)
                    .Select(g => new CILSchedule1
                    {
                        CILPoint = g.Key,
                        Component = g.First().InsStandard,
                        Time = g.First().Time,
                        Status = g.First().IsStatus,
                        Freq = g.First().Freq,
                        SetId = g.First().ID,
                        ActionDate = g.Select(x => x.ActionDate).ToList(),
                        Result = g.Select(x => x.Result).ToList(),
                        DailyTime = g.GroupBy(x => x.ActionDate.Day)
                            .ToDictionary(gr => gr.Key, gr => gr.Sum(x => x.Time)),
                        RealTimeByDay = g.GroupBy(x => x.ActionDate.Day)
                             .ToDictionary(
                                 gr => gr.Key,
                                 gr => gr.Sum(x =>
                                     x.StartTime.HasValue && x.EndTime.HasValue
                                         ? (int)(x.EndTime.Value - x.StartTime.Value).TotalMinutes
                                         : 0
                                 )
                             )
                    }).ToList();

            return model;
        }
        public IEnumerable<CILScheduleSumaryReport> SumaryReport(DateTime? fromDate, DateTime? toDate, string line, string fatory, string device, int page, int pageSize)
        {
            var model = (from s in db.CILSchedules
                         join u in db.CILSetUps on s.SetId equals u.ID into f
                         from u in f.DefaultIfEmpty()
                         join d in db.CILDevices on u.DeviceId equals d.Id into ff
                         from d in ff.DefaultIfEmpty()
                         where s.ActionDate >= fromDate && s.ActionDate <= toDate
                         orderby d.DeviceName
                         group new { s, u, d } by new { u.DeviceId, u.CILPoint } into g
                         select new CILSchedule1
                         {
                             Line = g.FirstOrDefault().d.Line,
                             Fatory = g.FirstOrDefault().d.Factory,
                             DeviceName = g.FirstOrDefault().d.DeviceName,
                             CILPoint = g.Key.CILPoint,
                             Component = g.FirstOrDefault().u.InsStandard,
                             Time = g.FirstOrDefault().u.Time,
                             Status = g.FirstOrDefault().u.IsStatus,
                             ActionDate = g.Select(x => x.s.ActionDate).ToList(),
                             Freq = g.FirstOrDefault().u.Freq,
                             SetId = g.FirstOrDefault().u.ID,
                             Result = g.Select(x => x.s.Result).ToList(),
                             ActionBy = g.Select(x => x.s.ActionUser).ToList(),
                             TotalSetUp = g.Select(x => x.s.ActionDate).Count(),
                             TotalD = g.Count(x => x.s.Result != null && x.s.Result.Trim().ToUpper() == "D"),
                             TotalKD = g.Count(x => x.s.Result != null && x.s.Result.Trim().ToUpper() == "KD"),
                             TotalKHT = g.Count(x => string.IsNullOrEmpty(x.s.Result)),
                             Details = g.Select(x => new CILSchedule3
                             {
                                 Result = x.s.Result,
                                 ActionUser = x.s.ActionUser,
                                 ActionDate = x.s.ActionDate
                             }).ToList(),
                         }).ToList();


            if (!string.IsNullOrEmpty(line))
            {
                model = model.Where(x => x.Line.Contains(line)).ToList();
            }
            if (!string.IsNullOrEmpty(fatory))
            {
                model = model.Where(x => x.Fatory.Contains(fatory)).ToList();
            }
            if (!string.IsNullOrEmpty(device))
            {
                model = model.Where(x => x.DeviceName == device).ToList();
            }
            var allDetails = model
                 .SelectMany(m => m.Details
                     .Where(d => string.IsNullOrEmpty(d.Result) || d.Result.Trim().ToUpper() == "KD")
                     .Select(d => new CILScheduleSumaryReport
                     {
                         SetId = m.SetId,
                         Component = m.Component,
                         ResultText = string.IsNullOrEmpty(d.Result) ? "Không hoàn thành" : "Không đạt",
                         ActionUser = d.ActionUser,
                         Line = m.Line,
                         DeviceName = m.DeviceName,
                         ActionDate = d.ActionDate ?? DateTime.MinValue,

                         TotalD = m.Details.Count(x => x.Result != null && x.Result.Trim().ToUpper() == "D"),
                         TotalKD = m.Details.Count(x => x.Result != null && x.Result.Trim().ToUpper() == "KD"),
                         TotalKHT = m.Details.Count(x => string.IsNullOrEmpty(x.Result)),
                         TotalSetUp = m.Details.Count()
                     }))
                 .OrderByDescending(x => x.ActionDate)
                 .ToPagedList(page, pageSize);
            return allDetails;
      
        }
        public CILSchedule2 ViewWorkPlan(long id)
        {
            var model = (from s in db.CILSchedules
                         join u in db.CILSetUps on s.SetId equals u.ID
                         orderby u.CILPoint
                         where s.Id == id
                         select new CILSchedule2
                         {
                             
                             Id = s.Id,
                             ActionDate = s.ActionDate,
                             CILPoint = u.CILPoint,
                             IsStatus = u.IsStatus,
                             InsStandard = u.InsStandard,
                             InsItem = u.InsItem,
                             Method = u.Method,
                             FileOPL = u.FileOPL,
                             Tool = u.Tool,
                             Time = u.Time,
                             SetId = u.ID,
                             StartTime = s.StartTime,
                             EndTime = s.EndTime,
                             Result = s.Result,
                             DevcieId = u.DeviceId,

                         }).FirstOrDefault();
            return model;
        }
        public bool UpdateSchedule(long setId, DateTime actionDate, string user)
        {

            var model = db.CILSchedules.Where(x => x.SetId == setId).ToList();
            var existing = model.Where(x => x.ActionDate.Date == actionDate.Date).ToList();

            if (existing.Any())
            {
                foreach (var item in existing)
                {
                    db.CILSchedules.Remove(item);
                }
            }
            else
            {
                db.CILSchedules.Add(new CILSchedule
                {
                    SetId = setId,
                    ActionDate = actionDate,
                    CreateBy = user,
                    CreateDate = DateTime.Now,
                });
            }

            db.SaveChanges();
            return true;
        }

    }
}
