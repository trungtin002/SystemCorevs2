namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemTechDocument")]
    public partial class ItemTechDocument
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string ItemID { get; set; }
        public string WCID { get; set; }
        public string Files { get; set; }
        public string Type { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }

    }
}

