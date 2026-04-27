using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Model.Dao
{
    public class BOSContentDao
    {
        DataAccess db = null;
        public BOSContentDao()
        {
            db = new DataAccess();
        }
        public List<BOSContent> ListAll(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return db.BOSContents.ToList();
            }
            else
            {
                return db.BOSContents.Where(x => x.Type.Contains(searchString) || x.Description.Contains(searchString)).ToList();
            }
        }
        public BOSContent ViewDetail(long ID)
        {
            return db.BOSContents.Find(ID);
        }
        public List<string> GetKeyContent()
        {
            return db.BOSContents.Select(x => x.Type).Distinct().ToList();
        }
        public List<BOSContent> GetContentByType(string type)
        {
            return db.BOSContents.Where(x => x.Type == type).ToList();
        }
        public List<BOSContent> ListGrant(string bos, int deptID, string facID)
        {
            var model = db.BOSContents.Where(x => x.Type == bos && x.Factory == facID).ToList();
            var model1 = new List<BOSContent> { };
            foreach (var item in model)
            {
                if (!string.IsNullOrEmpty(item.ListDept))
                {
                    var ListDept = item.ListDept.Split(',').ToList();
                    foreach (var dept in ListDept)
                    {
                        if (dept == deptID.ToString())
                        {
                            model1.Add(item);
                        }
                    }
                }
                else
                {
                    model1.Add(item);
                }
            }
            return model1;
        }
        public long Insert(BOSContent content)
        {
            db.BOSContents.Add(content);
            db.SaveChanges();
            return content.ID;
        }
        public bool Update(BOSContent content)
        {
            try
            {
                var cate = ViewDetail(content.ID);
                if (!string.IsNullOrEmpty(content.ListDept))
                {
                    var ListDeptNew = content.ListDept.Split(',').ToList();
                    if (!string.IsNullOrEmpty(cate.ListDept))
                    {
                        var ListDeptOld = cate.ListDept.Split(',').ToList();
                        foreach (var item in ListDeptNew)
                        {
                            if (!ListDeptOld.Contains(item))
                            {
                                ListDeptOld.Add(item);
                            }
                        }
                        cate.ListDept = string.Join(",", ListDeptOld.ToArray());
                    }
                    else
                    {
                        cate.ListDept = content.ListDept;
                    }
                }
                cate.EditBy = content.EditBy;
                cate.EditDate = content.EditDate;
                cate.Description = content.Description;
                cate.Type = content.Type;
                cate.Factory = content.Factory;
                cate.Status = content.Status;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool DelDept(long IDContent, string ID)
        {
            try
            {
                var cate = db.BOSContents.Find(IDContent);
                var ListDept = cate.ListDept.Split(',').ToList();
                foreach (var item in ListDept)
                {
                    if (item == ID)
                    {
                        ListDept.Remove(item);
                        break;
                    }
                }
                cate.ListDept = string.Join(",", ListDept.ToArray());
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
