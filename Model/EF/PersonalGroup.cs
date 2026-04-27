namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PersonalGroup")]
    public partial class PersonalGroup
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public long? ParentID { get; set; }
        public string CostID { get; set; }
        public string Sep0 { get; set; }
        public string Sep1 { get; set; }
        public string Sep2 { get; set; }
        public string Sep3 { get; set; }
        public string Sep4 { get; set; }
        public string ChildrenID { get; set; }
        public string QL1 { get; set; }
        public string QL2 { get; set; }
        public string QL3 { get; set; }
        public string QL4 { get; set; }
        public string QL5 { get; set; }
    }
}
