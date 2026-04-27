namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Department")]
    public partial class Department
    {
        public long ID { get; set; }

        [StringLength(250)]
        public string Name { get; set; }
        public string Sep1 { get; set; }
        public string Sep2 { get; set; }
        public string Sep3 { get; set; }
    }
}
