namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalToBuy")]
    public partial class ProposalToBuy
    {
        public long ID { get; set; }

        public DateTime CreateDate { get; set; }

        [Required]
        [StringLength(50)]
        public string CreateBy { get; set; }

        [Column(TypeName = "ntext")]
        public string Reason { get; set; }

        public DateTime LimitedDate { get; set; }
        public DateTime LimitedDate2 { get; set; }
        public bool BGDApproval { get; set; }

        public bool HODApproval { get; set; }

        public bool BOSSApproval { get; set; }
        public bool BOSSApproval1 { get; set; }
        public bool PDApproval { get; set; }

        [Column(TypeName = "ntext")]
        public string Confirm { get; set; }
        public DateTime? HODDate { get; set; }
        public DateTime? BOSSDate { get; set; }
        public DateTime? BGDDate { get; set; }
        public DateTime? PURDate { get; set; }
        public DateTime? BOSSDate2 { get; set; }
        [StringLength(500)]
        public string Files { get; set; }
        public string Type { get; set; }
        public string NameApproval { get; set; } // ten PGD
        public string NameApproval1 { get; set; } // ten Truong Phong
        public string NameApproval2 { get; set; } // ten nv Mua Hang
        public string NameApproval3 { get; set; } // ten GD duyet lan 1
        public string NameApproval4 { get; set; } // ten GD duyet lan 2
        public string LimitedHistory { get; set; }
        public bool Status { get; set; }
        public string PurName { get; set; }
        public bool Urgent { get; set; }
    }
}
