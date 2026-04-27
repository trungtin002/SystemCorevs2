namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("AccountOther")]
    public partial class AccountOther
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string AccType { get; set; }
        public string AccName{ get; set; }
        public string PassFist { get; set; }
        public string Note { get; set; }
        public string AccStatus { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
