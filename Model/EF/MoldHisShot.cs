using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("MoldHisShot")]
    public class MoldHisShot
    {
        public long ID { get; set; }
        public string ItemID {  get; set; }
        public string MoldID { get; set; }  
        public int Quantity { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
    public class MoldHisShotIndex
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string MoldID { get; set; }
        public int Quantity { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
