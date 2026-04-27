namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WordSynonym")]
    public partial class WordSynonym
    {
        [Key]
        public int ID { get; set; }
        public string LocalWord { get; set; }
        public string PTEWord { get; set; }
        public string Type { get; set; }
        public string CreateBy { get; set; }
        public string EditBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime EditDate { get; set; }

    }

}

