
namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecordProductionNG")]
    public partial class RecordProductionNG
    {
        public long ID { get; set; }
        public string IDRec { get; set; }
        public string IDMod { get; set; }
        public double SLNG { get; set; }
    }
}

