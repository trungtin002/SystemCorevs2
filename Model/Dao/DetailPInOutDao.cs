using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using PagedList;
using static System.Data.Entity.Infrastructure.Design.Executor;
using static Model.EF.DetailPInOut;


namespace Model.Dao
{
    public class DetailPInOutDao
    {
        DataAccess db = null;
        public DetailPInOutDao()
        {
            db = new DataAccess();
        }

        public List<DetailPInOut> ListID(long id)
        {
            return db.DetailPInOuts.Where(x => x.ID == id).OrderBy(x=>x.Time).ToList();
        }
        public bool Insert(DetailPInOut item)
        {
            try
                {
                    db.DetailPInOuts.Add(item);
                    db.SaveChanges();
                    return true;
                }
                catch
            {return false;}
           
        }
        public IEnumerable<DePInOut1> ViewList(long id)
        {
            var model = (from a in db.DetailPInOuts                         
                         where a.ID == id
                         orderby a.Time
                         select new DePInOut1
                         {
                             BV=a.BV,
                             Time=a.Time,
                             Type=a.Type,
                             
                         });
            return model.ToList();
        }

        public IEnumerable<DePInOut4> ViewReport(string searchString,string type, int page, int pageSize, DateTime? fromDate, DateTime? toDate)
        {
            var model = (from a in db.DetailPInOuts
                         join p in db.PInOuts on a.ID equals p.ID 
                         where p.TimeFrom >= fromDate && p.TimeFrom <= toDate
                         select new DePInOut4
                         {
                             Type = a.Type,
                             Time = a.Time,
                             ID = p.ID,
                             Image2 = "",
                             PerID = p.PerID,
                             TimeFrom = p.TimeFrom,
                             TimeTo = p.TimeTo,
                             IsBack = p.IsBack,
                             FromPlace = p.FromTo,
                             ToPlace1 = p.Type1,
                             OtherPlace = p.OtherPlace,
                             DepName = "",
                             PerName = "",
                             DepID = 0,
                             Reason = p.Reason,
                             Location = a.Location,
                             Goods = p.Goods,
                             GType = p.GType,
                             GDate = p.GDate,
                         }).ToList();
            var result = new List<DePInOut4>();
            if (!string.IsNullOrEmpty(type) && type.Contains("WNG"))
            {
                var diList = model.Where(x => x.Type == 0).ToList();
                var veList = model.Where(x => x.Type == 1).ToList();

                foreach (var di in diList)
                {
                    var veGanNhat = veList
                        .Where(v => v.ID == di.ID && v.Time > di.Time)
                        .OrderBy(v => (v.Time - di.Time).TotalMinutes)
                        .FirstOrDefault();

                    if (veGanNhat != null)
                    {
                        double moveMinutes = (veGanNhat.Time - di.Time).TotalMinutes;

                        string from = di.FromPlace?.Trim().ToUpper();
                        string to = di.ToPlace1?.Trim().ToUpper();

                        bool isValid = false;

                        if ((from.Contains("HP")  && to.Contains("HP")) || (from.Contains("LH") && to.Contains("LH")))
                        {
                            if (moveMinutes >= 10)
                                isValid = true;
                        }
                        else if ((from.Contains("HP") && to.Contains("LH")) || (from.Contains("LH") && to.Contains("HP")))
                        {
                            if (moveMinutes >= 30)
                                isValid = true;
                        }

                        if (isValid)
                        {
                            result.Add(new DePInOut4
                            {
                                Image2 = "",
                                Location = di.Location,
                                FromPlace = di.FromPlace,
                                DepName = di.DepName,
                                PerName = di.PerName,
                                TimeFrom = di.TimeFrom,
                                TimeTo = di.TimeTo,
                                PerID = di.PerID,
                                Department = di.DepName,
                                TimeGoReal = di.Time,
                                ToPlace = di.ToPlace1,
                                TimeToReal = veGanNhat.Time,
                                BackPlace = veGanNhat.FromPlace,
                                Reason = di.Reason,
                                Goods = di.Goods,
                                ID = di.ID,
                                MoveMinutes = moveMinutes
                            });

                            veList.Remove(veGanNhat);
                        }
                        else
                        {
                            if (di.IsBack == true)
                            {
                                result.Add(new DePInOut4
                                {
                                    Image2 = "",
                                    Location = di.Location,
                                    FromPlace = di.FromPlace,
                                    DepName = di.DepName,
                                    PerName = di.PerName,
                                    TimeFrom = di.TimeFrom,
                                    TimeTo = di.TimeTo,
                                    PerID = di.PerID,
                                    Department = di.DepName,
                                    TimeGoReal = di.Time,
                                    ToPlace = di.ToPlace1,
                                    Reason = di.Reason,
                                    Goods = di.Goods,
                                    ID = di.ID,
                                    
                                });
                            }
                        }
                    }
                }
            }
            else if (!string.IsNullOrEmpty(type) && type.Contains("WG"))
            {
                var diList = model.Where(x => x.Type == 2).ToList();
                var veList = model.Where(x => x.Type == 3).ToList(); 

                foreach (var di in diList)
                {
                    var veGanNhat = veList
                        .Where(v => v.ID == di.ID && v.Time > di.Time)
                        .OrderBy(v => (v.Time - di.Time).TotalMinutes)
                        .FirstOrDefault();

                    if (veGanNhat != null)
                    {
                        double moveMinutes = (veGanNhat.Time - di.Time).TotalMinutes;

                        string from = di.FromPlace?.Trim().ToUpper() ?? "";
                        string to = di.ToPlace1?.Trim().ToUpper() ?? "";

                        bool isValid = false;
                        double allowedMinutes = 0;

                        if ((from.Contains("HP") && to.Contains("HP")) || (from.Contains("LH") && to.Contains("LH")))
                        {
                            allowedMinutes = 10;
                        }
                        else if ((from.Contains("HP") && to.Contains("LH")) || (from.Contains("LH") && to.Contains("HP")))
                        {
                            allowedMinutes = 30;
                        }

                        isValid = moveMinutes <= allowedMinutes;

                        if (!isValid)
                        {
                            result.Add(new DePInOut4
                            {
                                Image2 = "",
                                Location = di.Location,
                                FromPlace = di.FromPlace,
                                DepName = di.DepName,
                                PerName = di.PerName,
                                TimeFrom = di.TimeFrom,
                                TimeTo = di.TimeTo,
                                PerID = di.PerID,
                                Department = di.DepName,
                                TimeGoReal = di.Time,
                                ToPlace = di.ToPlace1,
                                TimeToReal = veGanNhat.Time,
                                BackPlace = veGanNhat.FromPlace,
                                Reason = di.Reason,
                                Goods = di.Goods,
                                ID = di.ID,
                                MoveMinutes = moveMinutes,
                                
                            });
                        }

                        veList.Remove(veGanNhat); 
                    }
                    else
                    {
                        
                        if (di.GType == 1 && di.IsBack == true )
                        {
                            result.Add(new DePInOut4
                            {
                                Image2 = "",
                                Location = di.Location,
                                FromPlace = di.FromPlace,
                                DepName = di.DepName,
                                PerName = di.PerName,
                                TimeFrom = di.TimeFrom,
                                TimeTo = di.TimeTo,
                                PerID = di.PerID,
                                Department = di.DepName,
                                TimeGoReal = di.Time,
                                ToPlace = di.ToPlace1,
                                Reason = di.Reason,
                                Goods = di.Goods,
                                ID = di.ID,
                               
                            });
                        }
                    }
                }
            }

            return result.ToPagedList(page, pageSize);
        }
    }
}
