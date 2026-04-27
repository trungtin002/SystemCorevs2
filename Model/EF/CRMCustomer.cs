namespace Model.EF
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("CRMCustomer")]
    public partial class CRMCustomer
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string CodeERP { get; set; }
        public string Email { get; set; }
        public string TaxCode { get; set; }
        public string Logo { get; set; }
    }
    public class Customer01
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CodeERP { get; set; }
        public string FullName { get; set; }
        public string Logo { get; set; }
    }
}

