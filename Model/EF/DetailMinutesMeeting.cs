namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailMinutesMeeting")]
    public partial class DetailMinutesMeeting
    {
        [Key]
        public long ID { get; set; }
        public string UserName { get; set; }
        public DateTime DeadLine { get; set; }
        public bool Alert { get; set; }
        public bool Finished { get; set; }
    }
}
