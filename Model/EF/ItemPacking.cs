namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemPacking")]
    public partial class ItemPacking
    {
        [Key]
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public double Quantity { get; set; }
        public string Unit1 { get; set; }        
        public string Unit2 { get; set; }
    }
}
