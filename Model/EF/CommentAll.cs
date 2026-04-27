namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CommentAll")]
    public partial class CommentAll
    {
        public long ID { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public string Type { get; set; }
        public string TypeID { get; set; }
        public string UserLike { get; set; }
        public bool Status { get; set; }       
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime EditDate { get; set; }
    }
    [NotMapped]
    public class ViewMore : CommentAll
    {
        public bool Like { get; set; }
        public int CountLike { get; set; }
    }
    public partial class CommentView
    {
        public long ID { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public string UserLike { get; set; }
        public bool Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime EditDate { get; set; }
        public string Image { get; set; }
        public bool Ilike { get; set; }
        public DateTime CreateDate { get; set; }
    }
}

