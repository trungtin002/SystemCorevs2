using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Model.EF
{
    [Table("M4MRequest")]
    public partial class M4MRequest
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public long CustomerID { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string FromChange { get; set; }
        public string ChangeType { get; set; }
        public string WantApply { get; set; }
        public string ChangeStage { get; set; }
        public string ChangeBefore { get; set; }
        public string FileBefore { get; set; }
        public string ChangeAfter { get; set; }
        public string FileAfter { get; set; }
        public string ChangeReason { get; set; }
        public string AdditionalInfo { get; set; }
        public string PerGroup { get; set; }
        public string PerGroup1 { get; set; }
        public string Judge { get; set; }
        public string FileMeeting { get; set; }
        public string FileRecord { get; set; }
        public string OtherType { get; set; }
        public bool? AddEvidence { get; set; }
        public bool? Add3Lot { get; set; }
        public DateTime? TemporaryTime { get; set; }
        public DateTime? SaveDepDate { get; set; }
        public bool IsAudit {get; set; }
        public bool Public {get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        
        public bool? Approve1 { get; set; }
        public string Approve1By { get; set; }
        public DateTime? Approve1Date { get; set; }
        public string Note1 { get; set; }
        public string Note2 { get; set; }
        public string Note3 { get; set; }
        public string Note4 { get; set; }
        public string Note5 { get; set; }
        public string Note6 { get; set; }
        public bool? Approve2 { get; set; }
        public string Approve2By { get; set; }
        public DateTime? Approve2Date { get; set; }
        public bool? Approve3 { get; set; }
        public string Approve3By { get; set; }
        public DateTime? Approve3Date { get; set; }
        public bool? Approve4 { get; set; }
        public string Approve4By { get; set; }
        public DateTime? Approve4Date { get; set; }
        public bool? Approve5 { get; set; }
        public string Approve5By { get; set; }
        public DateTime? Approve5Date { get; set; }
        public bool? Approve6 { get; set; }
        public string Approve6By { get; set; }
        public DateTime? Approve6Date { get; set; }
    }
    public class M4MRequest1
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string CreateName { get; set; }
        public string CreateBy { get; set; }
        public long CustomerID { get; set; }
        public string PerId { get; set; }
        public string BossTBP { get; set; }
        public string BossBOD { get; set; }
        public string PerGroup { get; set; }
        public bool IsAudit { get; set; }
        public string Image { get; set; }
        public long TotalTask { get; set; }
        public long TotalCompleteTask { get; set; }
        public DateTime? CreateDate { get; set; }
        public string CustomerName { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string PerGroup1 { get; set; }
        public string ChangeBefore { get; set; }
        public string ChangeAfter { get; set; }
        public bool? Approve1 { get; set; }
        public bool? Approve2 { get; set; }
        public bool? Approve3 { get; set; }
        public bool? Approve4 { get; set; }
        public bool? Approve5 { get; set; }
        public bool? Approve6 { get; set; }
        public int ApproveTBPs { get; set; }
        public bool? AddEvidence { get; set; }
        public string FileRecord { get; set; }
        public bool? Add3Lot { get; set; }
    }
    public class M4MRequestCreate
    {
        public string ItemID { get; set; }
        public long CustomerID { get; set; }
        public DateTime ExpectedDate { get; set; }
        public string FromChange { get; set; }
        public string ChangeType { get; set; }
        public string WantApply { get; set; }
        public string ChangeStage { get; set; }
        public string OtherType { get; set; }
        public DateTime? TemporaryTime { get; set; }
        public string ChangeBefore { get; set; }
        public HttpPostedFileBase FileBefore { get; set; }
        public string ChangeAfter { get; set; }
        public HttpPostedFileBase FileAfter { get; set; }
        public string ChangeReason { get; set; }
        public string AdditionalInfo { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class M4MRequestDetail
    {
        public long Id { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string CustomerName { get; set; }
        public long CustomerID { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string FromChange { get; set; }
        public string ChangeType { get; set; }
        public string WantApply { get; set; }
        public string ChangeStage { get; set; }
        public string PerGroup { get; set; }
        public string PerGroup1 { get; set; }
        public string ChangeBefore { get; set; }
        public string FileBefore { get; set; }
        public string ChangeAfter { get; set; }
        public string FileAfter { get; set; }
        public HttpPostedFileBase FileBefore1 { get; set; }
        public HttpPostedFileBase FileAfter1 { get; set; }
        public string ChangeReason { get; set; }
        public string AdditionalInfo { get; set; }
        public string OtherType { get; set; }
        public DateTime? TemporaryTime { get; set; }

        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool? Approve1 { get; set; }
        public string Approve1By { get; set; }
        public DateTime? Approve1Date { get; set; }
        public bool? Approve2 { get; set; }
        public string Approve2By { get; set; }
        public DateTime? Approve2Date { get; set; }
        public bool? Approve3 { get; set; }
        public string Note1 { get; set; }
        public string Note2 { get; set; }
    }
    public class M4MRequestMail
    {
        public long Id { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public string PerGroup { get;set; }
        public string PerGroup1 { get; set; }
        public string CreateBy { get; set; }
        public string ChangeType { get; set; }
        public string FromChange { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string CustomerName { get; set; }
        public long CustomerID { get; set; }
        public string ChangeBefore { get; set; }
        public string ChangeAfter { get; set; }
        public string ChangeReason { get; set; }
        public string Judge { get; set; }
    }
    public class M4MRequestMailReport1
    {
        public int Month { get; set; }
        public int Ep { get; set; }
        public int Khuon { get; set; }
        public int Xi { get; set; }
        public int Son { get; set; }
    }
    public class M4MRequestMailReport2
    {
        public int Month { get; set; }
        public int Total { get; set; }
        public int Finish { get; set; }
        public int Improcess { get; set; }
        public int Done { get; set; }
    }
    public class TempCountPending
    {
        public int CountTBP { get; set; }
        public int CountComment { get; set; }
        public string TbpID { get; set; }
    }
    public class M4MCountPending
    {
        public string TbpCode { get; set; }
        public string Name { get; set; }
        public string ImgPer { get; set; }
        public string DepPer { get; set; }
        public int TotalPending { get; set; }
        public int TotalPendingComment { get; set; }
    }
    public class M4MRequestCreatePending
    {
        public string CreateImg { get; set; }
        public string GroupName { get; set; }
        public string CreateBy { get; set; }
        public string CreateName { get; set; }
        public int TotalPending { get; set; }
    }
    public class M4MRequestIndexSendMail
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public string CreateName { get; set; }
        public string CreateImage { get; set; }
        public DateTime CreateDate {  get; set; }
        public string ItemID { get; set; }
        public string Customer { get; set; }
        public string Content { get; set; }
        public DateTime? ApplyDate { get; set; }
    }
}
