namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PersonalTool")]
    public partial class PersonalTool
    {
        public long ID { get; set; }
        public string IDIte { get; set; }
        public string IDPer { get; set; }
        public string ItemName { get; set; }
        public string Note { get; set; }
        public int Quantity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
