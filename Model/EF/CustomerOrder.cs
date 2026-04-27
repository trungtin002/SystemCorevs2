namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CustomerOrder")]
    public partial class CustomerOrder
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Description { get; set; }
        public long CusID { get; set; }
        public string CurrencyID { get; set; }        
        public string Status { get; set; }
        public string TermsID { get; set; }
        public string TermsNote { get; set; }
        public DateTime OrderDate { get; set; }
        public string ContractID { get; set; }
        public bool Approval1 { get; set; }
        public string ApprovalName1 { get; set; }
        public DateTime? ApprovalDate1 { get; set; }
        public string ERPID { get; set; }
        public string History { get; set; }

    }
}

