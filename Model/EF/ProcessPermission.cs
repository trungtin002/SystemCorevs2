namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    [Table("ProcessPermission")]
    public partial class ProcessPermission
    {
        [Key]
        public long ID { get; set; }
        public long IDProcess { get; set; }
        public string Name { get; set; }
        public string Permission { get; set; }
        public string User1 { get; set; }
        public string User2 { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
}
