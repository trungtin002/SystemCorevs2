namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DocumentSign")]
    public partial class DocumentSign
    {
        [Key]
        public long ID { get; set; }
        public string Name { get; set; }
        public string Data { get; set; }
        public int IDRole { get; set; }
        public bool Approved { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    [NotMapped]
    public class DocumentSignIndex : DocumentSign
    {
        public int CountSign { get; set; }
        public int CountApprove { get; set; }
        public string Role { get; set; }
    }
}

