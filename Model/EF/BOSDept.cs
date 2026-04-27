namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BOSDept")]
    public partial class BOSDept
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; }
        public string ListDept { get; set; }
        public int Type { get; set; }
    }
}

