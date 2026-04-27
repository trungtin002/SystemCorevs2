using Model.EF;
using Model.View;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;


namespace Model.Dao
{
    public class ProjectProductDao
    {
        DataAccess db = null;
        public ProjectProductDao()
        {
            db = new DataAccess();
        }
        public bool Insert(string idpro,string iditem)
        {
            try
            {
                var temp = db.ProjectProducts.Where(x => x.IDPro == idpro && x.IDItem == iditem);
                if (temp == null || temp.Count() == 0)
                {
                    db.ProjectProducts.Add(new ProjectProduct() { IDItem=iditem,IDPro=idpro});
                    db.SaveChanges();
                    try { new ItemDao().UpdateLinkProjecttoItem(idpro.ToString(), iditem); } catch { }
                    return true;
                }
                else { return false; }
            }
            catch
            {return false;}           
        }
        public string UpdateLinkItemtoProject(string idpro, string iditem)
        {
            string thongbao = "";
            try
            {               
                var pro = db.Projects.FirstOrDefault(x=>x.Code==idpro);
                if(pro == null)
                {
                    thongbao = "error Dự án không tồn tại";
                }
                else
                {
                    var temp = db.ProjectProducts.Where(x => x.IDPro == idpro && x.IDItem == iditem);
                    if (temp == null || temp.Count() == 0)
                    {
                        db.ProjectProducts.Add(new ProjectProduct() { IDItem = iditem, IDPro = idpro });
                        db.SaveChanges();
                        thongbao = "Thành công thêm sản phẩm vào dự án";
                    }
                    else {                       
                        thongbao = "Sản phẩm đã được thêm vào dự án"; 
                    }
                    try { new ItemDao().UpdateLinkProjecttoItem(idpro.ToString(), iditem); } catch { }
                }

              
            }
            catch
            { return thongbao="error"; }
            return thongbao;
        }

        public bool DeleteProject(string idpro)
        {
            try
            {
                db.ProjectProducts.RemoveRange(db.ProjectProducts.Where(x => x.IDPro == idpro));
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool DeleteItem(string idpro,string iditem)
        {
            try
            {
                db.ProjectProducts.RemoveRange(db.ProjectProducts.Where(x => x.IDPro == idpro&& x.IDItem==iditem));
                db.SaveChanges();
                try { new ItemDao().UpdateLinkProjecttoItem("", iditem); } catch { }
                return true;
            }
            catch
            {
                return false;
            }
        }        
        public List<ProjectProduct> ListItem(string idpro)
        {
            return db.ProjectProducts.Where(x => x.IDPro == idpro).ToList();
        }
        public List<ProductView2> GetBaseInfo(string idpro)
        {
            var model = (from a in db.ProjectProducts
                         join i in db.Items
                         on a.IDItem equals i.ID
                         join g in db.ItemGroups
                         on i.Type2 equals g.ID
                         where a.IDPro==idpro
                         select new ProductView2
                         {
                             ID = i.ID,
                             Group = g.Name,
                             Name = i.Name,
                             Img = i.Img,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> GetDropdownlistAll()
        {
            var model = (from a in db.ProjectProducts
                         join i in db.Items
                         on a.IDItem equals i.ID
                         join p in db.Projects
                         on a.IDPro equals p.Code
                         where p.Status == 0 && (a.IDPro !=null && a.IDPro.Length>0)
                         orderby a.IDPro
                         select new Dropdownlist2
                         {
                             ID = i.ID,                            
                             Name = i.Name,                    
                         });
            return model.ToList();
        }
        //public List<Dropdownlist2> GetDropdownlistAll(long idpro)
        //{
        //    var model = (from a in db.ProjectProducts
        //                 join i in db.Items
        //                 on a.IDItem equals i.ID
        //                 join p in db.Projects
        //                 on a.IDPro equals p.Code
        //                 where p.Status==0 && a.IDPro== idpro 
        //                 orderby a.IDPro
        //                 select new Dropdownlist2
        //                 {
        //                     ID = i.ID,
        //                     Name = i.Name,
        //                 });
        //    return model.ToList();
        //}




    }
}
