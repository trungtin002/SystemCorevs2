namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("MoldInfo")]
    public partial class MoldInfo
    {
        public string ID { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Size { get; set; }
        public double Weight { get; set; }
        public string Product { get; set; }
        public string Material { get; set; }
        public string InjectionMachine { get; set; }
        public int Cavity { get; set; }
        public string Customer { get; set; }
        public string Method { get; set; }
        public string LinkDesign { get; set; }
        public string LinkProgram { get; set; }
        public int Year { get; set; }
        public bool Status { get; set; }
    }
}

