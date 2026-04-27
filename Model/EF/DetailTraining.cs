namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailTraining")]
    public partial class DetailTraining
    {
        [Key]
        [Column(Order = 0)]
        public long IDTraining { get; set; }

        [Key]
        [Column(Order = 1)]
        public string IDPer { get; set; }
    }
}
