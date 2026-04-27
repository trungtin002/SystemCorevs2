namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CenterLineRecord")]
    public partial class CenterLineRecord
    {
        public long ID { get; set; }        
        public long IDHeader { get; set; }
        public long IDDetail { get; set; }
        public Double Actual { get; set; }
        public string Result { get; set; }
        public string CreateBy { get; set; }        
        public DateTime CreateDate { get; set; }
        public string Note { get; set; }
    }
}

