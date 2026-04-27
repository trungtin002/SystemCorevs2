namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecordMaterialP")]
    public partial class RecordMaterialP
    {
        public long ID { get; set; }
        public string WCID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string LotID { get; set; }
        public string Note { get; set; }

    }
    


}
