namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Planing")]
    public partial class Planing
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string History { get; set; }
        public int CountEdit { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }
    }
}
