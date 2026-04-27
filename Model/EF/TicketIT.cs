namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TicketIT")]
    public partial class TicketIT
    {
        [Key]
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string RequestType { get; set; }
        public string Decription { get; set; }
        public string UploadImg { get; set; }
        public string Location { get; set; }
        public string ContactInfo { get; set; }
        public string Status { get; set; }
        public string Supporter { get; set; }
        public DateTime? PromisedTime { get; set; }
        public string RootCause { get; set; }
        public string SupportNote { get; set; }
        public string SupportHistory { get; set; }
        public string Feedback { get; set; }
        public int SupportTime { get; set; }

    }
    public partial class TicketITIndex
    {
       
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateName { get; set; }
        public string CreateImg { get; set; }
        public string CreateDeptName { get; set; }
        public string RequestType { get; set; }
        public string Decription { get; set; }        
        public string Status { get; set; }
        public string Supporter { get; set; }
        public string SupporterImg { get; set; }
        public DateTime? PromisedTime { get; set; }
        public string Feedback { get; set; }

    }
    public partial class TicketITReport1
    {

        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string CreateDeptName { get; set; }
        public string RequestType { get; set; }
        public string Decription { get; set; }
        public string Status { get; set; }
        public string Supporter { get; set; }
        public string Feedback { get; set; }
        public int SupportTime { get; set; }

    }
}
