namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PDF_Signature")]
    public partial class PDF_Signature
    {
        [Key]
        public int ID { get; set; }
        public string IDEmp { get; set; }
        public string EmpName { get; set; }
        public string Img { get; set; }
        public string PassWord { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
}

