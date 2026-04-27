using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;


namespace Model.Dao
{
    public class MenuIconDao
    {
        DataAccess db = null;
        public MenuIconDao()
        {
            db = new DataAccess();
        }
        public long Insert(MenuIcon item)
        {
            try
            {
                db.MenuIcons.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch
            { return -1; }
        }
        public bool Update(MenuIcon item)
        {
            try
            {
                var cate = db.MenuIcons.Find(item.ID);
                cate.Name = item.Name;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public bool Delete(long id)
        {
            try
            {
                var cate = db.MenuIcons.Find(id);
                db.MenuIcons.Remove(cate);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public MenuIcon ViewDetail(long id)
        {
            return db.MenuIcons.Find(id);
        }
        public List<MenuIcon> ListType(string type2)
        {
            return db.MenuIcons.Where(x=>x.Type2==type2 && x.Status==true).ToList();
        }
        public List<MenuIcon> ListDefault()
        {
            return db.MenuIcons.Where(x => x.Type == "Default" && x.Status == true).ToList();
        }
        public List<MenuIcon> ListDefault(string group)
        {
            return db.MenuIcons.Where(x => x.Type == "Default" && x.Group == group && x.Status == true).ToList();
        }
        public bool CheckType(string type2)
        {
            try
            {
                var dem = db.MenuIcons.Where(x => x.Type2 == type2 && x.Status == true).Count();
                if (dem > 0)
                { return true; }
                else { return false; }
                        
            }
            catch { return false; }
        }

        public bool GetStatus(string id)
        {
            try
            {
                return db.MenuIcons.Find(id).Status;
            }
            catch
            {
                return false;
            }
        }

    }
}
