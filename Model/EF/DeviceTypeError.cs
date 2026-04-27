namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DeviceTypeError")]
    public partial class DeviceTypeError
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string TypeID { get; set; }
    }
}
