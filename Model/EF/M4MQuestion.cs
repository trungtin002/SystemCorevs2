using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("M4MQuestion")]
    public partial class M4MQuestion
    {
        public long ID { get; set; }
        public string Question {  get; set; }
        public long PerGroupID { get; set; }
        public bool Status {  get; set; }
        public string CreateBy {  get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? StopDate { get; set; }
    }
    public partial class M4MQuestion1
    {

        public long ID { get; set; }
        public long? RequestId {  get; set; }
        public string Question { get; set; }
        public string GroupName { get; set; }
        public long PerGroupID { get; set; }  
        public bool? Status { get; set; }
        public bool? Check { get; set; }
    }
    public partial class M4MQuestionIndex
    {
        public long ID { get; set; }
        public long? GroupId { get; set; }
        public string Question { get; set; }
        public string GroupName { get; set; }
        public bool Status { get; set; }
        public string CreateName { get; set; }
        public string CreateBy { get; set; }
        public string CreateImage { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? StopDate { get; set; }
    }
}
