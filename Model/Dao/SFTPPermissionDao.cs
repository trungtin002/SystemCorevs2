
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Model.EF;
using Model.View;


namespace Model.Dao
{
    public class SFTPPermissionDao
    {
        DataAccess db = null;
        public SFTPPermissionDao()
        {
            db = new DataAccess();
        }

        public long Insert(SFTPPermission item)
        {
            var check = db.SFTPPermissions.Where(x => x.IDLink == item.IDLink && x.Username == item.Username&& x.Status==1).FirstOrDefault();
            if (check == null)
            {
                db.SFTPPermissions.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            else { return -1; }
        }
        public string GetTypePer(long id, string user)
        {
            try
            {
                return db.SFTPPermissions.Where(x => x.IDLink == id && x.Username == user && x.Status == 1).FirstOrDefault().Type;
            }
            catch { return null; }
        }
        public long Update(SFTPPermission item)
        {
            var temp = db.SFTPPermissions.Where(x=>x.IDLink == item.IDLink && x.Username == item.Username).FirstOrDefault();
            temp.Type = item.Type;
            db.SaveChanges();
            return temp.ID;
        }

        public List<Model.View.BaseUserPermission1> GetList(long id)
        {          
            var model = (from a in db.SFTPPermissions
                         join b in db.Users
                           on a.Username equals b.Username
                         where a.IDLink == id && a.Status == 1
                         orderby a.Username 
                         select new BaseUserPermission1
                         {
                              ID=a.ID,
                              UserName = a.Username,
                              FullName=b.FullName,
                              Access=a.Type,
                         });
            return model.ToList();
        }
        public bool Delete(long ID)
        {
            try
            {
                var temp = db.SFTPPermissions.Find(ID);
                temp.Status = 0;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        
    }
}
