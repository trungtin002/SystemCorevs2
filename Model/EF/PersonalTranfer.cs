namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PersonalTranfer")]
    public partial class PersonalTranfer
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public long PosID1 { get; set; }
        public long GroupID1 { get; set; }
        public long PosID2 { get; set; }
        public long GroupID2 { get; set; }
        public DateTime EffectDate { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool Status { get; set; }

    }
}
