namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("JobDesc")]
    public partial class JobDesc
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Note { get; set; }
        public int? Frequency { get; set; }
        public string FrequencyTime { get; set; }
        public long PosID { get; set; }
    }
}
