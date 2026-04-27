using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("LogHistory")]
    public partial class LogHistory
    {
        public long ID { get; set; } 
        public string Type { get; set; }  
        public string TypeID { get; set; }  
        public string ColumnName { get; set; } 
        public string OldValue { get; set; }   
        public string NewValue { get; set; }   
        public string UpdateBy { get; set; }   
        public DateTime UpdateDate { get; set; } 

    }
    public class LogHistory1
    {
        public long ID { get; set; }
        public string ColumnName { get; set; }
        public long ContractId { get; set; }
        public int ContractCode { get; set; }
        public string Customer { get; set; }
        public string UpdateBy { get; set; }
        public string ImageUser { get; set; }
        public string FullName { get; set; }
        public DateTime CreateDate {  get; set; }
        public DateTime UpdateDate { get; set; }
        public string UpdateContent { get; set; }
        public string OldContent { get; set; }
    }
}
