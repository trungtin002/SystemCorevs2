using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class Employee1
    {
        public string Id{ get; set; }
        public string Name{ get; set; }
        public string Department { get; set; }
        public DateTime? AcceptanceDate { get; set; }
        public string WorkForm {  get; set; }
    }
}
