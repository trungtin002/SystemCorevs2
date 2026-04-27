namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalToMaterial")]
    public partial class ProposalToMaterial
    {
        public long ID { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Reason { get; set; }
        public DateTime LimitedDate { get; set; } 
        public bool HODApproval { get; set; }
        public bool BOSSApproval { get; set; }
        public DateTime? HODDate { get; set; }
        public DateTime? BOSSDate { get; set; }
        public string HODName { get; set; } 
        public string BOSSName { get; set; } 
        public bool Status { get; set; }
        public string LimitedHistory { get; set; }
        public string Type { get; set; }
        public string History { get; set; }
        public bool Finished { get; set; }
        public DateTime? FinishDate { get; set; }
    }
}
