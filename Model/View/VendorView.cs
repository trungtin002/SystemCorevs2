using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class Vendor1
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string AccountCode { get; set; }
        public string Phone { get; set; }
        public string Mail { get; set; }
        public bool Status { get; set; }
    }
    public class Vendor2
    {
        public string ID { get; set; }
        public string Name { get; set; }
    }
    public class Vendor3
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
    public class Vendor4
    {
        public long ID { get; set; }
        public string MaterialName { get; set; }
        public double Quatity { get; set; }
        public decimal? Price { get; set; }
        public DateTime? ExpectedDate { get; set; }
        public DateTime? ImportDate { get; set; }
    }



}

