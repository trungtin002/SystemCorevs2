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
}
