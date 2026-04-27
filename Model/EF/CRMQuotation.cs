namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Security.Cryptography.Pkcs;

    [Table("CRMQuotation")]
    public partial class CRMQuotation
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Priority { get; set; }
        public string Note { get; set; }
        public string Idea { get; set; }
        public string IDPIC { get; set; }
        public DateTime? FinishDate { get; set; }
        public long IDCus { get; set; }



    }
    public class CRM01
    {
        public DateTime Deadline { get; set; }
        public DateTime? FinishDate { get; set; }
        public DateTime? FinishPlanDate { get; set; }
        public long ID { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
    }
}

