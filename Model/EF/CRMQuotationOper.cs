namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMQuotationOper")]
    public partial class CRMQuotationOper
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public bool Status { get; set; }
        public int OrderBy { get; set; }
        public string SuperUser { get; set; }
        public string Owner1 { get; set; }
        public string Owner2 { get; set; }
        public string Owner3 { get; set; }
        public string Owner4 { get; set; }
    }
}

