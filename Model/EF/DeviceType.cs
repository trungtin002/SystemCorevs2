namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeviceType")]
    public partial class DeviceType
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Manager { get; set; }
        public string Viewer { get; set; }
    }
}
