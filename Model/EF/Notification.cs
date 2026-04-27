namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Notification")]
    public partial class Notification
    {
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }        
        public bool Readed { get; set; }
        public string UserID { get; set; }
        public string Subject { get; set; }
        public string Detail { get; set; }
        public string LinkAct { get; set; }
        public int Type { get; set; }
    }
    public class Notification1
    {
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }
        public bool Readed { get; set; }
        public string Subject { get; set; }
        public string Detail { get; set; }
        public string LinkAct { get; set; }
        public int Type { get; set; }
    }
     public class NotificationModel
    {
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string User  { get; set; }
        public string Message { get; set; }


    }
}

