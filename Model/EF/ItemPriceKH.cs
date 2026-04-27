namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemPriceKH")]
    public partial class ItemPriceKH
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string CusName { get; set; }
        public decimal Price { get; set; }
        public string CreateBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string MaterialName { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string IDDocument { get; set; }
        public string Note { get; set; }

    }
}
