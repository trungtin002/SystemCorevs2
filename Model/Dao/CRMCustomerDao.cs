using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;
using PagedList;

namespace Model.Dao
{
    public class CRMCustomerDao
    {
        DataAccess db = null;
        public CRMCustomerDao()
        {
            db = new DataAccess();
        }
        public CRMCustomer ViewDetail(long id)
        {
            return db.CRMCustomers.Find(id);
        }
        public string GetName(string id)
        {
            try
            {
                return db.CRMCustomers.Find(id).Name;
            }
            catch
            {
                return null;
            }
        }
        public string GetShortName(long id)
        {
            try
            {
                return db.CRMCustomers.Find(id).FullName;
            }
            catch
            {
                return "N/A";
            }
        }
        public long Insert(CRMCustomer entity, string user)
        {
            entity.CreateDate = DateTime.Now;
            entity.CreateBy = user;
            db.CRMCustomers.Add(entity);
            db.SaveChanges();
            return entity.ID;
        }
        public bool Update(CRMCustomer en)
        {
            try
            {
                var item = db.CRMCustomers.Find(en.ID);
                item.Name = en.Name;
                item.Address = en.Address;
                item.CodeERP = en.CodeERP;
                item.Email = en.Email;
                item.FullName = en.FullName;
                item.Logo = en.Logo;
                item.TaxCode = en.TaxCode;
            
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public IEnumerable<Customer01> ListAllPaging(string searchString, int page, int pageSize)
        {
            var model = (from a in db.CRMCustomers
                         orderby a.ID descending
                         select new Customer01
                         {
                             ID = a.ID,
                             Name = a.Name,
                             CodeERP=a.CodeERP,
                             FullName=a.FullName,
                             Logo=a.Logo,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.Name.Contains(searchString) || x.FullName.Contains(searchString) || x.CodeERP.Contains(searchString) );
            }
            return model.ToPagedList(page, pageSize);
        }
        public List<Dropdownlist1> ListAll()
        {
            var model = (from a in db.CRMCustomers
                         orderby a.Name
                         select new Dropdownlist1
                         {
                             ID = a.ID,
                             Name = a.Name + "-" +a.CodeERP,
                         });

            return model.ToList();
        }
        public List<Dropdownlist1> ListAllFullName()
        {
            var model = (from a in db.CRMCustomers
                         orderby a.Name
                         select new Dropdownlist1
                         {
                             ID = a.ID,
                             Name = a.FullName + "-" + a.CodeERP,
                         });

            return model.ToList();
        }
        public List<Dropdownlist2> ListCombobox()
        {
            var model = (from a in db.CRMCustomers
                         orderby a.Name
                         select new Dropdownlist2
                         {
                             ID = a.ID.ToString(),
                             Name = a.Name + "-" + a.CodeERP,
                         });

            return model.ToList();
        }


    }
}
