namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NGMode")]
    public partial class NGMode
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Line { get; set; }
        public int Order { get; set; }
        public string Step { get; set; }
        public bool Status { get; set; }
    }
}
