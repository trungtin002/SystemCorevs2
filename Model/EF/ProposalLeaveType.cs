namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProposalLeaveType")]
    public partial class ProposalLeaveType
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Stt { get; set; }
        public string Color { get; set; }
    }
}

