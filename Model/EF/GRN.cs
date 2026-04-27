namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GRN")]
    public partial class GRN
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Description { get; set; }
        public string VendorID { get; set; }
        public DateTime ShipDate { get; set; }
        public string WarehouseID { get; set; }
        public string ERPID { get; set; }
        public string History { get; set; }
        public string Status { get; set; }

    }
}

