using System;
using System.ComponentModel.DataAnnotations.Schema;


namespace Model.EF
{
    [Table("CRMCustomerNDA")]
    public class CRMCustomerNDA
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Description { get; set; }
        public string LinkFile { get; set; }
        public long CustomerID { get; set; }
    }
}
