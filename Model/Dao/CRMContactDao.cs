using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using PagedList;

namespace Model.Dao
{
    public class CRMContactDao
    {
        DataAccess db = null;
        public CRMContactDao()
        {
            db = new DataAccess();
        }
        public CRMContact ViewDetail(long id)
        {
            return db.CRMContacts.Find(id);
        }
        public List<CRMContact> ListAll()
        {
            return db.CRMContacts.ToList();
        }

        public long Insert(CRMContact entity, string user)
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            db.CRMContacts.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public bool Update(CRMContact en)
        {
            try
            {
                var item = db.CRMContacts.Find(en.ID);
                item.Email = en.Email;
                item.Name = en.Name;
                item.Phone = en.Phone;
                item.IDCus = en.IDCus;
                item.IDPIC = en.IDPIC;
                item.Function = en.Function;
                item.Interest = en.Interest;
                item.Birthday = en.Birthday;
                item.Note = en.Note;
                item.Image = en.Image;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
       
        public IEnumerable<Contact01> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = (from a in db.CRMContacts
                         join b in db.CRMCustomers
                             on a.IDCus equals b.ID
                         orderby a.ID descending
                         select new Contact01
                         {
                             ID = a.ID,
                             Name = a.Name,
                             Email = a.Email,
                             Phone = a.Phone,
                             Function=a.Function,
                             CusName=b.Name,
                             IDPIC=a.IDPIC,
                             Image=a.Image,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.CusName.Contains(searchString) || x.IDPIC.Contains(searchString));
            }

            return model.ToPagedList(page, pageSize);
        }
        public IEnumerable<Contact01> ListforCus(long idCus)
        {
            var model = (from a in db.CRMContacts
                         where a.IDCus==idCus
                         orderby a.ID descending
                         select new Contact01
                         {
                             ID = a.ID,
                             Name = a.Name,
                             Email = a.Email,
                             Phone = a.Phone,
                             Function = a.Function,
                             CusName = a.IDCus.ToString(),
                             IDPIC = a.IDPIC,
                             Image = a.Image,
                         });

            return model.ToList();
        }
        public IEnumerable<Dropdownlist1> ListDropdownlist()
        {
            var model = (from a in db.CRMContacts
                         join b in db.CRMCustomers
                             on a.IDCus equals b.ID
                         orderby a.ID descending
                         select new Dropdownlist1
                         {
                             ID = a.ID,
                             Name = a.Name +"-"+ a.Function+"-"+b.Name,                            
                         });
         
            return model.ToList();
        }
        
    }
}
