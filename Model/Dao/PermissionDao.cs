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
using iTextSharp.text;
using iTextSharp.text.pdf.codec;

namespace Model.Dao
{
    public class PermissionDao
    {
        DataAccess db = null;
        public PermissionDao()
        {
            db = new DataAccess();
        }
        public string Insert(Permission item)
        {
            db.Permissions.Add(item);
            db.SaveChanges();
            return item.ID;
        }
        public bool Update(Permission item)
        {
            try
            {
                var cate = db.Permissions.Find(item.ID);
                cate.ListUser = item.ListUser;
                cate.ListGroup = item.ListGroup;
                cate.Description = item.Description;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public Permission ViewDetail(string id)
        {
            return db.Permissions.Find(id);
        }
        public IEnumerable<BaseView5> ListAllPaging(string searchString, string user)
        {
            var model = (from a in db.Permissions
                         where a.Owner == user && a.Status == true
                         orderby a.ID descending
                         select new BaseView5
                         {
                             str1 = a.ID,
                             str2 = a.Name,
                             str3 = a.Description,
                         });

            if (!string.IsNullOrEmpty(searchString))
            {
                model = model.Where(x => x.str2.Contains(searchString) || x.str1.Contains(searchString) || x.str3.Contains(searchString));
            }

            return model.ToList();
        }
        //public bool CheckUser(string id, string user)
        //{
        //    try
        //    {
        //        var temp = db.Permissions.Find(id).ListUser.Contains(user);
        //        if ((temp == true) && (db.Permissions.Find(id).Status == true))
        //            return true;
        //        else
        //            return false;
        //    }
        //    catch { return false; }
        //}
        public bool CheckPermission(string idPermission, string username)
        {
            try
            {
                var ds = db.Permissions.Find(idPermission).ListUser;
                return new StringHelper().ContainsVN(ds, username);
            }
            catch
            {
                return false;
            }
        }
        public bool CheckPermissionGroup(string idPermission, string idgroup)
        {
            try
            {
                var ds = db.Permissions.Find(idPermission).ListGroup;
                return new StringHelper().ContainsVN(ds, idgroup);
            }
            catch
            {
                return false;
            }
        }
        public bool CheckPermissionPRO(string idPermission, string username)
        {
            try
            {
                bool result = false;
                var permis = new PermissionDao().ViewDetail(idPermission);
            
                if (permis != null && permis.Status == true)
                {
                    // Check direct user permission first
                    if (CheckPermission(idPermission, username))
                    { 
                        return true; 
                    }

                    string manv = "";
                    if (permis.Type == "U")
                    { 
                        var u = new UserDao().ViewDetail(username);
                        manv = u != null ? u.CodeID : "";
                    }
                    else 
                    { 
                        manv = username; 
                    }

                    if (!string.IsNullOrEmpty(manv))
                    {
                        var personal = new PersonalDao().ViewDetail(manv);
                        if (personal != null)
                        {
                            string idgroup = personal.GroupID.ToString();
                            if (CheckPermissionGroup(idPermission, idgroup))
                            { 
                                return true; 
                            }
                        }
                    }
                }
                return result;
            }
            catch
            {
                return false;
            }
        }
        public List<Dropdownlist2> GetListPermissionPRO(string idPermission)
        {
            List<Dropdownlist2> listkq = new List<Dropdownlist2>();
            try
            {
                var permis = new PermissionDao().ViewDetail(idPermission);
                if (permis != null && permis.Status == true)
                {
                    if (permis.Type == "U")
                    {
                        try
                        {
                            string[] strArrayU = permis.ListUser.Split(',');
                            foreach (var item in strArrayU)
                            {
                                var user = new UserDao().ViewDetail(item);
                                if (user != null)
                                {
                                    Dropdownlist2 drop = new Dropdownlist2() { ID = user.Username, Name = user.FullName };
                                    listkq.Add(drop);
                                }
                            }
                        }
                        catch { }
                        try
                        {
                            string[] strArrayG = permis.ListGroup.Split(',');
                            foreach (var item in strArrayG)
                            {
                                long idg = Convert.ToInt64(item);
                                var listper = new PersonalDao().ListInGroup(idg);
                                if (listper != null)
                                {
                                    foreach (var per in listper)
                                    {
                                        var user = new UserDao().ViewDetail2(per.ID);
                                        if (user != null)
                                        {
                                            Dropdownlist2 drop = new Dropdownlist2() { ID = user.Username, Name = user.FullName };
                                            listkq.Add(drop);
                                        }
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                    if (permis.Type == "P")
                    {
                        try
                        {
                            string[] strArrayU = permis.ListUser.Split(',');
                            foreach (var item in strArrayU)
                            {
                                var user = new PersonalDao().ViewDetail(item);
                                if (user != null)
                                {
                                    Dropdownlist2 drop = new Dropdownlist2() { ID = user.ID, Name = user.Name };
                                    listkq.Add(drop);
                                }
                            }
                        }
                        catch { }
                        try
                        {
                            string[] strArrayG = permis.ListGroup.Split(',');
                            foreach (var item in strArrayG)
                            {
                                long idg = Convert.ToInt64(item);
                                var listuser = new PersonalDao().ListInGroup(idg);
                                if (listuser != null)
                                { listkq.AddRange(listuser); }
                            }
                        }
                        catch { }
                    }
                }
                listkq = listkq.Distinct().ToList();
            }
            catch { }
            return listkq;
        }

        public IEnumerable<Permission> GetList(string user)
        {

            var model = db.Permissions.Where(x => x.Owner == user);
            return model.ToList();

        }
        public bool ChangeStatus(string id)
        {
            var item = db.Permissions.Find(id);
            item.Status = !item.Status;
            db.SaveChanges();
            return item.Status;
        }
        public string GetEmailApprove(string id)
        {
            var model = ViewDetail(id).ListUser;
            var listUser = (model ?? "")
                .Split(new[] {','}, StringSplitOptions.RemoveEmptyEntries)
                .Select(x=>x.Trim())
                .ToList();
            var email = new UserDao().GetEmailByUserName(listUser);
            return email;
        }
        public List<string> GetApprove(string id)
        {
            var model = ViewDetail(id).ListUser;
            var listUser = (model ?? "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            return listUser;
        }

    }
}
