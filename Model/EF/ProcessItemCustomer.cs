namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProcessItemCustomer")]
    public partial class ProcessItemCustomer
    {
        [Key]
        public int ID { get; set; }
        public string Item { get; set; }
        public string ItemName { get; set; }
        public string Customer { get; set; }
        public string CustomerName  { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    [NotMapped]
    public class ProcessItemCustomer1 : ProcessItemCustomer
    {
        public string NameCustomer { get; set; }
    }
}
