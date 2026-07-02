using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("DefectHandling")]
    public class DefectHandling
    {
        public long ID { get; set; }
        public string DeviceName { get; set; }
        public long? FixRequestID { get; set; }
        public string Description { get; set; }
        public int DefectType { get; set; }  
        public string ImageDefect { get; set; }
        public string Factory { get; set; }
        public string SolutionDes { get; set; }
        public string Status { get; set; }
        public string ImageComplete { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }
    }
    public class DefectHandlingIndex
    {
        public long ID { get; set; }
        public long GroupID { get; set; }
        public string DeviceName { get; set; }
        public long? FixRequestID { get; set; }
        public int DefectType { get; set; }
     
        public string Factory { get; set; }
        public string ModifyBy { get; set; }
        public string ModifyImage { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string CreateImage { get; set; }
        public string CreateBy { get; set; }
        public string CreateName { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? FixRequestCompleted { get; set; }
    }
    public class DefectHandlingDashBoard
    {
            public long GroupID { get; set; }
            public string GroupName { get; set; }
            public int TotalDefects { get; set; }           
            public double AvgDefectsPerPerson { get; set; } 
            public int SafetyDefects { get; set; }          
            public int QualityDefects { get; set; }         
            public double OpenDefectRate { get; set; }      
            public int OpenDefectOver30Days { get; set; }   
        
    }
    public class DefectHandlingChart 
    {
        public string Label { get; set; }
        public int Value { get; set; }
    }
}
