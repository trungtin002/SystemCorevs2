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
    public class CategoryDocumentDao
    {
        DataAccess db = null;
        public CategoryDocumentDao()
        {
            db = new DataAccess();
        }
        public long Insert(CategoryDocument item)
        {
            db.CategoryDocuments.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public CategoryDocument ViewDetail(long id)
        {
            return db.CategoryDocuments.Find(id);
        }
        public List<CategoryDocument> ListAll()
        {
            return db.CategoryDocuments.ToList();
        }
        public List<CategoryDocument> ListAll(string user)
        {
            return db.CategoryDocuments.Where(x=>x.Owner.Contains(user)).ToList();
        }
        public bool CheckOwner(string user)
        {
            try
            {
                var temp = db.CategoryDocuments.Where(x => x.Owner.Contains(user)).ToList();
                if(temp.Count>0)
                {return true;}
                else
                {return false;}

            }
            catch
            {
                return false;
            }
        }
        public bool CheckOwner(string user, long id)
        {
            try
            {
                var temp = db.CategoryDocuments.Where(x => x.Owner.Contains(user) && x.ID==id).ToList();
                if (temp.Count > 0)
                { return true; }
                else
                { return false; }

            }
            catch 
            {
                return false;
            }
        }

    }
}
