namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ProjectMember")]
    public partial class ProjectMember
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long IDPro { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string IDUse{ get; set; }
        public bool Write { get; set; }
    }
    public  class ProjectMemberInfo
    {
        public long IDPro { get; set; }
        public string Username { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string PerGroup { get; set; }
        public bool Write { get; set; }
    }
}
