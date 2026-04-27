namespace Model.EF
{
  using System;
  using System.ComponentModel.DataAnnotations;
  using System.ComponentModel.DataAnnotations.Schema;

  [Table("ProcessRequestForm")]
  public partial class ProcessRequestForm
  {
    public long ID { get; set; }

    public string Name { get; set; }

    public long CustomerID { get; set; }


        public string CustomerName { get; set; }
        public int? ManagerApprove { get; set; }
    public string ManagerApproveNote { get; set; }

    public DateTime? ManagerApproveDate { get; set; }
    public DateTime? RequestDate { get; set; }
    public bool Status { get; set; }
    public long Created { get; set; }
    public int Amount { get; set; }
    public int Type { get; set; }
    public string Item { get; set; }
    public string ItemName { get; set; }
    public string Note { get; set; }
    public bool OnlyMold { get; set; }
    public int Approve1 { get; set; }
    public string NoteApp { get; set; }
    public DateTime? ApproveDate1 { get; set; }
    public string Attached { get; set; }
    public int LastProcess { get; set; }
    public long ID7M { get; set; }
    public string CreateBy { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? EditDate { get; set; }
    public string EditBy { get; set; }

  }
  [NotMapped]
  public class ProcessRequestForm1 : ProcessRequestForm
  {
    public string Img { set; get; }
    public string Dep { set; get; }
    public string UserName { set; get; }
  }
}
