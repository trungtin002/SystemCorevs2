namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Personal")]
    public partial class Personal
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public long GroupID { get; set; }
        public string GroupID2 { get; set; }
        public string Tag { get; set; }
        public bool Status { get; set; }
        public string Position { get; set; }
        public bool? Sex { get; set; }
        public DateTime? Birthday { get; set; }
        public string CMNDCode { get; set; }
        public DateTime? CMNDDate { get; set; }
        public long IDPosition { get; set; }
        public long? IDRecuiment { get; set; }
        public long CMNDPlace { get; set; }
        public long AcademicLevel { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndTryDate { get; set; }
        public string Nation { get; set; }
        public string Address { get; set; }
        public long City { get; set; }
        public string Phone { get; set; }
        public string BHXHCode { get; set; }
        public DateTime? BHXHCloseDate { get; set; }
        public DateTime? BHXHReceiveDate { get; set; }
        public DateTime? BHXHReturnDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string ReasonQuit { get; set; }
        public string Presenter { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime? CreateDate { get; set; }
        public string ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string Specialize { get; set; }
        public string InfoHotline { get; set; }
        public string TaxCode { get; set; }
        public double? AllowedYear { get; set; }
        public string Image { get; set; }
        public string Factory { get; set; }
        public string BreakMode { get; set; }
        public bool OnlyYear { get; set; }
        public string Email { get; set; }
        public string Address2 { get; set; }
        public int Type { get; set; }
        public DateTime? AllowedYearUpdate { get; set; }
        public string CMNDCode2 { get; set; }
        public DateTime? CMNDDate2 { get; set; }
        public long? CMNDPlace2 { get; set; }
        public string Type2 { get; set; }
        public string Type3 { get; set; }
        public string HistoryUpdate { get; set; }
        public string Warning { get; set; }
        public string WarningNote { get; set; }
    }
    public class PersionalAPI
    {
        public string ID { get; set; }
        public string Username { get; set; }
        public string NameDept { get; set; }
        public string NamePosition { get; set; }
        public string Name { get; set; }
        public string Tag { get; set; }
        public bool Status { get; set; }
        public bool? Sex { get; set; }
        public DateTime? Birthday { get; set; }
        public string Nation { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Image { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
    }
    public class PersonalCalendar
    {
        public long ID { get; set; }
        public string Reason { get; set; }
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }
        public int Type { get; set; }
    }
    public class PersonalSep2
    {
        public string ID { get; set; }
        public string Name { set; get; }
        public string ImgPer { get; set; }
        public string DepPer { get; set; }
        public string username { get; set; }
        public string usercode { get; set; }
    }
}
