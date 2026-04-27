namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProjectProduct")]
    public partial class ProjectProduct
    {
        public long ID { get; set; }
        public string IDPro { get; set; }
        public string IDItem { get; set; }

        
    }

}
