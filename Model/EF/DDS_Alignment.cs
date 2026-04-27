namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class DDS_Alignment
    {
        public long ID { get; set; }
        public long ParentID { get; set; }
        public string Factory { get; set; }
        public DateTime Date { get; set; }
        public string Topic { get; set; }
        public string Description { get; set; }
        public string Attendees { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    public partial class DDS_Alignment1
    {
        public long ID { get; set; }
        public long ParentID { get; set; }
        public string Factory { get; set; }
        public DateTime Date { get; set; }
        public string Topic { get; set; }
        public string Description { get; set; }
        public string Attendees { get; set; }
        public string EditBy { get; set; }

    }
}
