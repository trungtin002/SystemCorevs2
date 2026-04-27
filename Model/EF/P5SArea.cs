namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SArea")]
    public partial class P5SArea
    {
        public long ID { get; set; }        
        public string Name { get; set; }
        public string Owner { get; set; }
        public string People { get; set; }
        public string Img { get; set; }

    }
}

