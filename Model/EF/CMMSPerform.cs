namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CMMSPerform")]
    public partial class CMMSPerform
    {
        public long ID { get; set; }
        public long? IDPlan { get; set; }
        [StringLength(200)]
        public string Staff { get; set; }
        public DateTime? Date { get; set; }
        public long IDCMMSItem { get; set; }
        public int? Amount { get; set; }
        public string Note { get; set; }
        public string ItemCode { get; set; }

    }
}
