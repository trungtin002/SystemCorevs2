namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalRecruitment")]
    public partial class ProposalRecruitment
    {
        public long ID { get; set; }

        [Required]
        [StringLength(50)]
        public string CreateBy { get; set; }

        public DateTime CreateDate { get; set; }

        [StringLength(200)]
        public string Position { get; set; }

        public string Reason { get; set; }

        public int Quantity { get; set; }
        public int CountOK { get; set; }

        [StringLength(50)]
        public string AcademicLevel { get; set; }

        [StringLength(50)]
        public string Experience { get; set; }

        [StringLength(50)]
        public string Sex { get; set; }

        public string Other { get; set; }

        [StringLength(200)]
        public string YearOld { get; set; }

        public bool BOSSApproval { get; set; }

        public bool RecruiterApproval { get; set; }
        public bool OwnerConfirm { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int TypeJob { get; set; }
        public DateTime? StartDate { get; set; }
        public bool StartConfirm { get; set; }
        public string NoteAdmin { get; set; }
        public string NameApproval { get; set; }
        public long? PositionID { get; set; }


    }
}

