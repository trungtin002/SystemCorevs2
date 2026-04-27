
using System.Collections.Generic;
using System.Linq;
using Model.EF;
using Model.Code;

namespace Model.Dao
{
    public class SFTPDao
    {
        DataAccess db = null;

        public SFTPDao()
        {
            db = new DataAccess();
        }

        public List<SFTP> FolderShowList(long ID)
        {
            List<SFTP> list = new List<SFTP>();
            try
            {
                var item = db.SFTPs.Find(ID);
                if (item != null)
                {
                    list = db.SFTPs.Where(s => s.Status == 1 && s.LinkFile == item.LinkFile + item.Name + "/").ToList();
                }
            }
            catch { }
            return list;
        }
        public List<SFTP> FolderShowList(string link)
        {
            List<SFTP> list = new List<SFTP>();
            try
            {
                    list = db.SFTPs.Where(s => s.Status == 1 && s.LinkFile == link).ToList();
            }
            catch { }
            return list;
        }
        public long GetIDFolder(string link)
        {
            long id = -1;
            try
            {
                id = db.SFTPs.Where(s => s.Status == 1&& s.Type==0 && link== s.LinkFile+s.Name).FirstOrDefault().ID;
            }
            catch { }
            return id;
        }
        public long GetIDParentFolder(string link)
        {
            long id = -1;
            try
            {
                id = db.SFTPs.Where(s => s.Status == 1 && s.Type == 0 && link == s.LinkFile + s.Name+"/").FirstOrDefault().ID;
            }
            catch { }
            return id;
        }
        public SFTP Property(long ID)
        {
            var item = db.SFTPs.Find(ID);
            return item;
        }
        public string GetTypeFile(long id)
        {
            try
            {
                return db.SFTPs.Find(id).TypeFile;
            }
            catch
            {
                return null;
            }
        }
        public byte[] GetFileByte(long ID)
        {
            try
            {
                var itemf = db.SFTPs.Find(ID);
                return new SFTPHelper().DownloadFileStream(itemf.LinkFile, itemf.Name);
            }
            catch { return null; }
        }

        public bool UpdateNameShow(long id, string newname)
        {
            try
            {
                var sftp = db.SFTPs.Find(id);
                sftp.NameShow = newname;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateLinkFile(long id, string newlink)
        {
            try
            {
                var sftp = db.SFTPs.Find(id);
                sftp.LinkFile = newlink;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool Delete(long ID)
        {
            try
            {
                var sftp = db.SFTPs.Find(ID);
                sftp.Status = 0;
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
      
        public long Insert(SFTP item)
        {
            try
            {
                db.SFTPs.Add(item);
                db.SaveChanges();
                return item.ID;
            }
            catch { return 0; }
        }
       
    }
}
