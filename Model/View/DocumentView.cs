using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class DocumentView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CateName { get; set; }
        public string CreateBy { get; set; }
        public string Keyword { get; set; }
        public string Link { get; set; }
        public string Link2 { get; set; }
        public DateTime? DateIssued { get; set; }
        public bool Feature { get; set; }
        public long DocID { get; set; }
        public long? TestID { get; set; }
        public bool Readed { get; set; }
        public DateTime? DateReaded { get; set; }
    }
    public class DocumentView2
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Link { get; set; }
        public string Link2 { get; set; }
        public bool Readed { get; set; }
    }
    public class DocumentReaded1
    {
        public long DocID { get; set; }
        public string DocName { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public long DepID { get; set; }
        public string DepName { get; set; }
        public DateTime DateRead{ get; set; }
        
    }
    public class DocumentReaded2
    {
        public long DocID { get; set; }
        public long PosID { get; set; }
        public string PerName { get; set; }
        public string DocName { get; set; }
        public string PerID { get; set; }
        public string PosName { get; set; }
        public string DepName { get; set; }
        public DateTime? StartDate { get; set; }
        public long DepID { get; set; }
        public DateTime? DateRead { get; set; }
        public long? PDepID { get; set; }
    }
    public class DocumentPosition1
    {
        public long DocID { get; set; }
        public long PosID { get; set; }
        public string PosName { get; set; }
        public bool Status1 { get; set; }       

    }

}
