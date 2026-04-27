using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("Notification")]
    public class Notification03
    {
        public long ID { get; set; }
        public string Message { get; set; }
        public string UserID { get; set; }
        public DateTime NoteDate { get; set; }
        public string LinkAct { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
    }
}
