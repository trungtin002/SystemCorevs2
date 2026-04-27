namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeviceHandover")]
    public partial class DeviceHandover
    {
        public long ID { get; set; }
        public long DevID { get; set; }
        public string PerID { get; set; }
        public string Reason { get; set; }
        public string Note { get; set; }
        public DateTime DeliveryDate { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string ReturnBy { get; set; }
    }
}
