namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DocumentCoreComment")]
    public partial class DocumentCoreComment
    {
        public long ID { get; set; }
        public long IDDC { get; set; }
        public long IDDept { get; set; }
        public string Owner { get; set; }
        public string Comment { get; set; }
        public bool? Approve { get; set; }
        public DateTime? ModifyDate { get; set; }
       
    }
    public partial class DocumentCoreCommentIndex
    {
        public long ID { get; set; }
        public long IDDC { get; set; }
        public long IDDept { get; set; }
        public string Owner { get; set; }
        public string OwnerImg { get; set; }
        public string DeptName { get; set; }
        public string Comment { get; set; }
        public bool? Approve { get; set; }
        public bool? Approve1 { get; set; }
        public bool? Approve2 { get; set; }
        public bool? Approve3 { get; set; }
        public DateTime? ModifyDate { get; set; }

    }
}
