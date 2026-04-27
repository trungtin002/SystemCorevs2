namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Question")]
    public partial class Question
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CreateBy { get; set; }
        public long CateID { get; set; }
        public int Point { get; set; }
        public string RightNo { get; set; }
        public bool Status { get; set; }

    }
}
