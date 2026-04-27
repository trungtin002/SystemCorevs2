namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMHisExchange")]
    public partial class CRMHisExchange
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public long IDCus { get; set; }
        public DateTime Date1 { get; set; }
        public string Purpose { get; set; }
        public string Member { get; set; }
        public string Detail { get; set; }
        public string Comment { get; set; }
        public string ContactName { get; set; }
    }
}

