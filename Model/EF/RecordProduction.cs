namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("RecordProduction")]
    public partial class RecordProduction
    {
        public string ID { get; set; }
        public string PlanID { get; set; }
        public string PreRecordID { get; set; }
        public string NextRecordID { get; set; }
        public string ItemID { get; set; }
        public string LineID { get; set; }
        public double SLOK { get; set; }
        public double SLNG{ get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string StepName { get; set; }
        public bool Status { get; set; }
        public string History { get; set; }
        public string TagID { get; set; }
        public bool OperComplete { get; set; }
        public bool CloseJob { get; set; }
        public string Note { get; set; }
        public DateTime? SXDate1 { get; set; }
        public DateTime? SXDate2 { get; set; }
        public bool Prison { get; set; }
        public int? TimeKT { get; set; }
        public string CreateBy2 { get; set; }
        public string Type { get; set; }
        public string Tool1 { get; set; }
        public string Tool2 { get; set; }
    }
}
