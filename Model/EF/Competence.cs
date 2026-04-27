namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Competence")]
    public partial class Competence
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
    }
}
