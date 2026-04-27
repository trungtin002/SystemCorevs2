namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CheckIn")]
    public partial class CheckIn
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string TagID { get; set; }
        public int Reason { get; set; }
        public DateTime? TimeIN { get; set; }
        public DateTime? TimeOUT { get; set; }
        public int SumTime { get; set; }
      
    }
    [NotMapped]
    public class CheckIndex : CheckIn
    {       
        public string FullName { get; set; }
        public string Img { get; set; }       
    }
}
