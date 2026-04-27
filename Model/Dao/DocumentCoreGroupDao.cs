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
    public class DocumentCoreGroupDao
    {
        DataAccess db = null;
        public DocumentCoreGroupDao()
        {
            db = new DataAccess();
        }
        public DocumentCoreGroup ViewDetail(long id)
        {
            return db.DocumentCoreGroups.Find(id);
        }
        public bool EditGroup(DocumentCoreGroup item,long id)
        {
            var model = ViewDetail(id);
            if (item.VT != null) 
            {
                model.VT = item.VT;
            }
            if (item.VD != null)
            {
                model.VD = item.VD;
            }
            model.Permission1 = item.Permission1;
            model.Permission2 = item.Permission2;
            model.Permission3 = item.Permission3;   
            model.ViewAll = item.ViewAll;
            db.SaveChanges();
            return true;
        }
        public List<DocumentCoreGroup> ViewAllId(List<string> ids) 
        {
            return db.DocumentCoreGroups.Where(x=> ids.Contains(x.ID.ToString())).ToList();
        }
        public List<DocumentCoreGroup> ListAll()
        {

            return db.DocumentCoreGroups.ToList();
        }

    }
}
