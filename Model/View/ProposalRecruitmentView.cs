using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ProposalRecruitmentView1
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string Reason { get; set; }
        public string Position { get; set; }
        public DateTime CreateDate { get; set; }
        public bool RecruiterApproval { get; set; }
        public bool BOSSApproval { get; set; }
        public bool OwnerConfirm { get; set; }
        public bool StartConfirm { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public int TypeJob { get; set; }

    }
    public class RecruitmentView2
    {
        public long IDRec { get; set; }
        public string PositionName { get; set; }
        public int Quality { get; set; }
        public int PTdat { get; set; }
        public int PTdung { get; set; }
        public int TypeJob { get; set; }
        public bool StartConfirm { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public List<Personal6> Personal { get; set; }
        public RecruitmentView2(long idRec, string positionName, int quality, DateTime approvalDate, int typeJob, bool startConfirm, List<Personal6> personal)
        {
            IDRec = idRec;
            PositionName = positionName;
            Quality = quality;
            ApprovalDate = approvalDate;
            TypeJob = typeJob;
            StartConfirm = startConfirm;
            Personal = personal;
        }
        public RecruitmentView2(long idRec, string positionName, int quality, int typeJob, bool startConfirm, DateTime? approvalDate)
        {
            IDRec = idRec;
            PositionName = positionName;
            Quality = quality;
            ApprovalDate = approvalDate;
            TypeJob = typeJob;
            StartConfirm = startConfirm;
            Personal = new PersonalDao().ListRecuiment(idRec);
        }
        public RecruitmentView2()
        {
            IDRec = 0;
            PositionName = null;
            ApprovalDate = null;
            Personal = null;
        }
        

    }

    public class ReportPR
    {
        public long ID { get; set; }
        public int TypeJob { get; set; }
        public int Quantity { get; set; }
        public int CountOK { get; set; }
        public string CreateBy { get; set; }
        public string Position { get; set; }
        public DateTime? BOSSDate { get; set; }
        public DateTime? DateLine { get; set; }
        public DateTime? FinishDate { get; set; }

    }
    public class ReportPR2
    {
        public long ID { get; set; }
        public int Quanlity { get; set; }
        public int CountOK { get; set; }
        public int TypeJob { get; set; }
        public string CreateBy { get; set; }
        public string Position { get; set; }
        public DateTime? BOSSDate { get; set; }
    }
  

}
