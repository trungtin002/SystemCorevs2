namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemRequest")]
    public partial class ItemRequest
    {
        [Key]
        public long ID { get; set; }
        public string ItemCode { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Img { get; set; }
        public string Type { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public string ApproveNote { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
        public string Group { get; set; }
    }

}
