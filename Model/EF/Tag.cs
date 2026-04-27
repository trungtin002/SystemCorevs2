namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Tag")]
    public partial class Tag
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }

        public bool Status { get; set; }
        public string Color { get; set; }
        public string UserName { get; set; }
    }
}
