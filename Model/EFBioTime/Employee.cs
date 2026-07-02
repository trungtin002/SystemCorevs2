using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.Pkcs;

namespace Model.EFBioTime
{

    public class Employee
    {

        public string Id { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Department { get; set; }
        public int DepartmentId { get; set; }
        public string Position { get; set; }
        public int PositionId { get; set; }
        public string CreateTime { get; set; }
        public System.DateTime? AcceptanceDate { get; set; }
        public string WorkForm { get; set; }

    }
}
