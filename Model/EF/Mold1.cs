using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("Mold1")]
    public class Mold1
    {
        public string ID { get; set; }
        public string Code { get; set; }
        public long CustomerID { get; set; }
        public string Manufacture { get; set; }
        public string Own { get; set; }
        public DateTime? ProductionDate { get; set; }
        public string Size { get; set; }
        public int? Volume { get; set; }
        public int Cavity { get; set; }
        public int? Level { get; set; }
        public int ShotWarranty { get; set; }
        public int ShotMaintance { get; set; }
        public int ShotMCur {  get; set; }
        public int ShotWCur {  get; set; }
        public int? ShotOld {  get; set; }
        public DateTime CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }

    }
    public class MoldIndex
    {
        public string ID { get; set; }
        public string NameMold { get; set; }
        public long CustomerID { get; set; }
        public string Customer {  get; set; }
        public string CodeERP { get; set; }
        public string Manufacture { get; set; }
        public int ShotWarranty { get; set; }
        public int ShotWar{ get; set; }
        public int ShotMaintenance{ get; set; }
        public int ShotMain { get; set; }
        public int? ShotOld { get; set; }
        public int Cavity { get; set; }
        public string Status { get; set; }
        public string ItemMolds { get; set; }
        public bool IsMain { get; set; }
        public DateTime? ProductionDate { get; set; }
    }
    public class MoldReport
    {
        public int? MoldNormal { get; set; }
        public int? OverMain { get; set; }
        public int? NearOverMain { get; set; }
        public int? RepairDoing { get; set; }
        public int? MainDoing { get; set; }
        public int? TotalMainMonth { get; set; }
        public int? TotalRepairMonth { get; set; }
    }
    public class ItemMold
    {
        public string item { get; set; }
        public decimal QtyCompleted { get; set; }
    }
}
