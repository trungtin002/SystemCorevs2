namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Vendor")]
    public partial class Vendor
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Mail { get; set; }
        public string AccountCode { get; set; }
        public string BankCode { get; set; }
        public string BankAddress { get; set; }
        public string Category { get; set; }
        public int? PaymentTerm { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public string ModifyBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }
        public bool Status { get; set; }
        public string Term { get; set; }
        public string Currency { get; set; }
        public string Address2 { get; set; }
        public string Country { get; set; }
        public string ISONote { get; set; }
        public DateTime? ISODate { get; set; }
        public string TaxFree { get; set; }
    }
}
