namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemGroup")]
    public partial class ItemGroup
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public string ProductCode { get; set; }
        public string RuleCode { get; set; }
        public string Owner { get; set; }
        public string Fast_tk_vt { get; set; }
        public string Fast_loai_vt { get; set; }
        public string Fast_tk_gv { get; set; }
        public string Fast_tk_dt { get; set; }
        public string Fast_tk_tl { get; set; }
        public string Fast_tk_spdd { get; set; }
        public string Fast_tk_cl_vt { get; set; }
    }
}
