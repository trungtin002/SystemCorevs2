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
    public class ProjectFileDao
    {
        DataAccess db = null;
        public ProjectFileDao()
        {
            db = new DataAccess();
        }
        public long Insert(ProjectFile item)
        {
            db.ProjectFiles.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(ProjectFile entity)
        {
            try
            {
                var temp = db.ProjectFiles.Find(entity.ID);
                temp.Name = entity.Name;
                temp.ApplyDate = entity.ApplyDate;
                temp.FileName = entity.FileName;
                temp.IDPro = entity.IDPro;
                temp.Note = entity.Note;
                temp.Status = entity.Status;
                temp.Type = entity.Type;
                temp.Version = entity.Version;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public ProjectFile ViewDetail(long id)
        {
            return db.ProjectFiles.Find(id);
        }
        public IEnumerable<Dropdownlist2> ListAll()
        {
            var model = (from a in db.ProjectFiles                        
                         where a.Status == 0
                         orderby a.ID descending
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),                             
                             Name = a.Name,
                         });
            return model.ToList();
        }

        public IEnumerable<ProjectFile1> ViewListPage(string searchString, int page, int pageSize)
        {

            var model = (from a in db.ProjectFiles
                         join b in db.Projects
                             on a.IDPro equals b.ID
                         orderby a.ID descending
                         select new ProjectFile1
                         {
                             ID = a.ID,
                             ApplyDate=a.ApplyDate,
                             CreateBy=a.CreateBy,
                             FileName=a.FileName,
                             IDPro=a.IDPro,
                             Name=a.Name,
                             ProjectName=b.Name,
                             Status=a.Status,
                             Type=a.Type,
                             Verion=a.Version,
                             Customer=b.Customer,

                         });
            if (!string.IsNullOrEmpty(searchString))
            {                
                model = model.Where(x => x.Name.Contains(searchString) || x.ProjectName.Contains(searchString) || x.CreateBy.Contains(searchString));
            }
            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<ProjectFile1> ListinProject(long idpro)
        {

            var model = (from a in db.ProjectFiles
                         join b in db.Projects
                             on a.IDPro equals b.ID
                        where b.ID == idpro
                         orderby a.ID descending
                         select new ProjectFile1
                         {
                             ID = a.ID,
                             ApplyDate = a.ApplyDate,
                             CreateBy = a.CreateBy,
                             FileName = a.FileName,
                             IDPro = a.IDPro,
                             Name = a.Name,
                             ProjectName = b.Name,
                             Status = a.Status,
                             Type = a.Type,
                             Verion = a.Version,
                             Customer = b.Customer,
                         });

            return model.ToList();
        }
        

       
    }
}
