using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Model.EF
{
    [Table("MoldMaintenance")]
    public class MoldMaintenance
    {
        public long ID { get; set; }
        public string MoldID { get; set; }
        public string MoveComfirm { get; set; }
        public DateTime? DateMove { get; set; }
        public DateTime? DateReceipt{ get; set; }
        public string TicketFinish {  get; set; }
        public string ComfirmBy { get; set; }
        public DateTime? ComfirmDate { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
    }
    public class MoldMaintenanceUpdate
    {
        public long ID { get; set; }
        public string MoldID { get; set; }
        public DateTime? DateReceipt { get; set; }
        public HttpPostedFileBase TicketFinish { get; set; }
        public string ComfirmBy { get; set; }
        public DateTime? ComfirmDate { get; set; }
    }
}
