namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Device")]
    public partial class Device
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string SerialCode1 { get; set; }
        public string SerialCode2 { get; set; }
        public string QRCode { get; set; }
        public string ItemCode { get; set; }
        public string Type { get; set; }
        public string Location { get; set; }
        public string GroupDevice { get; set; }
        public DateTime? DateofPur { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public string Note { get; set; }
        public string PerID { get; set; }
        public int Rank { get; set; }

    }
}
