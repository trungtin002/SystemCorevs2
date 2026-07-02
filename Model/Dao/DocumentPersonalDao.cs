using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;


namespace Model.Dao
{
    public class DocumentPersonalDao
    {
        DataAccess db = null;
        public DocumentPersonalDao()
        {
            db = new DataAccess();
        }

        public List<DocumentPersonal> ListAll()
        {
            return db.DocumentPersonals.ToList();
        }
        public List<DocumentPersonal> ListPerID(long docid)
        {
            return db.DocumentPersonals.Where(x => x.DocID == docid).ToList();
        }
        public List<DocumentPersonal> ListDocID(string perid)
        {
            return db.DocumentPersonals.Where(x => x.PerID == perid).ToList();
        }
        public DocumentPersonal ViewDetail(long docid, string perid)
        {
            return db.DocumentPersonals.Find(docid, perid);
        }
        public bool GetReaded(long docid, string perid)
        {
            try
            {
                return db.DocumentPersonals.Find(docid, perid).Readed;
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
                return db.DocumentPersonals.Where(x=>x.DocID==docid && x.PerID==perid && x.Readed==true).FirstOrDefault().ModifyDate;
            }
            catch (Exception)
            {
                return null;
            }

        }
        public bool Insert(DocumentPersonal item)
        {
            try
            {
                item.Readed = true;
                item.ModifyDate = DateTime.Now;
                db.DocumentPersonals.Add(item);
                db.SaveChanges();
                return true;
            }
            catch(Exception)
            {
                return false;
            }            
        }
        public bool ChangeStatus(long docid, string perid)
        {
            try
            {
                var cate = db.DocumentPersonals.Find(docid, perid);
                cate.Readed = !cate.Readed;
                cate.ModifyDate = DateTime.Now;
                db.SaveChanges();
                return cate.Readed;
            }
            catch (Exception)
            {
                var temp= new DocumentPersonal();
                temp.DocID=docid;
                temp.PerID=perid;
                return Insert(temp);
            }

        }
        //public bool Delete(long id, string user)
        //{
        //    try
        //    {
        //        db.DocumentPersonals.RemoveRange(db.DocumentPersonals.Where(x => x.ID == id && x.PerID == user));
        //        db.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }

        //}
        //public int CountPersonal(long id)
        //{
        //    return db.DocumentPersonals.Where(x => x.ID == id).Count();
        //}
        //public double SumTime(long id)
        //{
        //    double sum = 0;
        //    var temp = db.DocumentPersonals.Where(x => x.ID == id);
        //    foreach (var item in temp)
        //    {
        //        TimeSpan interval = item.Date2.Subtract(item.Date1);
        //        double gio = interval.Hours;
        //        double phut = Convert.ToDouble(interval.Minutes) / 60;
        //        sum = sum + gio + phut;
        //    }

        //    return sum;
        //}
    }
}
