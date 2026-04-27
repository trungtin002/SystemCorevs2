namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Permission")]
    public partial class Permission
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string ListUser { get; set; }
        public string ListGroup { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
        public string Owner { get; set; }
        public string Type { get; set; }
    }
}
