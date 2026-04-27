namespace Model.EF
{
    using Model.View;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalBusinessTrip")]
    public partial class ProposalBusinessTrip
    {
        public long ID { get; set; }
        public string Reason { get; set; }
        public string Address { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string PerType { get; set; }
        public string PerName { get; set; }
        public string HotelPropose { get; set; }
        public int CostEstimate { get; set; }
        public string CostEstimateNote { get; set; }
        public DateTime TimeA1 { get; set; }
        public DateTime TimeA2 { get; set; }
        public string Location1 { get; set; }
        public string Location2 { get; set; }
        public string TicketClass { get; set; }
        public string ApproveName { get; set; }
        public bool Approved { get; set; }
        public DateTime? ApproveTime { get; set; }
        public string Airline1 { get; set; }
        public string Airline2 { get; set; }
        public int CostAir1 { get; set; }
        public int CostAir2 { get; set; }
        public int CostOther1 { get; set; }
        public int CostOther2 { get; set; }
        public int CostChange1 { get; set; }
        public int CostChange2 { get; set; }
        public DateTime? TimeB1 { get; set; }
        public DateTime? TimeB2 { get; set; }
        public string TicketImg1 { get; set; }
        public string TicketImg2 { get; set; }
        public string Note { get; set; }
        public string HotelInfo { get; set; }
        public string HotelDay { get; set; }
        public string HotelCost { get; set; }
    }
}
