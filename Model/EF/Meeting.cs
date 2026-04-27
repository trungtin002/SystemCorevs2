namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Meeting")]
    public partial class Meeting
    {
        public long ID { get; set; }
        public string Reason { get; set; }
        public string Details { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public long IDRoom { get; set; }
        public string CustomerName { get; set; }
        public string ContactName { get; set; }
        public bool Cared { get; set; }
    }
}
