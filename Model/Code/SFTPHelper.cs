using Model.Dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Model.View;
using Model.EF;
using Renci.SshNet;
using System.IO;

namespace Model.Code
{
    public class SFTPHelper
    {

        public SftpClient Connect()
        {
            var infoacc = new ConfigDao().ViewDetail("AcSynology1").Description;
            string[] login = infoacc.Split(',');
            SftpClient client = new SftpClient(new PasswordConnectionInfo(login[0], login[1], login[2]));
            client.Connect();
            return client;
        }
        public string SFTPUploadFile(Stream filestream, string deslink)
        {
            try
            {
                SftpClient client = Connect();
                string fulldestination = deslink;
                client.UploadFile(filestream, fulldestination);
                client.Disconnect();
                return fulldestination;
            }
            catch { return "error501"; }
        }
      
        public byte[] DownloadFileStream(string sourcelink, string filename)
        {
            try
            {                
                using (var memoryStream = new MemoryStream())
                {
                    SftpClient client = Connect();
                    client.DownloadFile(sourcelink + filename, memoryStream);
                    var fileContents =memoryStream.ToArray();
                    client.Disconnect();
                    return fileContents;                    
                }                
            }
            catch
            { return null; }
        }
        public bool MoveFile(string odlFullLink, string newFullLink)
        {
            try
            {
                SftpClient client = Connect();
                client.RenameFile(odlFullLink, newFullLink);
                client.Disconnect();
                return true;
            }
            catch
            { return false; }
        }
        public bool MoveFileToTrash(string sourcelink, string filename)
        {
            try
            {
                SftpClient client = Connect();
                client.RenameFile(sourcelink+filename, "home/Trash/" + filename);
                client.Disconnect();
                return true;
            }
            catch
            { return false; }
        }
        public string CreateFoder(string deslink)
        {
            try
            {
                SftpClient client = Connect();            
                client.CreateDirectory(deslink);
                client.Disconnect();
                return deslink;
            }
            catch { return "error501"; }
        }
        public bool RenameFile(string existingFile, string newFile)
        {
            try
            {
                SftpClient client = Connect();
                if (client.Exists(existingFile))
                {
                    client.RenameFile(existingFile, newFile);
                }
                client.Disconnect();
                return true;
            }
            catch { return false; }
        }
        public bool DeleteFile(string deslink)
        {
            try
            {
                SftpClient client = Connect();
                if (client.Exists(deslink))
                {
                    client.DeleteFile(deslink);
                }
                client.Disconnect();
                return true;
            }
            catch { return false; }
        }
    }
}
