namespace Model.EF
{
    using Org.BouncyCastle.Asn1.Crmf;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Data.SqlTypes;

    [Table("DocumentCore")]
    public partial class DocumentCore
    {
        public long ID { get; set; }
        public string Origin { get; set; }
        public long GroupID { get; set; }
        public string Version { get; set; }
        public string ItemID { get; set; }
        public string ReasonType { get; set; }
        public string Description { get; set; }
        public string LinkFile { get; set; }
        public string Tag { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? Approve1 { get; set; }
        public DateTime? Approve1Date { get; set; }
        public string Approve1Name { get; set; }
        //chức năng Comment
        public string Note1 { get; set; }
        public string Note1By { get; set; }
        public DateTime? Note1Date { get; set; }
        public bool? Approve2 { get; set; }
        public DateTime? Approve2Date { get; set; }
        public string Approve2Name { get; set; }
        //chức năng Comment
        public string Note2 { get; set; }
        public string Note2By { get; set; }
        public DateTime? Note2Date { get; set; }
        public bool? Approve3 { get; set; }
        public DateTime? Approve3Date { get; set; }
        public string Approve3Name { get; set; }
        public string Note3 { get; set; }
        public DateTime? Note3Date { get; set; }
        public string Note3By { get; set; }
        public string ListDept { get; set; }
        public string ListPer { get; set; }
        public string ReasonDesc { get; set; }
        public string DocCode { get; set; }
        public string Status { get; set; }
        public string TypeDrawing { get; set; }

    }
    public class DocumentCoreIndex
    {
        public long ID { get; set; }
        public string GroupName { get; set; }
        public string ItemID { get; set; }
        public string ReasonType { get; set; }
        public string ReasonDesc { get; set; }
        public string Desc { get; set; }
        public string LinkFile { get; set; }
        public string Tag { get; set; }
        public string CreateBy { get; set; }
        public string CreateGroupName { get; set; }
        public string TBP { get; set; }
        public string ListDept { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? Approve1 { get; set; }
        public bool? Approve2 { get; set; }
        public bool? Approve3 { get; set; }
        public int ApproveBPLQ { get; set; }
        public string DocCode { get; set; }

    }
    //public class DocumentCoreIndex
    //{
    //    public long ID { get; set; }
    //    public string GroupName { get; set; }
    //    public string ItemID { get; set; }
    //    public string ReasonType { get; set; }
    //    public string ReasonDesc { get; set; }
    //    public string Desc { get; set; }
    //    public string LinkFile { get; set; }
    //    public string Tag { get; set; }
    //    public string CreateBy { get; set; }
    //    public string CreateGroupName { get; set; }
    //    public string CreateManagerName { get; set; }
    //    public string TBP { get; set; }
    //    public DateTime CreateDate { get; set; }
    //    public bool? Approve1 { get; set; }
    //    public bool? Approve2 { get; set; }
    //    public bool? Approve3 { get; set; }
    //    public int ApproveBPLQ { get; set; }
    //    public long? IDOfficial { get; set; }

    //}
    public class DocumentCoreReportDep
    {
        public DateTime CreateDate { get; set; }
        public DateTime PublishDate { get; set; }
        public string ReasonType { get; set; }
        public string UserName { get; set; }
        public string Dep { get; set; }
    }
    public class DocumentCoreListItem
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string GroupItem { get; set; }
        public string NameItem { get; set; }
        public string ID2 { get; set; }

    }
    public class DocumentCoreList
    {
        public long ID { get; set; }
        public long? OID { get; set; }
        public string GroupName { get; set; }
        public long? GroupID { get; set; }
        public string Desciption { get; set; }
        public string DocCode { get; set; }
        public string Version { get; set; }
        public DateTime? PromulgateDate { get; set; }
        public DateTime? ExpriedDate { get; set; }
        public string Reason { get; set; }
        public string QMS { get; set; }
        public string Status { get; set; }
        public string ListDept { get; set; }

        public string CreateDep { get; set; }
        public string CreateBy { get; set; }
        public string CreateName { get; set; }
        public DateTime CreateDate { get; set; }
        public bool? Approve3{ get; set; }
        public bool? Approve1 { get; set; }
        public bool? Approve2 { get; set; }
        public bool HasApproved { get; set; }
        public bool HasPending { get; set; }
        public bool HasRejected { get; set; }

    }
    public class DocumentCoreItem
    {
        public long ID { get; set; }
        public string Item { get; set; }

    }
    public class ListUserApprove
    {
        public string Name { get; set; }
        public string CodeId {  get; set; } 
        public string UserName { get; set; }
    }
    public class CountPending
    {
        public int CountTBP { get; set; }
        public int CountComment { get; set; }
        public string TbpID { get; set; }
    }
    public class ViewTbpPending
    {
        public string TbpCode { get; set; }
        public string Name { get; set; }
        public string ImgPer {  get; set; }
        public string DepPer {  get; set; }
        public int TotalPending {  get; set; }
        public int TotalPendingComment { get; set; }
    }
}
