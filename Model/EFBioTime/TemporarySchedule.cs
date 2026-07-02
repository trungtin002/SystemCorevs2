using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EFBioTime
{
    public class TemporarySchedule
    {
        public int Id {  get; set; }
        public string Alias { get; set; }
        public string AliasId { get; set; }
        public int EmployeeId {  get; set; }
        public string AttDate { get; set; }
    }
}
