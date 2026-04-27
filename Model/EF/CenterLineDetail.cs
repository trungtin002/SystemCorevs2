namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CenterLineDetail")]
    public partial class CenterLineDetail
    {
        public long ID { get; set; }        
        public long IDHeader { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public Double LSL { get; set; }
        public Double Target { get; set; }
        public Double USL { get; set; }
    }
}

