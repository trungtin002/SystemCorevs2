namespace Model.EF
{
    using Model.Dao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DDS_Detail
    {
        public long ID { get; set; }
        public DateTime Date { get; set; }
        public int IDMeas { get; set; }

        public int IDLine { get; set; }

        public decimal? Target { get; set; }

        public decimal? Actual { get; set; }

        public bool Status { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string CreateBy { get; set; }

        [StringLength(50)]
        public string EditBy { get; set; }

        public DateTime? EditDate { get; set; }
    }
    public class DDSDetailChart
    {
        public int IDMea { get; set; }
        public int IDline1 { get; set; }
        public int IDline2 { get; set; }
        public string NameLine1 { get; set; }
        public string NameLine2 { get; set; }
        public string Color { get; set; }
        public decimal TarCa1 { get; set; }
        public decimal TarCa2 { get; set; }
        public decimal Ca1 { get; set; }
        public decimal Ca2 { get; set; }
        public int Date { get; set; }
    }
    
}
