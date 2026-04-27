namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("BOMItem")]
    public partial class BOMItem
    {
        public long ID { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string IDItem { get; set; }
        public string IDMachine { get; set; }
        public string TypeName { get; set; }
        public string Note { get; set; }
        public double MachineHour { get; set; }
        public double LabourHour { get; set; }
        public double Yield { get; set; }
        public string Oper { get; set; }
        public bool Approved { get; set; }
        public string ApprovePer { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string IDBOMERP { get; set; }
        public int Suffix { get; set; }
    }
    public class BOMTree
    {
        public long IDBOM { get; set; }
        public string ItemParent { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public double Quatity { get; set; }
        public double QuatityDefault { get; set; }
        public string ItemUnit { get; set; }
        public string ItemImg { get; set; }
        public double SLDoc { get; set; }


    }
}
