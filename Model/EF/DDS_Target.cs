namespace Model.EF
{
  using System;
  using System.ComponentModel.DataAnnotations.Schema;

  public partial class DDS_Target
  {
    public int ID { get; set; }
    public string Type { get; set; }
    public int IDMea { get; set; }
    public int IDLine { get; set; }
    public decimal Target { get; set; }
    public string EditBy { get; set; }
    public DateTime? EditDate { get; set; }
  }
  [NotMapped]
  public class DDS_Target1 : DDS_Target
  {
    public string NameMea { get; set; }
    public string NameLine { get; set; }
    public string Factory { get; set; }
  }
}
