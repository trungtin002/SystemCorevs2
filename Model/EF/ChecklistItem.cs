namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ChecklistItem")]
    public partial class ChecklistItem
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Equipment { get; set; }
        public string EquipID { get; set; }
        public string EquipID2 { get; set; }
        public string Request { get; set; }
        public double? Parameter { get; set; }
        public string Category { get; set; }
        public bool Result { get; set; }
        public string Note { get; set; }
        public long? FormID { get; set; }
        public string CheckedBy { get; set; }
        public DateTime? CheckedDate { get; set; }
    }
}
