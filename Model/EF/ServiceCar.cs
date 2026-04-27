namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ServiceCar")]
    public partial class ServiceCar
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
        public string Per1 { get; set; }
        public string Per2 { get; set; }
    }
}
