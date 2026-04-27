namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeviceFix")]
    public partial class DeviceFix
    {
        public long ID { get; set; }
        public long DeviceID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime FixDate { get; set; }
        public string FixNote { get; set; }
        public long GroupID { get; set; }
        public int Time { get; set; }
        public string StatusQuo { get; set; }
        public long? RequestID { get; set; }
        public bool Status { get; set; }
    }
}
