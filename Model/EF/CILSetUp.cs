using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("CILSetUp")]
    public partial class CILSetUp
    {
        [Key]   
        public long ID { get; set; }
        public string CILPoint {  get; set; }
        public string IsStatus { get; set; }
        public string InsStandard {  get; set; }
        public string InsItem { get; set; }
        public string Method { get; set; }
        public string Tool { get; set; }
        public int Time { get; set; }
        public string Freq {  get; set; }
        public string FileOPL { get; set; }
        public bool IsActive { get; set; }
        public long? DeviceId {  get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public bool Approve1 {  get; set; }
        public string ApproveUser1 { get; set; }
        public DateTime? ApproveDate1 { get; set; }
        public bool Approve2 { get; set; }
        public string ApproveUser2 {  get; set; }
        public DateTime? ApproveDate2 { get;set; }
        public string ModifyBy {  get; set; }
        public DateTime? ModifyDate { get; set; }
        
    }
}
