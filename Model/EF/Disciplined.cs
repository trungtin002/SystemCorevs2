namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Disciplined")]
    public partial class Disciplined
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string Description { get; set; }
        public string Suggestions { get; set; }
        public string Decision { get; set; }
        public DateTime ViolationDate { get; set; }
        public DateTime ApplyDate { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Note { get; set; }
        public string Code { get; set; }

    }
}
