namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("T5SZone")]
    public partial class T5SZone
    {
        public long ID { get; set; }
        public string Owner { get; set; }
        public string Name { get; set; }
        public string People { get; set; }
    }
}

