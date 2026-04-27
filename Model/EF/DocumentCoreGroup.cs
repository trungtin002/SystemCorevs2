namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DocumentCoreGroup")]
    public partial class DocumentCoreGroup
    {
        public long ID { get; set; }
        public string Type1 { get; set; }
        public string Type2  { get; set; }
        public string Type3 { get; set; }
        public string Group1 { get; set; }
        public string Group2 { get; set; }
        public string Group3 { get; set; }
        public string Name { get; set; }
        public string Permission1 { get; set; }
        public string Permission2 { get; set; }
        public string Permission3 { get; set; }
        public bool ViewAll { get; set; }
        public string VT { get; set; }
        public string VD { get; set; }
       
    }
}
