namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecordMaterial")]
    public partial class RecordMaterial
    {
        public long ID { get; set; }
        public string PlanID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public string Oper { get; set; }
        public double Quantity { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Note { get; set; }
        public int? Seq { get; set; }

    }

    public class ListRecMat
    {
        public List<RecordMaterial> detail { get; set; }
        public ListRecMat( List<RecordMaterial> fdetail)
        {
            detail = fdetail;
        }
        public ListRecMat()
        {
            detail = null;
        }      

    }
}
