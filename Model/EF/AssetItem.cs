using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Model.EF
{
    [Table("AssetItem")]    
    
    public class AssetItem
    {
        [Key]
        public long ID { get; set; }

        public string ItemID { get; set; }

        public string Reason { get; set; }

        public int? Cost { get; set; }

        public string CreateBy { get; set; }

        public DateTime? CreateDate { get; set; }

        public string AssetID { get; set; }
    }
    public class AssetItemViewModel
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Reason { get; set; }
        public int? Cost { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string AssetID { get; set; }
    }
}
