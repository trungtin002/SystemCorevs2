using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class FixRequest1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Receiver { get; set; }
        public string DeviceName { get; set; }
        public string Fixer { get; set; }
        public bool Completed { get; set; }
        public bool Status { get; set; }
        public bool Finished { get; set; }
        public bool HODApproval { get; set; }
        public bool Urgent { get; set; }
        public DateTime? Deadline { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
    public class FixRequest2
    {
        public string Receiver { get; set; }
        public string ReceiverName { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }

    }
   


}
