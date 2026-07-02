namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Document")]
    public partial class Document
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Feature { get; set; }
        public bool Disable { get; set; }
        public string Keyword { get; set; }
        public long CateID { get; set; }
        public string Link { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Link2 { get; set; }
        public DateTime? DateIssued { get; set; }
        public long DocID { get; set; }
        public long? TestID { get; set; }
    }
}
