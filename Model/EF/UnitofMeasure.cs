namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UnitofMeasure")]
    public partial class UnitofMeasure
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
    }
}
