using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Project")]
    public partial class Project
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long IDPar { get; set; }
        public int Status { get; set; }
        public string Customer { get; set; }
        public int Published { get; set; }
        public int TotalMold { get; set; }
        public int TotalPart { get; set; }
        public long? IDCus { get; set; }
        public string ListItem { get; set; }
        public string TypeP { get; set; }
        public string Code { get; set; }
    }
    public class ProductView2
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Img { get; set; }
        public string Group { get; set; }
    }
    public class ProjectTask
    {
        public long ID { get; set; }
        public string TaskName { get; set; }
        public string Assigned { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long? IDPar { get; set; }
        public bool IsParent { get; set; }   
    }
    public class ProjectKey
    {
        public long ID { get; set; }
        public string TaskName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public long? IDPar { get; set; }
        public string TypeP { get; set; }
    }
    public class DashboardDto
    {
        public int Tong { get; set; }
        public int HoanThanh { get; set; }
        public int DangThucHien { get; set; }
        public int Hold { get; set; }
        public int Delay { get; set; }
        public int AtRisk { get; set; }

        public int TotalMold { get; set; }
        public int MoldDone { get; set; }
        public int MoldDoing { get; set; }

        public int TotalPart { get; set; }
        public int PartDone { get; set; }
        public int PartDoing { get; set; }

        public List<PICDto> PICs { get; set; }
    }

    public class PICDto
    {
        public string Department { get; set; }
        public string PIC { get; set; }
        public int TotalTask { get; set; }
    }
    public class ProjectReportVM
    {
        public long ID { get; set; }

        public string Customer { get; set; }
        public string ProjectName { get; set; }
        public string ProjectLead { get; set; }

        public int MoldCount { get; set; }
        public int PartCount { get; set; }

        public DateTime EndDate { get; set; }
        public DateTime? KickOff { get; set; }
        public DateTime? DFMCAE { get; set; }
        public DateTime? CompleteMold { get; set; }
        public DateTime? T0 { get; set; }
        public DateTime? SOP { get; set; }
        public string KickOffStr => KickOff?.ToString("dd-MMM-yy");
        public string DFMCAEStr => DFMCAE?.ToString("dd-MMM-yy");
        public string CompleteMoldStr => CompleteMold?.ToString("dd-MMM-yy");
        public string T0Str => T0?.ToString("dd-MMM-yy");
        public string SOPStr => SOP?.ToString("dd-MMM-yy");

        // Trạng thái tiến độ (optional)
        public string ProgressStatus
        {
            get
            {
                if (EndDate < DateTime.Now) return "Delayed";
                if ( (EndDate - DateTime.Now).TotalDays <= 30) return "At Risk";
                return "On Track";
            }
        }
    }
}
