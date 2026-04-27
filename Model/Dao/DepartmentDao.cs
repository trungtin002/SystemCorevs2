using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;


namespace Model.Dao
{
    public class DepartmentDao
    {
        DataAccess db = null;
        public DepartmentDao()
        {
            db = new DataAccess();
        }

        public List<Department> ListAll()
        {
            return db.Departments.ToList();
        }
        //public Department ViewDetail(long id)
        //{
        //    return db.Departments.Find(id);
        //}
    }
}
