namespace Model.EF
{
    using Org.BouncyCastle.Bcpg.OpenPgp;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    using System.Xml;

    [Table("DocumentCoreOfficial")]
    public partial class DocumentCoreOfficial
    {
        public long ID { get; set; }
        public long? GroupID { get; set; }
        public string ItemID { get; set; }
        public string ReasonType { get; set; }
        public string Description { get; set; }
        public string LinkFile { get; set; }
        public string LinkFile2 { get; set; }
        public string LinkFileOrigin { get; set; }
        public string Tag { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        //thêm trường dữ liệu
        public DateTime PromulgateDate { get; set; }
        //thêm trường dữ liệu
        public DateTime? ExpriedDate { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }
        public long CoreID { get; set; }
        public string Permission1 { get; set; }
        public string Permission2 { get; set; }
        public string Permission3 { get; set; }
        public bool ViewAll { get; set; }
        public bool DownPDF { get; set; }
        public string DocCode { get; set; }
        public string TypeDrawing { get; set; }
        public bool Publish { get; set; }
    }
    public class DocumentCoreOfficialIndex
    {
        public long ID { get; set; }
        public string GroupName { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string ReasonType { get; set; }
        public string Version { get; set; }
        public DateTime PromulgateDate { get; set; }
        public DateTime? ExpriedDate { get; set; }
        public string Desc { get; set; }
        public string LinkFile { get; set; }
        public string Tag { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public long CoreID { get; set; }
        public string TypeFile { get; set; }
        public string DocCode { get; set; }
        public bool DownPDF { get; set; }

    }
    public class DocumentCoreOfficialList
    {
        public long ID { get; set; }
        public string GroupName { get; set; }
        public long? GroupID { get; set; }
        public long? DID { get; set; }
        public string Desciption { get; set; }
        public string ReasonDes { get; set; }
        public string DocCode { get; set; }
        public string Version { get; set; }
        public string Status { get; set; }
        public DateTime PromulgateDate { get; set; }
        public DateTime? ExpriedDate { get; set; }
        public string CreateDep { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string ApproveName3 { get; set; }
        public string Approve3 { get; set; }

    }
    public class DocumentCoreOfficialDoc
    {
        public long ID { get; set; }
        public string Status { get; set; }
        public string ReasonType { get; set; }
        public string ReasonDes { get; set; }
        public string Version { get; set; }
        public string DocCode { get; set; }
        public string Description { get; set; }
        public string CreateBy { get; set; }
        public string CreateByDoc { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime CreateDateDoc { get; set; }
        public DateTime? PromulgateDate { get; set; }
        public DateTime? ExpriedDate { get; set; }
    }
    public class DocumentCoreOfficialDocItem
    {
        public long ID { get; set; }
        public string Type3 { get; set; }
        public int QtyDoc { get; set; }
    }
    public class DocumentCoreOfficialReport
    {
        public string Dep { get; set; }
        public int Month { get; set; }
        public int QtyNew { get; set; }
        public int QtyUpdate { get; set; }
        public int QtyReissued { get; set; }
        public int QtyRequest { get; set; }
        public int QtyPublic { get; set; }

    }
    public class DocumentCoreOfficialListItem
    {
        public long ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string ItemID2 { get; set; }
        public string GroupName { get; set; }
    }
    public class DocumentCoreOfficialEdit
    {
        public string Version { get; set; }
        public string Status { get; set; }
        public string ReasonType { get; set; }
        public long? GroupID { get; set; }
        public long ID { get; set; }

        public string ItemID { get; set; }
        public string TypeDrawing { get; set; }
        public string Origin { get; set; }
        public string Description { get; set; }
        public string LinkFile { get; set; }
        public string LinkFile2 { get; set; }
        public string LinkFileOrigin { get; set; }
        public string Tag { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        //thêm trường dữ liệu
        public DateTime PromulgateDate { get; set; }
        //thêm trường dữ liệu
        public DateTime? ExpriedDate { get; set; }
        public long CoreID { get; set; }
        public string Permission1 { get; set; }
        public string Permission2 { get; set; }
        public string Permission3 { get; set; }
        public bool ViewAll { get; set; }
        public bool DownPDF { get; set; }
        public string DocCode { get; set; }
        public bool Publish { get; set; }
    }
    public class DocumentCOPDF
    {
        public long IDDoc { get; set; }
        public string DocCode { get; set; }
        public string Description { get; set; }
        public string Version { get; set; }
        public string GroupName { get; set; }
    }
    public class DocumentCoreOfficialSimilar
    {
        public string ItemId { get; set; }
        public List<long> GroupIds { get; set; }
    }
}
