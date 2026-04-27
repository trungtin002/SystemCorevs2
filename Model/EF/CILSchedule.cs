using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("CILSchedule")]
    public partial class CILSchedule
    {
        [Key]
        public long Id { get; set; }
        public DateTime ActionDate { get; set; }
        public DateTime? StartTime {  get; set; }
        public DateTime? EndTime {  get; set; }
        public string Result {  get; set; }
        public string ActionUser { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public long SetId {  get; set; }
    }
    public class CILSchedule1
    {
        public string Line {  get; set; }
        public string Fatory {  get; set; }
        public string DeviceName {  get; set; }
        public long SetId { get; set; }
        public string CILPoint { get; set; }
        public string Component { get; set; }
        public int? Time { get; set; }
        public string Status { get; set; }
        public List<DateTime> ActionDate { get; set; }
        public string Freq {  get; set; }
        public List<string> Result { get; set; }
        public List<string> ActionBy { get; set; }
        public int TotalSetUp { get; set; } 
        public int TotalD {  get; set; }
        public int TotalKD { get; set; }
        public int TotalKHT { get; set; }
        public Dictionary<int, int> DailyTime { get; set; }
        public Dictionary<int, int> RealTimeByDay { get; set; }
        public List<CILSchedule3> Details { get; set; }
    }
    public class CILSchedule3
    {
        public string Result { get; set; }
        public string ActionUser { get; set; }
        public DateTime? ActionDate { get; set; }
    }
    public class CILSchedule2
    {
        public long Id { get; set; }
        public long SetId { get; set; }
        public long? DevcieId { get; set; }
        public string CILPoint { get; set; }
        public string InsStandard { get; set; }
        public string InsItem { get; set; }
        public string Method { get; set; }
        public string FileOPL { get; set; }
        public int Time { get; set; }
        public string IsStatus { get; set; }
        public DateTime ActionDate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string Tool { get; set; }
        public string Result { get; set; }
    }

    public class CILSchedule4
    {
        public long SetId { get; set; }
        public long Id { get;set; }
        public string Freq { get; set; }
        public DateTime ActionDate { get; set; }
    }
    public class CILScheduleSumaryReport
    {
        public long SetId { get; set; }
        public string Component { get; set; }
        public string ResultText { get; set; }
        public string ActionUser { get; set; }
        public string Line { get; set; }
        public string DeviceName { get; set; }
        public DateTime ActionDate { get; set; }
        public int TotalSetUp { get; set; }
        public int TotalD { get; set; }
        public int TotalKD { get; set; }
        public int TotalKHT { get; set; }
    }

}
