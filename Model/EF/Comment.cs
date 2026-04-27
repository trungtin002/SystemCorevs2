namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Comment")]
    public partial class Comment
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string Solution { get; set; }
        public string Status { get; set; }

    }
}
