using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("DetailPInOutCus")]
    public class DetailPInOutCus
    {
        public long ID{ get; set; }
        public long PID { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string CCCDNumber { get; set; }
        public string VehicleNumber {  get; set; }
        public DateTime? InTimeReal {  get; set; }
        public DateTime? OutTimeReal { get;set; }
        public string ComfirmInBy {  get; set; }
       
        public string ComfirmOutBy { get; set; }
        public string IDCard { get; set; }
        public string Note { get; set; }
        public bool IsBack {  get; set; }
    }
    public class DetailPInOutCusUpdate
    {
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string CCCDNumber { get; set; }
        public string VehicleNumber { get; set; }
        public string Note { get; set; }
        
    }
    public class DetailPInOutCusComfirm
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string CCCDNumber { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime? InTimeReal { get; set; }
        public DateTime? OutTimeReal { get; set; }
        public string ComfirmInBy { get; set; }
        public string ComfirmInName { get; set; }
        public string ComfirmInPosition { get; set; }
        public string ComfirmOutBy { get; set; }
        public string ComfirmOutName{ get; set; }
        public string ComfirmOutPosition { get; set; }
        public string Note { get; set; }
    }
}
