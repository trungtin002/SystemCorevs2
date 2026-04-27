namespace Model.EF
{
  using System;
  using System.ComponentModel.DataAnnotations.Schema;
  [Table("Processing_XI_TK")]
  public partial class Processing_XI_TK
  {
    public long ID { get; set; }

    public long IDRequest { get; set; }
    public string Item { get; set; }

    public DateTime Date { get; set; }

    public string Machine { get; set; }

    public int Amount { get; set; }

    public string Parameter { get; set; }

    public string Items { get; set; }

    public int Cycle { get; set; }

    public string Description { get; set; }
    public int Participant { get; set; }
    public int Time { get; set; }
    public string Note { get; set; }

    public bool ChangeItem { get; set; }

    public bool ChangeMachine { get; set; }

    public bool ChangeMethod { get; set; }

    public bool ChangeOrder { get; set; }

    public string ChangeOrderText { get; set; }

    public string BOM { get; set; }

    public string SuccessCriteria { get; set; }

    public bool ManagerApprove { get; set; }

    public bool PlanApprove { get; set; }

    public bool QAApprove { get; set; }
    public DateTime? ManagerApproveDate { get; set; }
    public DateTime? PlanApproveDate { get; set; }
    public DateTime? QAApproveDate { get; set; }

    public string CreateBy { get; set; }

    public DateTime CreateDate { get; set; }

    public string EditBy { get; set; }

    public DateTime EditDate { get; set; }
  }
  [NotMapped]
  public class Processing_XI_TKPara : Processing_XI_TK
  {

  }
}
