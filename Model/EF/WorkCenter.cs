namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("WorkCenter")]
    public partial class WorkCenter
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
        public string Person { get; set; }
        public string Planner { get; set; }
        public string Viewer { get; set; }
        public string GroupID { get; set; }
        public string GroupName { get; set; }
        public bool Status { get; set; }
        public int ClampingForce { get; set; }
        public string POSperID { get; set; }
        public string POSperID2 { get; set; }
        public string Leader { get; set; }
    }
}
