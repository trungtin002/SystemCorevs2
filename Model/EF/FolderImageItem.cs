namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("FolderImageItem")]
    public partial class FolderImageItem
    {
        public long ID { get; set; }
        public long FolderID { get; set; }
        public string Name { get; set; }
        public string Link { get; set; }
    }
}

