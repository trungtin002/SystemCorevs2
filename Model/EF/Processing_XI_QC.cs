namespace Model.EF
{
  using System;

  public partial class Processing_XI_QC
  {
    public long ID { get; set; }

    public long IDRequest { get; set; }

    public DateTime Date { get; set; }

    public int Amount { get; set; }

    public int AmountOK { get; set; }

    public int AmountNG { get; set; }

    public int Size { get; set; }

    public string SizeFile { get; set; }

    public int Function { get; set; }

    public string FunctionFile { get; set; }

    public int External { get; set; }

    public string ExternalFile { get; set; }

    public int Weigh { get; set; }

    public string WeighFile { get; set; }

    public string Note { get; set; }
    public bool Status { get; set; }
    public bool QAApprove { get; set; }
    public string CreateBy { get; set; }

    public DateTime CreateDate { get; set; }

    public string EditBy { get; set; }

    public DateTime EditDate { get; set; }
  }
}
