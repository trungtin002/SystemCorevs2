using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class RecordPro1
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string LineName { get; set; }
        public double SumOK { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }
        public string Job { get; set; }
    }
    public class RecordProSlot
    {
        public List<Report5> SLModeNG { get; set; }
        public string ID { get; set; }
        public string PlanID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string LineID { get; set; }
        public double SLOK { get; set; }
        public double SLNG { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? SXDate1 { get; set; }
        public DateTime? SXDate2 { get; set; }
        public bool Prison { get; set; }
        public int? TimeKT { get; set; }
        public string CreateBy2 { get; set; }
        public string Type { get; set; }
        public string Tool1 { get; set; }
        public string Tool2 { get; set; }
    }
    public class RecordOutXi
    {
        public string ID { get; set; }
        public string PlanID { get; set; }
        public string ItemID { get; set; }
        public double SLOK { get; set; }
        public double SLNG { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? SXDate1 { get; set; }
        public DateTime? SXDate2 { get; set; }
        public string NextRecordID { get; set; }
        public string PreRecordID { get; set; }
        public DateTime InputDate { get; set; }
        public string Type { get; set; }
        public string Tool1 { get; set; }
        public string Tool2 { get; set; }
    }
    public class RecordProOUT
    {
        public string ID { get; set; }
        public string PlanID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Img { get; set; }
        public double SLOK { get; set; }
        public double SLNG { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string ToolGa { get; set; }
        public string ToolCau { get; set; }
    }
    public class RecordPro5
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string LineName { get; set; }
        public double SumOK { get; set; }
        public double? SumSC { get; set; }
        public double? SumNK { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }
        public string Job { get; set; }
        public string Type { get; set; }
    }
    public class RecordPro6
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string LineName { get; set; }
        public double? SumOK { get; set; }
        public double? SumSC { get; set; }
        public double? SumMA { get; set; }
        public double? SumRE { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }
        public string Job { get; set; }
    }
    public class RecordMaterial1
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public double Qty { get; set; }
        public string Job { get; set; }
    }
    public class RecordPro2
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string LineID { get; set; }
        public double SLOK { get; set; }
        public double SLNG { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string StepName { get; set; }
        public string PreRecord { get; set; }
        public bool OperComplete { get; set; }
        public bool CloseJob { get; set; }
        public string Note { get; set; }
        public bool? Prison { get; set; }
        public int? TimeKT { get; set; }
        public string Type { get; set; }

    }
    public class RecordPro3
    {
        public double SumOK { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }
    }
    public class RecordPro4
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string ItemImage { get; set; }
        public double SumOK { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string LineID { get; set; }
        public string PlanID { get; set; }
    }
  
    public class RecordIndex
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string LineID { get; set; }
        public double SLOK { get; set; }
        public double SLNG { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string StepName { get; set; }
        public string TagID { get; set; }
        public string Tool1 { get; set; }
        public string Tool2 { get; set; }
        public string NextRecID { get; set; }
        public string PrevRecID { get; set; }

    }
}
