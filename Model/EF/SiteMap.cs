namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SiteMap")]
    public partial class SiteMap
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Link { get; set; }
        public int NOrder { get; set; }
        public long? ParentID { get; set; }
        public string ShortDes { get; set; }
        public int Level { get; set; }
        public bool Status { get; set; }
        public string AddNew { get; set; }
    }
}
