using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("CRMVisitCus")]
    public class CRMVisitCus
    {
        public long ID { get; set; }
        public long CustomerID { get; set; }
        public DateTime VisitTime { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string Location {  get; set; }
        public string PIC { get; set; }
        public string OrientedGroup {  get; set; }
        public string InfoCus { get; set; }
        public string ContentVisit { get; set; }
        public string AttendVisit { get; set; }
        public string TypeGift { get; set; }
        public int QuantityGift { get; set; }
        public int Frequency { get; set; }
        public string Note { get; set; }
        public string CreateBy {  get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class CRMVisitCus1
    {
        public long ID { get; set; }
        public long CustomerID { get; set; }
        public DateTime VisitTime { get; set; }
        public string TimeTo { get; set; }
        public string TimeFrom { get; set; }
        public string Location { get; set; }
        public string PIC { get; set; }
        public string OrientedGroup { get; set; }
        public string InfoCus { get; set; }
        public string ContentVisit { get; set; }
        public string AttendVisit { get; set; }
        public string TypeGift { get; set; }
        public int QuantityGift { get; set; }
        public int Frequency { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }
    public class CRMVisitCus2
    {
        public long ID { get; set; }
        public string CusName { get; set; }
        public DateTime VisitTime { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string Location { get; set; }
        public string PICImage { get; set; }
        public string PIC{ get; set; }
        public string PICID{ get; set; }
        public string PICFullName { get; set; }
        public string ContentVisit { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
