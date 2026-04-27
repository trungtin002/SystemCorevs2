namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TrainingSubject")]
    public partial class TrainingSubject
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string GroupTech { get; set; }
        public string GroupStud { get; set; }
        public double? Time { get; set; }

    }
}
