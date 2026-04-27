namespace Model.EF
{
  using System;
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;

  [Table("ProcessRequest")]
  public partial class ProcessRequest
  {
    public long ID { get; set; }
    public string Name { get; set; }
    public long CustomerID { get; set; }
    public string CustomerName { get; set; }
    public string deputyID { get; set; }
    public string deputy { get; set; }
    public bool Status { get; set; }
    public int Amount { get; set; }
    public DateTime? RequestDate { get; set; }
    public int Type { get; set; }
    public string Item { get; set; }
    public string ItemName { get; set; }
    public string Note { get; set; }

    public bool Approve1 { get; set; }

    public DateTime? ApproveDate1 { get; set; }

    public bool Approve2 { get; set; }

    public DateTime? ApproveDate2 { get; set; }

    public string DerectorOpinion { get; set; }

    [StringLength(50)]
    public string CreateBy { get; set; }

    public DateTime? CreateDate { get; set; }

    [StringLength(50)]
    public string EditBy { get; set; }

    public DateTime? EditDate { get; set; }
    public bool EP { get; set; }
    public bool XI { get; set; }
    public bool SN { get; set; }
    public bool LR { get; set; }
    public bool KH { get; set; }
    public int BODApproveAmount { get; set; }
    public string BODApproveAmountNote { get; set; }
    public int? QAEmpApprove { get; set; }
    public string QAEmpFlowUp { get; set; }
    public string QAEmpListOpen { get; set; }
    public int? QAApprove { get; set; }
    public int? BODApprove { get; set; }
    public DateTime? QAEmpApproveDate { get; set; }
    public DateTime? QAApproveDate { get; set; }
    public DateTime? BODApproveDate { get; set; }
    public string QAEmpApproveNote { get; set; }
    public string QANote { get; set; }
    public string BODNote { get; set; }

  }
  [NotMapped]
  public class ProcessRequest1 : ProcessRequest
  {
    public int TBPKH { get; set; } = -1;
    public int KHKH { get; set; } = -1;
    public int QCKH { get; set; } = -1;
    public int TBPEP { get; set; } = -1;
    public int KHEP { get; set; } = -1;
    public int QCEP { get; set; } = -1;
    public int TBPXI { get; set; } = -1;
    public int KHXI { get; set; } = -1;
    public int QCXI { get; set; } = -1;
    public int TBPSN { get; set; } = -1;
    public int KHSN { get; set; } = -1;
    public int QCSN { get; set; } = -1;
    public string WorkCenterID { get; set; }
    public string WorkCenterOwner { get; set; }
    }
  public class ProcessParameter
  {
    public long id { set; get; }
    public string itemcode { set; get; }
    public string name { set; get; }
    public DateTime Date { set; get; }
    public long Version { set; get; }
  }
  public class ProcessVersion
  {
    public string Item { get; set; }
    public string ItemName { get; set; }
    public int Active { get; set; }
    public int Count { get; set; }

  }
  public class ProcessVersionDetail
  {
    public long ID { get; set; }
    public string Name { get; set; }
    public string Item { get; set; }
    public string ItemName { get; set; }
    public string NVL { get; set; }
    public string NVLName { get; set; }
    public string BOM { get; set; }
    public string Machine { get; set; }
    public DateTime ApproveDate { get; set; }
    public bool Status { get; set; }
  }
}
