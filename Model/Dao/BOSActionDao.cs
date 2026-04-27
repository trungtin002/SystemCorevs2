using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Model.Dao
{
    public class BOSActionDao
    {
        DataAccess db = null;
        public BOSActionDao()
        {
            db = new DataAccess();
        }
        public List<BOSReportContent> ReportContent(string FacID, int DepID, DateTime startDate, DateTime endDate)
        {
            var ListTypeContent = new BOSContentDao().GetKeyContent();
            var temp = db.BOSActions.Where(x => x.Date >= startDate && x.Date <= endDate);
            if (DepID != 0)
            {
                temp = temp.Where(x => x.DeptID == DepID);
            }
            if (!string.IsNullOrEmpty(FacID))
            {
                temp = temp.Where(x => x.FacID == FacID);
            }
            var model = new List<BOSReportContent> { };
            foreach (var BOS in ListTypeContent)
            {
                var itemC = new BOSReportContent { BOS = BOS };
                foreach (var item in new BOSContentDao().GetContentByType(BOS))
                {
                    try
                    {
                        itemC.OK += temp.Where(x => x.ContentID == item.ID).Sum(y => y.PointOK);
                        itemC.NG += temp.Where(x => x.ContentID == item.ID).Sum(y => y.PointNG);
                    }
                    catch { }
                }
                model.Add(itemC);
            }
            return model;
        }
        public IEnumerable<BOSAction1> ListByIDBOS(long ID)
        {
            var listAction = db.BOSActions.Where(x => x.BOSID == ID);
            var BOS = db.BOSs.Find(ID);
            var model = new List<BOSAction1> { };
            foreach (var action in listAction)
            {
                var item = new BOSAction1
                {
                    BOSID = action.BOSID,
                    ContentID = action.ContentID,
                    CreateBy = action.CreateBy,
                    Date = action.Date,
                    DeptID = action.DeptID,
                    FacID = action.FacID,
                    ID = action.ID,
                    Mobile = action.Mobile,
                    Note = action.Note,
                    PerID = action.PerID,
                    PointNG = action.PointNG,
                    PointOK = action.PointOK
                };
                var ContentCheck = new BOSContentDao().ViewDetail(item.ContentID);
                item.ContentName = ContentCheck.Description;
                item.TypeName = ContentCheck.Type;
                item.DeptName = new BOSDeptDao().ViewDetail(item.DeptID).Name;
                item.CheckBOS = (BOS.ContentID == ContentCheck.Type) ? true : false;
                item.CheckDept = (BOS.DeptID == item.DeptID) ? true : false;
                item.Late = (BOS.Deadline > BOS.ActionDate) ? true : false;
                model.Add(item);
            }
            return model;
        }
        public List<BOSAction> GetListGradedByDept(int DeptID, string FacID, DateTime startDate, DateTime endDate) //Bộ phận bị chấm
        {
            var model = db.BOSActions.Where(x => x.DeptID == DeptID && x.Date >= startDate && x.Date <= endDate);

            if (!string.IsNullOrEmpty(FacID))
            {
                model = model.Where(x => x.FacID == FacID);
            }
            return model.ToList();
        }
        public List<BOSAction> GetListGradedByEmp(string EmpID, string FacID, DateTime startDate, DateTime endDate) // nhân viên đi chấm
        {
            var model = db.BOSActions.Where(x => x.PerID == EmpID && x.Date >= startDate && x.Date <= endDate);
            if (!string.IsNullOrEmpty(FacID))
            {
                model = model.Where(x => x.FacID == FacID);
            }
            return model.ToList();
        }
        public long Insert(BOSAction item)
        {
            db.BOSActions.Add(item);
            db.SaveChanges();
            return item.ID;
        }
    }
}
