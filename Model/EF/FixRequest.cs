namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FixRequest")]
    public partial class FixRequest
    {
        [Key]
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string DeviceName { get; set; }
        public string DeviceCode { get; set; }
        public string DeviceStatus { get; set; }
        public string Type { get; set; }
        public string EmergencyLevel { get; set; }
        public string Receiver { get; set; }
        public string Fixer { get; set; }
        public string HowToFix { get; set; }
        public DateTime? FinishedDate { get; set; }
        public string Comment { get; set; }
        public bool Completed { get; set; }
        public bool HODApproval { get; set; }
        public bool Finished { get; set; }
        public DateTime? CompletedDate { get; set; }
        public DateTime? HODDate { get; set; }
        public double? CPK1 { get; set; }
        public double? PPK1 { get; set; }
        public double? CPK2 { get; set; }
        public double? PPK2 { get; set; }
        public DateTime? Deadline { get; set; }
        public string Image { get; set; }
        public bool Status { get; set; }
        public bool Urgent { get; set; }
    }
}
