namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StepProduction")]
    public partial class StepProduction
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
    }
}
