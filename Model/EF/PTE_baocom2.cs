namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PTE_baocomC")]
    public partial class PTE_baocomC
    {
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string PerID { get; set; }
        public string Mon { get; set; }
        public string Buoi { get; set; }
        public long IDBC { get; set; }     

    }
  
}

