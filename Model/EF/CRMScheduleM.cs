namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMScheduleM")]
    public partial class CRMScheduleM
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public long IDCon { get; set; }
        public string IDPIC { get; set; }
        public DateTime Date1 { get; set; }
        public string Note { get; set; }
        public string Location { get; set; }
        public string Website { get; set; }
        public string LinkFile { get; set; }
        public DateTime Time { get; set; }   
        public int? PCustomer { get; set; }
        public int? Gift { get; set; }
        public int? BookRes { get; set; }
        public int? BookDish { get; set; }

        public string Customer1 { get; set; }
        public string Note1 { get; set; }
        public string Customer2 { get; set; }
        public string Note2 { get; set; }
        public string Customer3 { get; set; }
        public string Note3 { get; set; }
        public string Customer4 { get; set; }
        public string Note4 { get; set; }
        public string Customer5 { get; set; }
        public string Note5 { get; set; }
        public string Customer6 { get; set; }
        public string Note6 { get; set; }

        public string Employee1 { get; set; }
        public string Task1 { get; set; }
        public string Employee2 { get; set; }
        public string Task2 { get; set; }
        public string Employee3 { get; set; }
        public string Task3 { get; set; }
        public string Employee4 { get; set; }
        public string Task4 { get; set; }
        public string Employee5 { get; set; }
        public string Task5 { get; set; }
        public string Employee6 { get; set; }
        public string Task6 { get; set; }
        public string Employee7 { get; set; }
        public string Task7 { get; set; }
        public string Employee8 { get; set; }
        public string Task8 { get; set; }
        public string Employee9 { get; set; }
        public string Task9 { get; set; }
        public string Employee10 { get; set; }
        public string Task10 { get; set; }
    }

    public class ScheduleM01
    {
        public long ID { get; set; }
        public string CustomerName { get; set; }
        public string Action { get; set; }
        public string ContactName { get; set; }
        public string IDPIC { get; set; }
        public DateTime Date1 { get; set; }
    }

}

