using Org.BouncyCastle.Crypto.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("MoldRepair")]
    public class MoldRepair
    {
        public long ID { get; set; }
        public string MoldID { get; set; }
        public string Problem { get; set; }
        public string Content { get; set; }
        public string TicketRequire { get; set; }
        public DateTime? DateMove { get; set; }
        public DateTime? DateReceipt { get; set; }
        public string TicketFinish { get; set; }
        public string ComfirmBy {  get; set; }
        public DateTime? ComfirmDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
