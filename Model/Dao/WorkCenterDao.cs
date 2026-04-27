using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using Model.Code;



namespace Model.Dao
{
    public class WorkCenterDao
    {
        DataAccess db = null;
        public WorkCenterDao()
        {
            db = new DataAccess();
        }

        public WorkCenter ViewDetail(string id)
        {
            return db.WorkCenters.Find(id);
        }
        public bool Update(WorkCenter item)
        {
            try
            {
                var cate = db.WorkCenters.Find(item.ID);
                cate.Planner = item.Planner;
                cate.POSperID = item.POSperID;
                cate.POSperID2 = item.POSperID2;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        //public List<StringView5> ListAllPaging(string searchString, string user)
        //{
        //    var model = (from a in db.WorkCenters
        //                 where a.Status == true
        //                 orderby a.ID descending
        //                 select new StringView5
        //                 {
        //                     str1 = a.ID,
        //                     str2 = a.Name,
        //                     str3 = a.GroupID + " - " + a.GroupName,
        //                     str4 = a.POSperID,
        //                     str5 = a.Planner,
        //                 });

        //    if (!string.IsNullOrEmpty(searchString))
        //    {
        //        model = model.Where(x => x.str1.Contains(searchString) || x.str2.Contains(searchString) || x.str3.Contains(searchString) || x.str4.Contains(searchString) || x.str5.Contains(searchString));
        //    }

        //    return model.ToList();
        //}
        public List<WorkCenter> ListAll()
        {
            return db.WorkCenters.ToList();
        }
        public List<WorkCenter> ListAllType(string type)
        {
            return db.WorkCenters.Where(x => x.GroupID.Contains(type)).ToList();
        }
        public List<WorkCenter> ListPerson(string user)
        {
            return db.WorkCenters.Where(x => x.Person.Contains(user)).ToList();
        }
        public List<WorkCenter> ListViewer(string user)
        {
            return db.WorkCenters.Where(x => x.Viewer.Contains(user)).ToList();
        }
        public List<WorkCenter> ListPlanner(string user)
        {
            return db.WorkCenters.Where(x => x.Planner.Contains(user)).ToList();
        }
        public List<Dropdownlist2> ListGroup()
        {
            var model = (from a in db.WorkCenters
                         where a.Status == true
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.GroupID,
                             Name = a.GroupName,
                         });
            return model.Distinct().ToList();
        }
        public List<WorkCenter> ListOwner(string user)
        {
            return db.WorkCenters.Where(x => x.Owner.Contains(user)).ToList();
        }
        public bool CheckPlaner(string id, string user)
        {
            try
            {
                return db.WorkCenters.Find(id).Planner.Contains(user);
            }
            catch
            {
                return false;
            }

        }
        public bool CheckOwner(string id, string user)
        {
            try
            {
                var dsper = db.WorkCenters.Find(id).Owner;
                return new StringHelper().ContainsVN(dsper, user);
            }
            catch
            {
                return false;
            }
        }
        public bool CheckPerson(string id, string user)
        {
            try
            {
                var dsper = db.WorkCenters.Find(id).Person;
                return new StringHelper().ContainsVN(dsper, user);
            }
            catch
            {
                return false;
            }

        }
        public string ListIDwithGroup(string idgroup)
        {
            try
            {
                var dsid = db.WorkCenters.Where(x => x.GroupID == idgroup).Select(x => x.ID);
                return string.Join(",", dsid);
            }
            catch
            {
                return "";
            }

        }
    }
}
