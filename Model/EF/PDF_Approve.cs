namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PDF_Approve")]
    public partial class PDF_Approve
    {
        [Key]
        public long ID { get; set; }
        public long IDPDF { get; set; }
        public string IDEmp { get; set; }
        public int IDSign { get; set; }
        public bool Status { get; set; }
        public bool Approve { get; set; }
        public double PosTop { get; set; }
        public double PostLeft { get; set; }
        public double RatioW { get; set; }
    }
    [NotMapped]
    public class PDF_Approve1 : PDF_Approve
    {
        public string img { get; set; }
    }
}

