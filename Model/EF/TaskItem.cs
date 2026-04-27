namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TaskItem")]
    public partial class TaskItem
    {
        [Key]

        public long ID { get; set; }
        public long TaskID { get; set; }
        public string ItemID { get; set; }
        public double Qty { get; set; }
        public Decimal? Price { get; set; }
        public string Note { get; set; }
    }
}
