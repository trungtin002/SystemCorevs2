namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("P5SZone")]
    public partial class P5SZone
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public long AreaID { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }

    }
}

