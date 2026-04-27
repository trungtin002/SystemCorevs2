
namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalSCar")]
    public partial class ProposalSCar
    {
        public long ID { get; set; }
        public string Reason { get; set; }
        public string Contact { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public long IDCar { get; set; }
        public string Route { get; set; }
        public string Route1 { get; set; }
        public string Goods { get; set; }
        public bool Approval1 { get; set; }
        public bool Approval2 { get; set; }
        public string Approval1Name { get; set; }
        public string Approval2Name { get; set; }
        public DateTime? Approval1Date { get; set; }
        public DateTime? Approval2Date { get; set; }
        public bool Status { get; set; }
    }
}

