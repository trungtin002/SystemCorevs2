using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("CRMProjectWBS")]
    public class CRMProjectWBS
    {
        public long ID { get; set; }
        public string NameWBS { get; set; }
        public string ListProject {  get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string SharedTo { get; set; }

        [NotMapped]
        public string CreatorImage { get; set; }
        
        [NotMapped]
        public int TotalMold { get; set; }
        
        [NotMapped]
        public int TotalPart { get; set; }
        
        [NotMapped]
        public int TotalProject { get; set; }
    }
}
