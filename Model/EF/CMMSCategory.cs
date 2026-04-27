namespace Model.EF
{
    using Model.Dao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CMMSCategory")]
    public partial class CMMSCategory
    {
        public long ID { get; set; }

        [StringLength(200)]
        public string Name { get; set; }
        public long IDDevice { get; set; }
        public string NameDevice { get; set; }
        public string Note { get; set; }
        public int Cycle { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }   
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    [NotMapped]
    public class CMMSCategory1: CMMSCategory
    {
        public string Staff { get; set; }
        public DateTime? Deadline { get; set; }
        public string NamePlan { get; set; }
        public int Status { get; set; }
        public string Type { get; set; }
        public DateTime? MainDate { get; set; }
    }
    public class CMMSDevice
    {
        public long IDDevice { get; set; }
        public string NameDevice { get; set; }
        public bool status { get; set; }
        public DateTime? Date1 { get; set; }
        public DateTime? Date2 { get; set; }

    }
   

}
