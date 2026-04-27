namespace Model.EF
{
  using System;

  public partial class Processing_XI_SX
  {
    public long ID { get; set; }

    public long IDRequest { get; set; }

    public DateTime Date { get; set; }

    public string Machine { get; set; }

    public int Amount { get; set; }

    public string Parameter { get; set; }

    public string Items { get; set; }

    public int Cycle { get; set; }

    public string ActualPrduction { get; set; }
    public int Participant { get; set; }
    public int Time { get; set; }
    public string UsedItem { get; set; }
    public string UsedItemName { get; set; }
    public double UsedAmount { get; set; }
    public string Note { get; set; }

    public string ContentChange { get; set; }
    public int ConfirmProcess { get; set; }
    public bool Status { get; set; }

    public string CreateBy { get; set; }

    public DateTime CreateDate { get; set; }

    public string EditBy { get; set; }

    public DateTime EditDate { get; set; }
  }
}
