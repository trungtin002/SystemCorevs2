using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("M4MPropose")]
    public partial class M4MPropose
    {
        public long ID { get; set; }
        public string ContentPropose {  get; set; }
        public long? PerGroupID { get; set; }
        public long RequestID { get; set; }
        public bool? AcceptQA { get; set; }
        public bool Status { get; set; }
        public string CreateBy {  get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class M4MProposeViewModel
    {
        public long ID { get; set; }
        public string ContentPropose { get; set; }
        public long? PerGroupID { get; set; }
        public string GroupName { get; set; }
        public long RequestID { get; set; }
    }
    public class M4MProposeIndex
    {
        public long ID { get; set; }
        public string ContentPropose { get; set; }
        public bool? AcceptQA { get; set; }
        public long? PerGroupID { get; set; }
        public string GroupName { get; set; }
        public long RequestID { get; set; }
        public string CreateName {  get; set; }
        public string CreateImg {  get; set; }
        public string CreateCode {  get; set; }
        public DateTime CreateDate { get; set; }
        public List<TaskViewModel> Tasks { get; set; }

    }
    public class M4MProposeExperiment
    {
        public long ID { get; set; }
        public string ContentPropose { get; set; }
        public long? PerGroupID { get; set; }
        public string GroupName { get; set; }
        public long RequestID { get; set; }
        public int Result { get; set; }
        public DateTime? FinishDate { get; set; }
        public string ProofFile {  get; set; }
    }
}
