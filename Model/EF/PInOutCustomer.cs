using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.EF
{
    [Table("PInOutCustomer")]
    public class PInOutCustomer
    {
        public long ID { get; set; }
        public string Purpose { get; set; }
        public string CompanyName { get; set; }
        public string PlaceReception { get; set; }
        public string TypeCustomer { get; set; }
        public DateTime? ApproveDate { get; set; }
        public bool? ApproveTBP { get; set; }
        public string ApproveBy {  get; set; }
        public string ApproveNote {  get; set; }
        public int? QtyPerson {  get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public string LinkType {  get; set; }
        public string LinkID { get; set; }
        public string CreateBy {  get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsGoods { get; set; }
        public string OrtherPurpose {  get; set; }
        public string ImageGoods {  get; set; }
        public string Description {  get; set; }
        public string DescriptionGoods { get; set; }
    }
    public class PInOutCustomerIndex
    {
        public long ID { get; set; }
        public string CreateName {  get; set; }
        public string CreateDep {  get; set; }
        public long CreateDepId {  get; set; }
        public string CreateImage{  get; set; }
        public string CreateBy {  get; set; }
        public DateTime CreateDate { get; set; }
        public string Purpose { get; set; }
        public string CompanyName { get; set; }
        public int? QtyPerson { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public bool? ApproveTBP { get; set; }
        public string Description { get; set; }
    }
    public class PInOutCustomerComfirm
    {
        public long ID { get; set; }
        public long PID { get; set; }
        public string CreateName { get; set; }
        public string CreateDep { get; set; }
        public string CreatePhoneNumber { get; set; }
        public string PlaceReception { get; set; }
        public string CompanyName { get; set; }
        public string NameCus { get; set; }
        public string PhoneNumber { get; set; }
        public string CCCD { get; set; }
        public string VehicleNumber { get; set; }
        public string Note { get; set; }
        public string IDCard { get; set; }
        public string Description { get; set; }
        public string ImageGoods { get; set; }
        public int? QtyPerson { get; set; }
        public bool IsGoods { get; set; }
        public string DescriptionGoods { get; set; }
        public int CountBack { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public DateTime? TimeInReal { get; set; }
        public DateTime? TimeOutReal { get; set; }
    }

    public class PInOutCustomerReport
    {
        public long ID { get; set; }
        public long PID { get; set; }
        public string Purpose { get; set; }
        public string CreateName { get; set; }
        public string CreateImg { get; set; }
        public string CreateDep { get; set; }
        public long CreateDepId { get; set; }
        public DateTime CreateDate { get; set; }
        public string PlaceReception { get; set; }
        public string CompanyName { get; set; }
        public string NameCus { get; set; }
        public string TypeCustomer { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public DateTime? TimeInReal { get; set; }
        public DateTime? TimeOutReal { get; set; }
    }
}
