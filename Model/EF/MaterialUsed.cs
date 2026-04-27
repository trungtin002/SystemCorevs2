namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MaterialUsed")]
    public partial class MaterialUsed
    {
        public long ID { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string ItemUM { get; set; }
        public double Qty { get; set; }
        public double? Price { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string LinkType { get; set; }
        public string LinkID { get; set; }
        public string LinkID2 { get; set; }
        public bool Status { get; set; }

    }
}
