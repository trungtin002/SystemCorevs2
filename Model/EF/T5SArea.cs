namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("T5SArea")]
    public partial class T5SArea
    {
        public long ID { get; set; }
        public long IDZone { get; set; }
        public string Name { get; set; }

    }
}

