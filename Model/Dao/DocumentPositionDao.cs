using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.View;


namespace Model.Dao
{
    public class DocumentPositionDao
    {
        DataAccess db = null;
        public DocumentPositionDao()
        {
            db = new DataAccess();
        }

        public List<DocumentPosition> ListAll()
        {
            return db.DocumentPositions.ToList();
        }
        public List<DocumentPosition> ListPosID(long docid)
        {
            return db.DocumentPositions.Where(x => x.DocID == docid).ToList();
        }
        public List<DocumentPosition> ListDocID(long posid)
        {
            return db.DocumentPositions.Where(x => x.PosID == posid).ToList();
        }
        public DocumentPosition ViewDetail(long docid, string posid)
        {
            return db.DocumentPositions.Find(docid, posid);
        }
        public IEnumerable<DocumentPosition1> ListNameAll(long docid)        {
            var model = (from a in db.Positions
                         orderby a.Name
                         select new DocumentPosition1
                         {
                             DocID= docid,
                             PosID=a.ID,
                             PosName=a.Name,
                             Status1=false,
                         });
           
            return model.ToList();
        }
        public bool GetStatus1(long docid, long posid)
        {
            try
            {
                var temp=db.DocumentPositions.Find(docid, posid).Status1;
                return temp;
            }
            catch (Exception)
            {
                return false;
            } 
           
        }
        public DateTime? GetTime(long docid, string perid)
        {
            try
            {
                return db.DocumentPositions.Find(docid, perid).ModifyDate;
            }
            catch (Exception)
            {
                return null;
            }

        }
        public bool Insert(DocumentPosition item)
        {
            try
            {
                item.Status1 = true;
                item.ModifyDate = DateTime.Now;
                db.DocumentPositions.Add(item);
                db.SaveChanges();
                return true;
            }
            catch(Exception)
            {
                return false;
            }            
        }
        public bool Insert2(DocumentPosition item)
        {
            try
            {
                item.ModifyDate = DateTime.Now;
                db.DocumentPositions.Add(item);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool ChangeStatus(long docid, long posid)
        {
            try
            {
                var cate = db.DocumentPositions.Find(docid, posid);
                cate.Status1 = !cate.Status1;
                cate.ModifyDate = DateTime.Now;
                db.SaveChanges();
                return cate.Status1;
            }
            catch (Exception)
            {
                var temp= new DocumentPosition();
                temp.DocID=docid;
                temp.PosID = posid;
                return Insert(temp);
            }

        }
        public void ChangeAllStatus(long docid, bool st)
        {
            var pos = db.Positions.ToList();
            st = !st;
            foreach (var item in pos)
            {
                try
                {
                    var cate = db.DocumentPositions.Find(docid, item.ID);
                    cate.Status1 = st;
                    cate.ModifyDate = DateTime.Now;
                    db.SaveChanges();
                    
                }
                catch (Exception)
                {
                    var temp = new DocumentPosition();
                    temp.Status1 = st;
                    temp.DocID = docid;
                    temp.PosID = item.ID;
                    Insert2(temp);
                }
            }

        }
        public bool CheckAllStatus(long docid)
        {
            var pos = db.Positions.ToList();
            bool st = true;
            foreach (var item in pos)
            {
               if(GetStatus1(docid,item.ID)==false)
               { st = false; }
            }
            return st;
        }
        
    }
}
