namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailRFQ")]
    public partial class DetailRFQ
    {
        [Key]
        public long ID { get; set; }
        public long IDQuo { get; set; }
        public long IDOpe { get; set; }
        public int Quantity { get; set; }
        public string OperName { get; set; }
        public string Owner { get; set; }
        public DateTime? Deadline { get; set; }
        public string Note { get; set; }
        public int? Stt { get; set; }
    }
}
