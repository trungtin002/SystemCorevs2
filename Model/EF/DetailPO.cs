namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailPO")]
    public partial class DetailPO
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]

        public int No { get; set; }
        public string ItemID { get; set; }
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
        public string TaxCode { get; set; }
        public string WarehouseID { get; set; }
        public DateTime? OderDate { get; set; }
        public Decimal ItemPrice { get; set; }
        public long PRID { get; set; }
        public int PRLine { get; set; }
    }
}
