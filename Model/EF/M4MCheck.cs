using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("M4MCheck")]
    public partial class M4MCheck
    {
        public long ID { get; set; }
        public bool? CheckQuestion {  get; set; }
        public long QuestionID {  get; set; }
        public long RequestID {  get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string ModifyBy { get; set; }
 
    }
    public class M4MCheck1
    {
        public long QuestionId { get; set; }
        public bool YesNo { get; set; }
    }
}
