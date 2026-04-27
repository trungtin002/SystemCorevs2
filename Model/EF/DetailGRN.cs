namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailGRN")]
    public partial class DetailGRN
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]

        public int No { get; set; }
        public string VenID { get; set; }
        public long POID { get; set; }
        public int POLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double QtyShip { get; set; }
        public string Note { get; set; }
        public string ERPPOID { get; set; }
        public string InvoiceNum { get; set; }

    }
    public partial class DetailGRNView
    {
      
        public long ID { get; set; }
        public int No { get; set; }
        public string VenID { get; set; }
        public string VenName { get; set; }
        public long POID { get; set; }
        public int POLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double QtyShip { get; set; }
        public string Note { get; set; }
        public string ERPPOID { get; set; }
        public string ERPGRNID { get; set; }
        public string InvoiceNum { get; set; }
        public long? PRID { get; set; }
        public int? PRLine { get; set; }
        public string TaxCode { get; set; }
        public Decimal ItemPrice { get; set; }

    }
}
