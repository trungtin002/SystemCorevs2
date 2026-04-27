
namespace Model.EF
{
    using Org.BouncyCastle.Bcpg.OpenPgp;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailPInOut")]
    public partial class DetailPInOut
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public DateTime Time { get; set; }

        public int Type { get; set; }
        public string Location { get; set; }
        public string BV { get; set; }
        public string Note { get; set; }

    }

    public class DePInOut1
    {
        public int Type { get; set; }
        public DateTime Time { get; set; }
        public string BV { get; set; }
    }
    public class DePInOut2
    {
        public int Type { get; set; }
        public DateTime Time { get; set; }
        public string Location { get; set; }
        public string BV { get; set; }
        public long ID { get; set; }
        public string Image1 { get; set; }
        public string Image2 { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string PerName { get; set; }
        public bool IsBack { get; set; }
        public string FromPlace { get; set; }
        public string ToPlace1 { get; set; }
        public string OtherPlace { get; set; }
        public string PerID { get; set; }
        public string DepName { get; set; }
        public string Reason { get; set; }
        public bool Goods { get; set; }


    }
    public class DePInOut3
    {
        public DePInOut2 Go { get; set; }
        public DePInOut2 Back { get; set; }
    }
    public class DePInOut4
    {
        public int Type { get; set; }
        public DateTime Time { get; set; }
        public string Location { get; set; }
        public string BV { get; set; }
        public long ID { get; set; }
        public string Image2 { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string PerName { get; set; }
        public bool IsBack { get; set; }
        public string FromPlace { get; set; }
        public string ToPlace1 { get; set; }
        public string OtherPlace { get; set; }
        public string PerID { get; set; }
        public string DepName { get; set; }
        public long  DepID { get; set; }
        public string Reason { get; set; }
        public bool Goods { get; set; }
        public string Department { get; set; }
        public DateTime? TimeGoReal { get; set; }
        public string ToPlace { get; set; }
        public DateTime? TimeToReal { get; set; }
        public string BackPlace { get; set; }
        public double MoveMinutes { get; set; }
        public int GType { get; set; }       
        public DateTime? GDate { get; set; }
        public string Note { get; set; }    

    }
}
