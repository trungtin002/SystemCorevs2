namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BOMItemDetail")]
    public partial class BOMItemDetail
    {
        [Key]
        [Column(Order = 0)]
        public long ID { get; set; }
        [Key]
        [Column(Order = 1)]
        public string ItemID { get; set; }
        [Key]
        [Column(Order = 2)]
        public string Type { get; set; }        
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        
        public string MaterialName { get; set; }
        
        public double Quatity { get; set; }
        public string Unit { get; set; }
        public string Oper { get; set; }
        public double ScrapFactor { get; set; }
      
    }
}
