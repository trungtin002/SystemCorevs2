namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderImage")]
    public partial class FolderImage
    {
        public long ID { get; set; }        
        public string Name { get; set; }
        public string Edited { get; set; }
        public int WidthDefault { get; set; }
    }
}

