namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailPTB")]
    public partial class DetailPTB
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int No { get; set; }

        [Required]
        [StringLength(250)]
        public string MaterialName { get; set; }

        [StringLength(50)]
        public string Unit { get; set; }

        public double Quantity { get; set; }
        public string Note { get; set; }
        public string NoteMH { get; set; }
        public bool Bought { get; set; }
        public bool Imported { get; set; }
        public DateTime? ImportDate { get; set; }
        public bool Recived { get; set; }
        public string VendorID { get; set; }
        public string ItemID { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public Decimal? Price { get; set; }
        public string ID01 { get; set; }
        public string ID02 { get; set; }
        public string IDSP { get; set; }
        public string LinkType1 { get; set; }
        public string NvMH { get; set; }
        public bool Approve1 { get; set; }
        public string Approve1N { get; set; }
        public DateTime? Approve1D { get; set; }
        public DateTime? LimitedDate { get; set; }
        public Decimal? EstimatePrice { get; set; }
    }
}
