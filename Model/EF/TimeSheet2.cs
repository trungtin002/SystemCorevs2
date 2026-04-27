namespace Model.EF
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TimeSheet2")]
    public partial class TimeSheet2
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Month { get; set; }
        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Year { get; set; }
        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]        
        public string PerID { get; set; }
        public string Name { get; set; }

        public string DayA1 { get; set; }
        public string DayA2 { get; set; }
        public string DayA3 { get; set; }
        public string DayA4 { get; set; }
        public string DayA5 { get; set; }
        public string DayA6 { get; set; }
        public string DayA7 { get; set; }
        public string DayA8 { get; set; }
        public string DayA9 { get; set; }
        public string DayA10 { get; set; }
        public string DayA11 { get; set; }
        public string DayA12 { get; set; }
        public string DayA13 { get; set; }
        public string DayA14 { get; set; }
        public string DayA15 { get; set; }
        public string DayA16 { get; set; }
        public string DayA17 { get; set; }
        public string DayA18 { get; set; }
        public string DayA19 { get; set; }
        public string DayA20 { get; set; }
        public string DayA21 { get; set; }
        public string DayA22 { get; set; }
        public string DayA23 { get; set; }
        public string DayA24 { get; set; }
        public string DayA25 { get; set; }
        public string DayA26 { get; set; }
        public string DayA27 { get; set; }
        public string DayA28 { get; set; }
        public string DayA29 { get; set; }
        public string DayA30 { get; set; }
        public string DayA31 { get; set; }
        public string DayB1 { get; set; }
        public string DayB2 { get; set; }
        public string DayB3 { get; set; }
        public string DayB4 { get; set; }
        public string DayB5 { get; set; }
        public string DayB6 { get; set; }
        public string DayB7 { get; set; }
        public string DayB8 { get; set; }
        public string DayB9 { get; set; }
        public string DayB10 { get; set; }
        public string DayB11 { get; set; }
        public string DayB12 { get; set; }
        public string DayB13 { get; set; }
        public string DayB14 { get; set; }
        public string DayB15 { get; set; }
        public string DayB16 { get; set; }
        public string DayB17 { get; set; }
        public string DayB18 { get; set; }
        public string DayB19 { get; set; }
        public string DayB20 { get; set; }
        public string DayB21 { get; set; }
        public string DayB22 { get; set; }
        public string DayB23 { get; set; }
        public string DayB24 { get; set; }
        public string DayB25 { get; set; }
        public string DayB26 { get; set; }
        public string DayB27 { get; set; }
        public string DayB28 { get; set; }
        public string DayB29 { get; set; }
        public string DayB30 { get; set; }
        public string DayB31 { get; set; }

    }
  

}
