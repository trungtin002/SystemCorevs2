namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChecklistQuestion")]
    public partial class ChecklistQuestion
    {
        public long ID { get; set; }
        public long FormID { get; set; }
        public string Equipment { get; set; }
        public string EquipID { get; set; }
        public string Request { get; set; }
        public string Image { get; set; }
    }
}
