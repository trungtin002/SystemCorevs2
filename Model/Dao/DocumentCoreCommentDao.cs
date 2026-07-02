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
    public class DocumentCoreCommentDao
    {
        DataAccess db = null;
        public DocumentCoreCommentDao()
        {
            db = new DataAccess();
        }
        public long Insert(DocumentCoreComment item)
        {
            try
            {
                var check = db.DocumentCoreComments.Where(x => x.IDDC == item.IDDC && x.IDDept == item.IDDept);
                if(check==null || check.Count()<1)
                {
                    db.DocumentCoreComments.Add(item);
                    db.SaveChanges();
                    return item.ID;
                }
                else { return 0; }
            }
            catch { return 0; }           
        }
        public long InsertPer(DocumentCoreComment item)
        {
            try
            {
                var check = db.DocumentCoreComments.Where(x => x.IDDC == item.IDDC && x.IDDept == 0 && x.Owner == item.Owner );
                if (check == null || check.Count() < 1)
                {
                    db.DocumentCoreComments.Add(item);
                    db.SaveChanges();
                    return item.ID;
                }
                else { return 0; }
            }
            catch { return 0; }
        }
        public bool DeleteComment(long id)
        {
            try
            {
                var temp = db.DocumentCoreComments.Find(id);
                db.DocumentCoreComments.Remove(temp);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateApprove(long id, bool yesno)
        {
            try
            {
                var temp = db.DocumentCoreComments.Find(id);
             
                if(!yesno && string.IsNullOrEmpty(temp.Comment)) return false;
                temp.Approve = yesno;
                temp.ModifyDate = DateTime.Now;            
                db.SaveChanges();
                if (!yesno)
                {
                    var doc = new DocumentCoreDao().ViewDetail(temp.IDDC);
                    new DocumentCoreDao().SendMailRejectTBPs(temp.IDDC, id);
                    var model = new PermissionDao().GetApprove("ApprovalDocumentCore2");
                    var TBP = new DocumentCoreDao().GetSep2(temp.IDDC);
                    model.Add(TBP.Username);
                    model.Add(doc.CreateBy);
                    
                    new DocumentCoreDao().NotificationReject(model, temp.IDDC);
                }
                var check = db.DocumentCoreComments.Any(x => x.IDDC == temp.IDDC && (x.Approve == false || x.Approve == null));
                if (!check)
                {
                    var model = new PermissionDao().GetApprove("ApprovalDocumentCore3");
                    new DocumentCoreDao().Notification(model, temp.IDDC);
                    new DocumentCoreDao().SendMailBOD(temp.IDDC);
                }
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool UpdateComment(long id, string com)
        {
            try
            {
                var temp = db.DocumentCoreComments.Find(id);
                temp.Comment = com;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public int CheckApprove(long docID)
        {
            var doc = db.DocumentCoreComments.Where(x => x.IDDC == docID).ToList();
            if (doc.Any(x => x.Approve == false)) return 1;
            else if (doc.Any(x => x.Approve == null)) return 2;
            else if (doc.Any(x => x.Approve == true)) return 3;
            return 0;
        }
        public Dictionary<long, int> CheckApproveBatch(IEnumerable<long> docIDs)
        {
            var comments = db.DocumentCoreComments.Where(x => docIDs.Contains(x.IDDC)).ToList();
            var result = new Dictionary<long, int>();
            foreach (var id in docIDs)
            {
                var docComments = comments.Where(x => x.IDDC == id).ToList();
                if (docComments.Any(x => x.Approve == false)) result[id] = 1;
                else if (docComments.Any(x => x.Approve == null)) result[id] = 2;
                else if (docComments.Any(x => x.Approve == true)) result[id] = 3;
                else result[id] = 0;
            }
            return result;
        }
        public DocumentCoreComment ViewDetail(long id)
        {
            return db.DocumentCoreComments.Find(id);
        }       
        public bool Delete(long id)
        {
            try
            {
                var cate = db.DocumentCoreComments.Where(x=>x.IDDC == id&& x.IDDept != 0).ToList();
                foreach(var c in cate)
                {
                    db.DocumentCoreComments.Remove(c);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool DeletePer(long id)
        {
            try
            {
                var cate = db.DocumentCoreComments.Where(x => x.IDDC == id && x.IDDept == 0).ToList();
                foreach (var c in cate)
                {
                    db.DocumentCoreComments.Remove(c);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public List<DocumentCoreCommentIndex> GetListComment()
        {
            return (from c in db.DocumentCoreComments
                         join d in db.DocumentCores
                            on c.IDDC equals d.ID
                         join g in db.PersonalGroups
                           on c.IDDept equals g.ID
                         join p in db.Personals 
                            on c.Owner equals p.ID
                         orderby c.ID descending
                         select new DocumentCoreCommentIndex
                         {
                             ID = c.ID,
                             Approve = c.Approve,
                             Comment = c.Comment,
                             IDDC = c.IDDC,
                             Owner = c.Owner,
                             IDDept = c.IDDept,
                             ModifyDate = c.ModifyDate,
                             DeptName = g.Name,
                             OwnerImg = p.Image,
                             Approve1 = d.Approve1,
                             Approve2 = d.Approve2,
                             Approve3 = d.Approve3,
                         }).ToList();
        }
        public List<DocumentCoreCommentIndex> ViewListPageP(long iddc)
        {

            return (from c in db.DocumentCoreComments
                    join d in db.DocumentCores
                       on c.IDDC equals d.ID
                    join p in db.Personals
                       on c.Owner equals p.ID
                    where c.IDDC == iddc && c.IDDept == 0
                    orderby c.ID descending
                    select new DocumentCoreCommentIndex
                    {
                        ID = c.ID,
                        Approve = c.Approve,
                        Comment = c.Comment,
                        IDDC = c.IDDC,
                        Owner = c.Owner,
                        IDDept = c.IDDept,
                        ModifyDate = c.ModifyDate,
                        OwnerImg = p.Image,
                        Approve1 = d.Approve1,
                        Approve2 = d.Approve2,
                        Approve3 = d.Approve3,
                    }).ToList();
        }
        public List<DocumentCoreCommentIndex> ViewListPage(long iddc)
        {

            return GetListComment().Where(x => x.IDDC == iddc).ToList();
        }
        public List<string> GetListOwner(long iddc)
        {
            try
            {
                return db.DocumentCoreComments.Where(x => x.IDDC == iddc).Select(x => x.Owner).ToList();
            }
            catch { return null; }
           
        }
        public List<long> GetListNotApprove(string owner)
        {
            try
            {
                return db.DocumentCoreComments.Where(x => x.Approve == null).Select(x => x.IDDC).Distinct().ToList();
            }
            catch { return null; }

        }
        public bool CheckAppOwner(string user, long iddc)
        {
            var model = db.DocumentCoreComments.FirstOrDefault(x => x.IDDC == iddc && x.Owner == user && x.Approve == null);
            if(model == null)
            {
                return false;
            }
            else
            {
                return true;
            }
            
        }

    }
}
