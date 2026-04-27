namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GRNCost")]
    public partial class GRNCost
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long GRNID { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string GrnNum { get; set; }
        public string FrtAllocType { get; set; }
        public string FreightVendNum { get; set; }
        public string FrtAllocMethod { get; set; }
        public double FrtAllocPercent { get; set; }
        public string DerFrtVendCurrCode { get; set; }
        public int EstFreightAmt { get; set; }
        public int ActFreightAmt { get; set; }
        public string DutyAllocType { get; set; }
        public string DutyVendNum { get; set; }
        public string DutyAllocMethod { get; set; }
        public double DutyAllocPercent { get; set; }
        public string DerDutyVendCurrCode { get; set; }
        public int EstDutyAmt { get; set; }
        public int ActDutyAmt { get; set; }
        public string BrkAllocType { get; set; }
        public string BrokerageVendNum { get; set; }
        public string BrkAllocMethod { get; set; }
        public double BrkAllocPercent { get; set; }
        public string DerBrkVendCurrCode { get; set; }
        public int EstBrokerageAmt { get; set; }
        public int ActBrokerageAmt { get; set; }
        public string InsAllocType { get; set; }
        public string InsVendNum { get; set; }
        public string InsAllocMeth { get; set; }
        public double InsAllocPercent { get; set; }
        public string DerInsVendCurrcode { get; set; }
        public int EstInsuranceAmt { get; set; }
        public int ActInsuranceAmt { get; set; }
        public string LocFrtAllocType { get; set; }
        public string LocFrtVendNum { get; set; }
        public string LocFrtAllocMeth { get; set; }
        public double LocFrtAllocPercent { get; set; }
        public string DerLocFrtVendCurrCode { get; set; }
        public int EstLocalFreightAmt { get; set; }
        public int ActLocalFreightAmt { get; set; }
        public bool Status { get; set; }

    }
}

