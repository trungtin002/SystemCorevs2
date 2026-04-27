namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMRevenue")]
    public partial class CRMRevenue
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public long IDCon { get; set; }
        public decimal MoldSale { get; set; }
        public decimal PartSale { get; set; }
        public string Product { get; set; }
        public string POLOI { get; set; }
        public string IDPIC { get; set; }
        public string Note { get; set; }
        public bool Status { get; set; }
        public DateTime? Date1 { get; set; }
    }
}

