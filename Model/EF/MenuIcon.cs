namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MenuIcon")]
    public partial class MenuIcon
    {
        public long ID { get; set; }
        public string Type { get; set; }
        public string Type2 { get; set; }
        public string Group { get; set; }
        public string Link { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public bool Status { get; set; }
    }
}
