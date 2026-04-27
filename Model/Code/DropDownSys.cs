using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Model.View;
using System.Configuration;
using Model.EF;


namespace Model.Code
{
    public class DropDownSys
    {
        DataAccess db = null;
		public DropDownSys()
		{
			db = new DataAccess();
		}
        public List<Dropdownlist2> Factory()
        {
            var model = (from a in db.DDS_Factorys
                         where a.Status==true
                         orderby a.ID
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }

        public List<Dropdownlist2> Vendor()
        {
            var model = (from a in db.Vendors
                         orderby a.ID descending
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> Customer()
        {
            var model = (from a in db.Customers
                         orderby a.ID descending
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> Item()
        {
            var model = (from a in db.Items
                         orderby a.CreateDate descending
                         select new Dropdownlist2
                         {
                             ID = a.ID,
                             Name = a.Name,
                         });
            return model.ToList();
        }
        public List<Dropdownlist2> User()
        {
            var model = (from a in db.Users
                         join b in db.Personals
                         on a.CodeID equals b.ID
                         where b.Status == true
                         orderby a.FullName 
                         select new Dropdownlist2
                         {
                             ID = a.Username,
                             Name = a.FullName+": "+a.CodeID,
                         });
            return model.ToList();
        }
        public List<Dropdownlist1> DDSDMS()
        {
            var model = (from a in db.DDS_DMSs
                         orderby a.Name descending
                         select new Dropdownlist1
                         {
                             ID = a.ID,
                             Name = a.Name +": "+ a.Factory,
                         });
            return model.ToList();
        }
    }
}
