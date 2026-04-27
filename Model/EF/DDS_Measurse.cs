namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DDS_Measurse
    {
        public int ID { get; set; }

        [StringLength(500)]
        public string Name { get; set; }
        public int IDDMS { get; set; }
        public string Color { get; set; }
        public bool Status { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime? EditDate { get; set; }
    }
    [NotMapped]
    public class DDS_Measurse1 : DDS_Measurse
    {
        public string Factory { get; set; }
        public string DMS { get; set; }
    }
}
