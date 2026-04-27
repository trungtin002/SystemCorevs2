namespace Model.EF
{
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TimeSheet")]
    public partial class TimeSheet
    {
        public long ID { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public string Data { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string EditBy { get; set; }
        public DateTime EditDate { get; set; }
    }
    //public class Parent
    //{
    //    public string Key { set; get; }
    //    public List<Child> Value { set; get; }
    //}
    //public class Child
    //{
    //    public string Value { set; get; }
    //}

}
