namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PTE_baocom")]
    public partial class PTE_baocom
    {
        public long ID { get; set; }
        public string emp_code { get; set; }
        public string first_name { get; set; }
        public string mon { get; set; }
        public string buoi { get; set; }
        public DateTime Day1 { get; set; }
        public string dep_name { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }


    }
    public partial class PTE_baocom1
    {
        public long ID { get; set; }
        public string emp_code { get; set; }
        public string first_name { get; set; }
        public DateTime start_time { get; set; }
        public DateTime end_time { get; set; }
        public string mon { get; set; }
        public string buoi { get; set; }
        public string dep_name { get; set; }
        public DateTime Day1 { get; set; }
        public int Status { get; set; }
        public string xuong { get; set; }
        public string xuong1 { get; set; }
        public string dep_name1 { get; set; }
        public long iddep { get; set; }
        public DateTime chamcong { get; set; }
    }
}

