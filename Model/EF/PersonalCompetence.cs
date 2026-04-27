namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("PersonalCompetence")]
    public partial class PersonalCompetence
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string IDPer { get; set; }
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long IDCom { get; set; }
        public long? IDEdu { get; set; }
        public int LevelS { get; set; }
        public int Point { get; set; }
        public DateTime? CompleteDate { get; set; }
    }
}
