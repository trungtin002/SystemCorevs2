namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TodoList")]
    public partial class TodoList
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public string Priority { get; set; }
        public string User { get; set; }
        public bool Done { get; set; }
        public bool Status { get; set; }
        public bool Important { get; set; }
        public string CreateBy { get; set; }
        public string EditBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime EditDate { get; set; }
        public long? LinkID { get; set; }
        public string LinkType { get; set; }
    }
    [NotMapped]
    public class TodoList1
    {
        public string Img { get; set; }
    }
    public class TodoListB
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CreateBy { get; set; }
        public bool Done { get; set; }
        public bool Important { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
