namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ItemSimilar")]
    public partial class ItemSimilar
    {
        [Key]
        public long ID { get; set; }
        public string ItemID1 { get; set; }
      
        public string ItemID2 { get; set; }
        
        public string TypeS { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
        public string ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public bool Status { get; set; }
        public string DocGroupID { get; set; }
    }
    public class ItemSimilarIndex
    {      
        public long ID { get; set; }
        public string ItemID1 { get; set; }      
        public string ItemID2 { get; set; }
        public string ItemName1 { get; set; }
        public string ItemName2 { get; set; }
        public string TypeS { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
    }
    public class ItemSimilarList
    {
        public string ID { get; set; }
        public string ID2 {  get; set; }
        public string Name { get; set; }
    }
    public class ItemSimilarApprove
    {
        public long ID { get; set; }
        public string ItemID1 { get; set; }
        public string ItemID2 { get; set; }
        public string ItemName1 { get; set; }
        public string ItemName2 { get; set; }
        public string TypeS { get; set; }
        public bool Status { get; set; }
        public string ModifyBy { get; set; }
        public DateTime ModifyDate { get; set; }
    }
    public partial class ItemSimilarPending
    {
        public long ID { get; set; }
        public string ItemID1 { get; set; }
        public string ItemID2 { get; set; }  
        public string TypeS { get; set; }
        public string ModifyBy { get; set; }
        public string ModifyByName { get; set; }    
        public string ModifyByImage { get; set; }
        public string ModifyByGroup { get; set; }    
        public DateTime ModifyDate { get; set; }
        public string ApproveBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public bool Status { get; set; }
        public string DocGroupID { get; set; }
    }
}
