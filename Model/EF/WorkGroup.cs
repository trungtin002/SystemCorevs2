namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WorkGroup")]
    public partial class WorkGroup
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }

    }
}
