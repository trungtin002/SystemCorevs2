using Model.EF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Model.View;

namespace Model.Dao
{
    public class ProjectMemberDao
    {
        DataAccess db = null;
        public ProjectMemberDao()
        {
            db = new DataAccess();
        }
        public bool Insert(ProjectMember item)
        {
            try
            {
                db.ProjectMembers.Add(item);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
           
        }

        public bool Delete(long id)
        {
            try
            {
                db.ProjectMembers.RemoveRange(db.ProjectMembers.Where(x => x.IDPro == id));
                db.SaveChanges();
                return true;
            }
            catch 
            {
                return false;
            }

        }
        public bool Delete(long id, string user)
        {
            try
            {
                db.ProjectMembers.RemoveRange(db.ProjectMembers.Where(x => x.IDPro == id && x.IDUse == user));
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateStatus(long id, string user,bool kq)
        {
            try
            {
                var mem = db.ProjectMembers.Find(id, user);
                mem.Write = kq;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ChangeStatus(long id, string user)
        {
            var mem = db.ProjectMembers.Find(id,user);
            mem.Write = !mem.Write;
            db.SaveChanges();
            return mem.Write;
        }
        public bool CheckStatus(long id, string user)
        {
            try
            {
                var mem = db.ProjectMembers.Find(id, user);
                return mem.Write;
            }
            catch
            {
                return false;
            }
        }
        public bool IsMember(long id, string user)
        {
            try
            {
                var mem = db.ProjectMembers.Find(id, user);
                return mem != null;
            }
            catch
            {
                return false;
            }
        }
        public List<ProjectMember> ListID(long id)
        {
            return db.ProjectMembers.Where(x => x.IDPro == id).ToList();
        }
        public List<Dropdownlist3> ListMemberI(long id)
        {
            var model = (from a in db.ProjectMembers
                         join b in db.Users
                             on a.IDUse equals b.Username
                         join c in db.Personals
                         on b.CodeID equals c.ID
                         where a.IDPro == id
                         select new Dropdownlist3
                         {
                             Name = b.FullName,
                             Image=c.Image,
                         });

            return model.ToList();
        }
        public List<ProjectMemberInfo> ProjectMemberInfo(long id)
        {
            var model = (from a in db.ProjectMembers
                         join b in db.Users
                             on a.IDUse equals b.Username
                         join c in db.Personals
                         on b.CodeID equals c.ID
                         join g in db.PersonalGroups
                        on c.GroupID equals g.ID
                         where a.IDPro == id
                         select new ProjectMemberInfo
                         {
                             IDPro = a.IDPro,
                             PerID=b.CodeID,
                             PerName=c.Name,
                             Username=a.IDUse,
                             Write=a.Write,
                             PerGroup=g.Name,
                         });

            return model.ToList();
        }
        public List<ProjectMember> ListMyProject(string user)
        {
            return db.ProjectMembers.Where(x => x.IDUse==user).Distinct().ToList();
        }
        public List<listName> ListName(long id)
        {
            var model = (from a in db.ProjectMembers
                         join b in db.Users
                             on a.IDUse equals b.Username
                         where a.IDPro == id
                         select new listName
                         {
                             Name = b.FullName,
                         });

            return model.ToList();
        }
        public List<Personal8> ListMember(long idpro)
        {
            var model = (from m in db.ProjectMembers
                         join u in db.Users
                             on m.IDUse equals u.Username
                         join p in db.Personals
                         on u.CodeID equals p.ID
                         where m.IDPro== idpro
                         orderby u.Username
                         select new Personal8
                         {
                             FullName = p.Name,
                             GroupID = p.GroupID,
                             GroupName = p.Name,
                             UserID = p.ID,
                             UserName = u.Username,
                             Image = p.Image,
                             value1 = 0,
                             value2 = 0,
                             value3 = 0,
                             value4 = 0,
                             value5 = 0,
                             value6 = 0,
                         });
            return model.ToList();
        }



    }
}
