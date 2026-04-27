using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("MoldAndProduct")]
    public class MoldAndProduct
    {
        public long ID { get; set; }
        public string MoldID { get; set; }
        public string ItemID { get; set; }
        public int Cavity { get; set; }
        public bool IsMain { get; set; }

    }
    public class MoldAndProductCreate
    {
        public string ItemID { get; set; }
        public int Cavity { get; set; }
        public bool Main { get; set; }
    }
    public class MoldAndProductDetail
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public int Cavity { get; set; }
        public bool IsMain { get; set; }
    }
}
