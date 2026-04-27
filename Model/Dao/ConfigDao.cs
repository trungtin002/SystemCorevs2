using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagedList;
using Model.View;
using Model.Code;

namespace Model.Dao
{
    public class ConfigDao
    {
        DataAccess db = null;
        public ConfigDao()
        {
            db = new DataAccess();
        }
        public string Insert(Config item)
        {
            db.Configs.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(Config item)
        {
            try
            {
                var cate = db.Configs.Find(item.ID);

                cate.Name = item.Name;
                cate.Description = item.Description;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public Config ViewDetail(string id)
        {
            return db.Configs.Find(id);
        }
        public string GetInfo(string id)
        {
            try
            {
                return db.Configs.Find(id).Description;
            }
            catch
            {
                return "";
            }
        }
        public bool GetStatus(string id)
        {
            try
            {
                return db.Configs.Find(id).Status;
            }
            catch
            {
                return false;
            }
        }

    }
}
