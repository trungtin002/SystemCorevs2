namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DetailPTMAuto")]
    public partial class DetailPTMAuto
    {
        [Key]
        [Column(Order = 0)]
        public string IDKH { get; set; }
        [Key]
        [Column(Order = 1)]
        public long IDEX { get; set; }
        [Key]
        [Column(Order =2)]
        public long IDBO { get; set; }
        public string IDBOMERP { get; set; }

    }
}
