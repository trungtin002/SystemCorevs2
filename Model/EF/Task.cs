using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Task")]
    public partial class Task
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime? FinishDate { get; set; }
        public bool Finish { get; set; }
        public string Owner { get; set; }
        public DateTime Deadline { get; set; }
        public bool Refuse { get; set; }
        public bool Canceled { get; set; }
        public string Note { get; set; }
        public int Rate { get; set; }
        public long? IDPro { get; set; }
        public long? IDPar { get; set; }
        public long? IDDep { get; set; }
        public long? IDKey { get; set; }
        public DateTime? StartDate { get; set; }
        public string LogDL { get; set; }
        public int Type { get; set; }
        public int Proportion { get; set; }
        public string File1 { get; set; }
        public string File2 { get; set; }
        public string Review { get; set; }
        public int Imqualified { get; set; }
        public bool Paused { get; set; }
        public long? LinkID { get; set; }
        public long? LinkID2 { get; set; }
        public string LinkType { get; set; }
        public string LinkType2 { get; set; }
        public string Tag { get; set; }
        public string ShowReport { get; set; }
    }
    public class TaskViewModel
    {
        public long Id { get; set; }
        public string Content { get; set; }
        public string Owner { get; set; }
        public DateTime? ExecuteDate { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
