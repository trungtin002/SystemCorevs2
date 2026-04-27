namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ContractSign")]
    public partial class ContractSign
    {
        public long ID { get; set; }       
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime DateDL { get; set; }
        public long CusID { get; set; }
        public int ContractForm { get; set; }
        public int ContractType { get; set; }
        public string DetailOther { get; set; }
        public string DetailTransation { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal ContractValue { get; set; }
        public int DurationYear { get; set; }
        public int RiskLevel { get; set; }
        public string MonetaryUnit { get; set; }
        public string PaymentCondition { get; set; }
        public bool ChangeContract { get; set; }
        public string NumberOld { get; set; }
        public string DetailOld { get; set; }
        public string ContractTerms { get; set; }
        public string MainRisks { get; set; }
        public string LinkFile { get; set; }
        public int Code {  get; set; }
        public string Approve1Name { get; set; }
        public bool? Approve1 { get; set; }
        public string Note1 {  get; set; }
        public DateTime? Approve1Date { get; set; }
        public string Approve2Name { get; set; }
        public bool? Approve2 { get; set; }
        public string Note2 { get; set; }
        public DateTime? Approve2Date { get; set; }
        public string Approve3Name { get; set; }
        public bool? Approve3 { get; set; }
        public string Note3 { get; set; }
        public DateTime? Approve3Date { get; set; }
        public string Approve4Name { get; set; }
        public bool? Approve4 { get; set; }
        public string Note4 { get; set; }
        public DateTime? Approve4Date { get; set; }

        
        public string LinkFile0 { get; set; }
        public string LinkFile1 { get; set; }
        public string LinkFile2 { get; set; }
        public string LinkFile3 { get; set; }
        public string LinkFile4 { get; set; }
        public string LinkFile5 { get; set; }
        public string LinkFile6 { get; set; }
        public string LinkFile7 { get; set; }
        public string LinkFile8 { get; set; }
        public string Status { get; set; }

    }
    public class ContractSignIndex
    {
        public long ID { get; set; }
        public string PerID { get; set; }
        public string PerImg { get; set; }
        public string PerName { get; set; }
        public int Code { get; set; }
        public DateTime CreateDate { get; set; }
        public long CusID { get; set; }
        public string CusName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool? Approve1 { get; set; }
        public string Approve1Name { get; set; }
        public bool? Approve2 { get; set; }
        public string Approve2Name { get; set; }

        public bool? Approve3 { get; set; }
        public string Approve3Name { get; set; }

        public bool? Approve4 { get; set; }
        public string Approve4Name { get; set; }

        public string tinhtrang { get; set; }
        public string LinkFile0 { get; set; }

    }
    public class ContractSignEmail
    {
        public long ID { get; set; }
        public string UserName {  get; set; }
        public string CCEmail { get; set; }
        public string App1Email { get; set; }
        public string App2Email { get; set; }
        public string App3Email { get; set; }   
        public string App4Email { get; set; }
        public string Approve1Name { get; set; }
        public string Approve2Name { get; set; }
        public string Approve3Name { get; set; }
        public string Approve4Name { get; set; }
        public string Customer { get; set; }
        public int Code {  get; set; }
        public int TypeContract { get; set; }
        public DateTime DateDL { get; set; }
    }
}
