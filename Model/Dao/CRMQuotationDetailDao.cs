using System;
using System.Collections.Generic;
using System.Linq;
using Model.View;
using Model.EF;


namespace Model.Dao
{
    public class CRMQuotationDetailDao
    {
        DataAccess db = null;
        public CRMQuotationDetailDao()
        {
            db = new DataAccess();
        }
        public CRMQuotationDetail ViewDetail(long id)
        {
            return db.CRMQuotationDetails.Find(id);
        }
        public CRMQuotationDetail ViewDetail(long idquo,string oper)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == oper).FirstOrDefault();
            }
            catch { return null; }
        }
        public int? GetQty(long idquo, string oper)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == oper).FirstOrDefault().Quantity;
            }
            catch { return null; }
        }
        public bool? GetC1(long idquo, string oper)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == oper).FirstOrDefault().InfoC1;
            }
            catch { return null; }
        }
        public DateTime? GetCompletedDate(long idquo, string oper)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == oper).FirstOrDefault().CompletedDate;
            }
            catch { return null; }
        }
        public string GetT4(long idquo, string oper)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == oper).FirstOrDefault().InfoT4;
            }
            catch { return "N/A"; }
        }
        public bool ChangeStatusPendding(long id)
        {
            var cate = db.CRMQuotationDetails.Find(id);
            cate.Pending = !cate.Pending;
            db.SaveChanges();
            return cate.Pending;
        }
        public bool StopPendding(long id)
        {
            var cate = db.CRMQuotationDetails.Find(id);
            cate.Pending = false;
            db.SaveChanges();
            return cate.Pending;
        }
        public bool CheckOperDelay(long idquo)
        {
            bool delay = false;
            var cate = db.CRMQuotationDetails.Where(x=>x.IDQuo==idquo);
            foreach(var item in cate)
            {
                if(item.Completed==false && item.Deadline< DateTime.Now)
                {
                    delay = true;
                }    
            }    
            db.SaveChanges();
            return delay;
        }
        public bool CheckDelay(long id)
        {
            bool delay = false;
            var item = db.CRMQuotationDetails.Find(id);
            if (item.Completed == false && item.Deadline < DateTime.Now)
            {
                delay = true;
            }

            db.SaveChanges();
            return delay;
        }
        public bool GetStatusPendding(long idquo)
        {
            try
            {
                bool pendding = false;
                var model = db.CRMQuotationDetails.Where(x => x.IDQuo == idquo).Select(x=>x.Pending).ToList();
                foreach(var item in model)
                {
                    if(item ==true)
                    { pendding = true; }    
                }    
                return pendding;
            }
            catch
            { return false; }

        }
        public bool CheckQuotationCompleteA(long idquo)
        {
            try
            {
                bool st = true;
                var model = db.CRMQuotationDetails.Where(x => x.IDQuo == idquo).ToList();
                foreach (var item in model)
                {
                    if (item.IDOpe != "acco" && item.Completed==false)
                    { st = false; }
                }
                return st;
            }
            catch
            { return false; }

        }
        public bool CheckQuotationComplete(long idquo)
        {
            try
            {
                bool st = true;
                var model = db.CRMQuotationDetails.Where(x => x.IDQuo == idquo).ToList();
                foreach (var item in model)
                {
                    if (item.Completed == false)
                    { st = false; }
                }
                return st;
            }
            catch
            { return false; }

        }
        public IEnumerable<TimeLine1> GetAllTimeLine()
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.CRMQuotationDetails
                         join p in db.CRMQuotationPs
                                 on a.IDQuo equals p.ID
                         where a.StartDate != null && a.Deadline != null && p.Status!=0
                         orderby a.StartDate
                         select new TimeLine1
                         {
                             Name = a.Owner,
                             StartTime = a.StartDate.Value,
                             EndTime = a.Deadline.Value,
                             Subject = a.IDQuo.ToString(),
                             Tooltip = a.OperName + "(Sumtime:" + a.SumTime + ")",
                             //Status = (a.CompletedDate == null && a.Deadline < homnay) ? "0" : ((a.CompletedDate == null && a.Deadline > homnay) ? "1" : ((a.CompletedDate != null && a.CompletedDate > a.Deadline) ? "2" : "3")),
                             // chua xong & ko tre1 & tre2 = 1 , chua xong & ko tre1 & ko tre2 = 2 ,   xong & ko tre1 & tre2 = 3 ,xong & ko tre1 & ko tre2 = 4 , con lai = 0
                             Status = (a.CompletedDate == null && a.Deadline > homnay && p.Deadline < homnay) ? "1" : (((a.CompletedDate == null && a.Deadline > homnay && p.Deadline > homnay) ? "2" : ((a.CompletedDate != null && a.Deadline > a.CompletedDate && p.Deadline < a.CompletedDate) ? "3" : ((a.CompletedDate != null && a.Deadline > a.CompletedDate && p.Deadline > a.CompletedDate) ? "4" : "0")))),
                         });
            return model.ToList();
        }
        public IEnumerable<TimeLine1> Index3()
        {
            DateTime homnay = DateTime.Now;
            var model = (from a in db.CRMQuotationDetails
                         join p in db.CRMQuotationPs
                                 on a.IDQuo equals p.ID
                         where a.StartDate != null && a.Deadline != null && p.Status == 1 && a.CompletedDate == null
                         orderby a.StartDate
                         select new TimeLine1
                         {
                             Name = a.Owner,
                             StartTime = a.StartDate.Value,
                             EndTime = a.Deadline.Value,
                             Subject = a.IDQuo.ToString(),
                             Tooltip = a.OperName + "(Sumtime:" + a.SumTime + ")",
                             //Status = (a.CompletedDate == null && a.Deadline < homnay) ? "0" : ((a.CompletedDate == null && a.Deadline > homnay) ? "1" : ((a.CompletedDate != null && a.CompletedDate > a.Deadline) ? "2" : "3")),
                             // chua xong & ko tre1 & tre2 = 1 , chua xong & ko tre1 & ko tre2 = 2 ,   xong & ko tre1 & tre2 = 3 ,xong & ko tre1 & ko tre2 = 4 , con lai = 0
                             Status = (a.Deadline > homnay && p.Deadline > homnay) ? "chua-chua" : (((a.Deadline > homnay && p.Deadline < homnay) ? "chua-tre" : ((a.Deadline < homnay && p.Deadline > homnay) ? "tre-chua" : ((a.Deadline < homnay && p.Deadline < homnay) ? "tre-tre" : "0")))),
                         });
            return model.ToList();
        }

        public List<CRMQuotationDetail> ListQuotation(long id)
        {
            return db.CRMQuotationDetails.Where(x => x.IDQuo == id).OrderBy(x => x.Stt).ToList();
        }
        public List<string> GetListOwner(long id)
        {
            return db.CRMQuotationDetails.Where(x => x.IDQuo == id).Select(x=>x.Owner).ToList();
        }

        public long Insert(CRMQuotationDetail item)
        {

            db.CRMQuotationDetails.Add(item);
            db.SaveChanges();
            return item.ID;
        }
     
        public DateTime? GetStartTime(long idquo)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.StartDate != null).OrderBy(x => x.StartDate).FirstOrDefault().StartDate;
            }
            catch
            {
                return null;
            }
        }
        public DateTime? GetEndTime(long idquo)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.Deadline !=null ).OrderByDescending(x => x.Deadline).FirstOrDefault().Deadline;
            }
            catch
            {
                return null;
            }
            
        }
        public DateTime? GetEndDeadline2(string oper)
        {
            try
            {
                //List<long> idQuoWorking = db.CRMQuotationPs.Where(x => x.Status == 1).Select(x => x.ID).ToList();
                return db.CRMQuotationDetails.Where(x => x.IDOpe == oper && x.Status == 1).OrderByDescending(x => x.Deadline).FirstOrDefault().Deadline;
            }
            catch
            {
                return null;
            }
           
        }
        public DateTime? GetEndDeadline(string owner)
        {
            try
            {
                //List<long> idQuoWorking = db.CRMQuotationPs.Where(x => x.Status == 1).Select(x => x.ID).ToList();
                return db.CRMQuotationDetails.Where(x => x.Owner == owner && x.Status == 1).OrderByDescending(x => x.Deadline).FirstOrDefault().Deadline;
            }
            catch
            {
                return null;
            }
            
        }
        public DateTime? GetEndDeadline(string oper, string owner)
        {
            try
            {
                //List<long> idQuoWorking = db.CRMQuotationPs.Where(x => x.Status == 1).Select(x => x.ID).ToList();
                return db.CRMQuotationDetails.Where(x => x.Owner == owner && x.IDOpe == oper && x.Status == 1).OrderByDescending(x => x.Deadline).FirstOrDefault().Deadline;
            }
            catch
            {
                return null;
            }
            
        }

        public List<CRMQuotationDetail> GetListNotFinish()
        {
            DateTime hientai = DateTime.Now;
            //List<long> idQuoWorking = db.CRMQuotationPs.Where(x => x.Status == 1).Select(x => x.ID).ToList();
            return db.CRMQuotationDetails.Where(x =>x.Deadline !=null && x.Deadline > hientai && x.IDOpe != "resi" && x.IDOpe != "comp" && x.Status==1).OrderBy(x => x.ID).ToList();
        }
        public List<CRMQuotationDetail> GetListNotFinish(long idquo)
        {
            DateTime hientai = DateTime.Now;
            return db.CRMQuotationDetails.Where(x => x.Deadline != null && x.Deadline > hientai && x.Status == 1 && x.IDQuo==idquo).OrderBy(x => x.ID).ToList();
        }
        public List<CRMQuotationDetail> GetListYCBG(long id)
        {
            return db.CRMQuotationDetails.Where(x => x.IDQuo==id).OrderBy(x => x.Stt).ToList();
        }
        public bool UpdateBasic(CRMQuotationDetail item,int status)
        {
            try
            {
                var cate = db.CRMQuotationDetails.Find(item.ID);

                    cate.Note = item.Note;
                    cate.Status = status;
                    db.SaveChanges();
                    return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateDeadline(long id, DateTime? time, string user)
        {
            try
            {
                var cate = db.CRMQuotationDetails.Find(id);
                if (cate.Owner == user)
                {
                    cate.Deadline = time;
                    db.SaveChanges();
                    return true;
                }
                else
                { return false; }
            }
            catch
            {
                return false;
            }
        }
        public void UpdateidTask(long id, long? idtask)
        {
            try
            {
                    var cate = db.CRMQuotationDetails.Find(id);
                    cate.IdTask = idtask;
                    db.SaveChanges();              
            }
            catch
            {  }
        }
        public bool UpdateOwner(long id, string newowner)
        {
            try
            {
                var cate = db.CRMQuotationDetails.Find(id);
                cate.Owner = newowner;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public void UpdatefromTask(long id, DateTime? fdate, bool fini, string owner) ////// Khi Task thay đổi trạng thái từ chưa hoàn thành qua hoàn thành sẽ cập nhật Deadline cho các công đoạn liên quan
        {
            try
            {
                
                var cate = db.CRMQuotationDetails.Find(id);
                bool oldcomplete = cate.Completed;
                cate.CompletedDate = fdate;
                cate.Completed= fini;
                cate.Owner = owner;
                db.SaveChanges();
                
                #region Nếu công đoạn Khuôn hoàn thành thì update time cho RDM
                if (cate.IDOpe == "mold" && cate.Completed == true && oldcomplete == false)
                {
                    var deves = new CRMQuotationDetailDao().ViewDetail(cate.IDQuo, "deve");
                    DateTime etime = AddMinutesHC(DateTime.Now, deves.SumTime.Value);
                    UpdatePlanTime(deves.ID, DateTime.Now, etime);
                    StopPendding(deves.ID);
                    new TaskDao().StopPause(deves.IdTask.Value, DateTime.Now, etime);
                }
                #endregion

                #region Nếu công đoạn Đóng gói hoàn thành thì update time cho Vận chuyển
                if (cate.IDOpe == "pack" && cate.Completed == true && oldcomplete==false)
                {                  
                    var trans = new CRMQuotationDetailDao().ViewDetail(cate.IDQuo, "tran");
                    DateTime etime = AddMinutesHC(DateTime.Now, trans.SumTime.Value);
                    UpdatePlanTime(trans.ID, DateTime.Now, etime);
                    StopPendding(trans.ID);
                    new TaskDao().StopPause(trans.IdTask.Value, DateTime.Now, etime);
                }
                #endregion

                #region Nếu tất cả công đoạn hoàn thành thì update time cho Kế toán
                bool stQuoCom = CheckQuotationCompleteA(cate.IDQuo);
                if(stQuoCom==true)
                {
                    var acco = new CRMQuotationDetailDao().ViewDetail(cate.IDQuo, "acco");
                    DateTime etime = AddMinutesHC(DateTime.Now, acco.SumTime.Value);
                    UpdatePlanTime(acco.ID, DateTime.Now, etime);
                    StopPendding(acco.ID);
                    new TaskDao().StopPause(acco.IdTask.Value, DateTime.Now, etime);
                }
                #endregion
            }
            catch
            { }
        }
        public void UpdatePlanTime(long id, DateTime stime, DateTime etime)
        {
            try
            {
                var cate = db.CRMQuotationDetails.Find(id);
                cate.StartDate = stime;
                cate.Deadline = etime;

                db.SaveChanges();
            }
            catch
            { }
        }
        public int CountOperCom(long idquo)
        {
            return db.CRMQuotationDetails.Where(x =>x.IDQuo==idquo && x.Completed==true).Count();
        }
        public int CountOperAll(long idquo)
        {
            return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.Deadline != null).Count();
        }
        public DateTime? GetDeadlineTreNhat(long idquo)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.Deadline != null).OrderByDescending(x => x.Deadline).FirstOrDefault().Deadline;
            }
            catch
            { return null; }
        }
        public DateTime? GetDeadlinePacking(long idquo)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe=="pack" && x.Deadline != null).FirstOrDefault().Deadline.Value;
            }
            catch
            { return null; }
        }
        public DateTime? GetDeadlineOper(long idquo,string operid)
        {
            try
            {
                return db.CRMQuotationDetails.Where(x => x.IDQuo == idquo && x.IDOpe == operid && x.Deadline != null).FirstOrDefault().Deadline.Value;
            }
            catch
            { return null; }
        }
        public void UpdateDetailNewTime(CRMQuotationDetail item)
        {
            try
            {
                
                DateTime? hancuoi = GetEndDeadline(item.Owner);
                DateTime? ngaydau = null;
                if (hancuoi == null || hancuoi < DateTime.Now)
                {
                    ngaydau = DateTime.Now;
                }
                else
                {
                    ngaydau = hancuoi.Value;
                }
                DateTime? deadline = AddMinutesHC(ngaydau.Value, item.SumTime.Value);
                UpdateTime(item.ID, ngaydau, deadline);

                ////////////// Update thời gian Task//////////////////////////
                new TaskDao().YCBGUpdateTime(item.IdTask.Value, ngaydau.Value, deadline.Value);

            }
            catch
            {}
        }
        public bool UpdatePriority(long id, int pri)
        {
            try
            {
                var item = db.CRMQuotationDetails.Find(id);
                item.Priority = pri;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdatePriorityAll(long idquo, int pri)
        {
            try
            {
                db.CRMQuotationDetails.Where(x => x.IDQuo ==idquo).ToList().ForEach(f => f.Priority = pri);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdatePriorityAll(int pri)
        {
            try
            {
                db.CRMQuotationDetails.Where(x => x.ID>0).ToList().ForEach(f => f.Priority = pri);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void UpdateDetailNewTime2(CRMQuotationDetail item)
        {
            try
            {
                DateTime? Timetrenhat = null;
                DateTime? TimeCDpacking = null;
                DateTime? TimeCDmold = null;
                if (GetDeadlineTreNhat(item.IDQuo) != null)
                {
                    Timetrenhat = GetDeadlineTreNhat(item.IDQuo).Value;
                }
                else
                { Timetrenhat = DateTime.Now; }

                if (GetDeadlineOper(item.IDQuo, "mold") != null)
                {
                    TimeCDmold = GetDeadlineOper(item.IDQuo, "mold").Value;
                }
                else
                { TimeCDmold = DateTime.Now; }

                if (GetDeadlineOper(item.IDQuo,"pack") != null)
                {
                    TimeCDpacking = GetDeadlineOper(item.IDQuo, "pack").Value;
                }
                else
                { TimeCDpacking = DateTime.Now; }

                DateTime? ngaydau = null;
                DateTime? deadline = null;
                DateTime? hancuoi = GetEndDeadline(item.Owner);

                /////// ngay 9 thang 12 them cong doan dong goi va khuon
                if (item.IDOpe != "resi" || item.IDOpe != "comp" || item.IDOpe != "deve" || item.IDOpe != "pack" || item.IDOpe != "acco" || item.IDOpe != "test" || item.IDOpe != "mold")
                {                   
                    if (hancuoi == null || hancuoi < DateTime.Now)
                    {
                        ngaydau = DateTime.Now;
                    }
                    else
                    {
                        ngaydau = hancuoi.Value;
                    }
                     deadline = AddMinutesHC(ngaydau.Value, item.SumTime.Value);
                }
                if (item.IDOpe == "resi" || item.IDOpe == "comp" || item.IDOpe == "test")
                {                    
                    deadline = Timetrenhat;
                    ngaydau = deadline.Value.AddHours(-1);
                }

                if (item.IDOpe == "deve")
                {
                    if (hancuoi == null || hancuoi < TimeCDmold)
                    {
                        ngaydau = TimeCDmold;
                    }
                    else
                    {
                        ngaydau = hancuoi.Value;
                    }
                    deadline = AddMinutesHC(ngaydau.Value, item.SumTime.Value);
                }

                if (item.IDOpe == "tran")
                {                  
                    if (hancuoi == null || hancuoi < TimeCDpacking)
                    {
                        ngaydau = TimeCDpacking;
                    }
                    else
                    {
                        ngaydau = hancuoi.Value;
                    }
                    deadline = AddMinutesHC(ngaydau.Value, item.SumTime.Value);
                }
                if (item.IDOpe == "acco")
                {                  
                    if (hancuoi == null || hancuoi < Timetrenhat)
                    {
                        ngaydau = Timetrenhat;
                    }
                    else
                    {
                        ngaydau = hancuoi.Value;
                    }
                    deadline = AddMinutesHC(ngaydau.Value, item.SumTime.Value);
                }
                UpdateTime(item.ID, ngaydau, deadline);
                ////////////// Update thời gian Task//////////////////////////
                new TaskDao().YCBGUpdateTime(item.IdTask.Value, ngaydau.Value, deadline.Value);

            }
            catch
            { }
        }
        public void UpdateTimeAll()
        {
            try
            {
                DateTime hientai = DateTime.Now;
                var listall= db.CRMQuotationDetails.Where(x => x.Deadline > hientai).OrderBy(x => x.ID).ToList();
                foreach (var item in listall)
                {                  
                    UpdateTime(item.ID, null,null);
                }
                foreach (var item in listall)
                {
                    DateTime? hancuoi = GetEndDeadline(item.Owner);
                    if (hancuoi == null || hancuoi < DateTime.Now)
                    {
                        item.StartDate = DateTime.Now;
                    }
                    else
                    {
                        item.StartDate = hancuoi.Value;
                    }
                    item.Deadline = AddMinutesHC(item.StartDate.Value, item.SumTime.Value);

                    UpdateTime(item.ID, item.StartDate.Value, item.Deadline.Value);
                }    

            }
            catch
            {  }
        }
        public void UpdateTimeAllNull()
        {
            try
            {
                DateTime hientai = DateTime.Now;
                var listall = db.CRMQuotationDetails.Where(x => x.Deadline > hientai).OrderBy(x => x.ID).ToList();
                foreach (var item in listall)
                {
                    UpdateTime(item.ID, null, null);
                }      
            }
            catch
            { }
        }
        public DateTime AddMinutesHC(DateTime ngay1, int phut)
        {
            if (ngay1 < ngay1.Date.AddHours(8)) { ngay1 = ngay1.Date.AddHours(8); }
            if (ngay1 > ngay1.Date.AddHours(16).AddMinutes(30) || ngay1.DayOfWeek.ToString() == "Sunday") { ngay1 = ngay1.Date.AddDays(1).AddHours(8); }
            if (ngay1.Date.AddHours(12) < ngay1 && ngay1 < ngay1.Date.AddHours(12).AddMinutes(30)) { ngay1 = ngay1.Date.AddHours(12).AddMinutes(30); }
            double tem1 = phut / 480;
            var ngayC = Math.Round(tem1);
            var phutC = phut % 480;
            DateTime ketqua = ngay1.AddDays(ngayC).AddMinutes(phutC);
            var phutA = ketqua.Minute;
            var gioA = ketqua.Hour;
            if ((gioA == 16 && phutA >= 30) || gioA > 16)
            {
                var gioB = gioA - 16;
                var phutB = 0;
                if (phutA > 30)
                { phutB = phutA - 30; }
                ketqua = ketqua.Date.AddDays(1).AddHours(8).AddHours(gioB).AddMinutes(phutB);
            }
            if (gioA >= 12)
            {
                ketqua = ketqua.AddMinutes(30);
            }
            int countngaycn = 0;
            for (var ngay = ngay1; ngay <= ketqua; ngay = ngay.AddDays(1))
            {
                if (ngay.DayOfWeek.ToString() == "Sunday") { countngaycn = countngaycn + 1; }
            }


            return ketqua.AddDays(countngaycn);
        }
        public bool UpdateTime(long id, DateTime? starttime, DateTime? deadline)
        {
            try
            {
                var cate = db.CRMQuotationDetails.Find(id);
                cate.StartDate = starttime;
                cate.Deadline = deadline;
                db.SaveChanges();
                return true;

            }
            catch
            {
                return false;
            }
        }
        public IEnumerable<CRM01> Report1(long idquo)
        {
            DateTime homnay = DateTime.Today;
            var model = (from a in db.CRMQuotationDetails
                         where a.Status == 1 && a.IDQuo==idquo &&( (a.CompletedDate!=null && a.CompletedDate> a.Deadline) || (a.CompletedDate == null && homnay > a.Deadline))
                         orderby a.ID descending
                         select new CRM01
                         {
                             Deadline = a.Deadline.Value,
                             FinishDate = a.CompletedDate,
                             FinishPlanDate = a.Deadline,
                             ID = a.IDQuo,
                             Name = a.OperName,
                             Owner = a.Owner,
                         });
            return model.ToList();
        }
    }
}
