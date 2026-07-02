using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("M4MRequest3Lot")]
    public class M4MRequest3Lot
    {
        [Key]
        public long ID { get; set; }

        public long IDRequest { get; set; }

        public string Content { get; set; } 

        public string File { get; set; }

        public bool? Type { get; set; }

        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

    }
    public class M4MRequest3LotView
    {
        public long ID { get; set; }
        public long IDRequest { get; set; }
        public string Content { get; set; }
        public string File { get; set; }
        public bool? Type { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
