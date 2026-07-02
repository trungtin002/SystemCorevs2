using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("AssetMove")]
    public class AssetMove
    {
        public long ID { get; set; }
        public string AssetID { get; set; }
        public string Location1 { get; set; }
        public string Location2 { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string Owner { get; set; }
        public bool Comfirm { get; set; }
        public DateTime? ComfirmDate { get; set; }
        public bool IsMoveOutGate { get; set; }
        public bool? GuardApproveOut { get; set; }
        public DateTime? GuardOutDate { get; set; }
        public string GuardOutBy { get; set; }
        public bool? GuardApproveIn { get; set; }
        public DateTime? GuardInDate { get; set; }
        public string GuardInBy { get; set; }
    }
}
