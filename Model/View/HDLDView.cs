using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class HDLDView1
    {
        public string ID { get; set; }
        public string IDPer { get; set; }
        public string NamePer { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TypeH { get; set; }
    }
    public class HDLDDetail
    {
        public string ID { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TypeH { get; set; }
        public decimal BasicS { get; set; }
        public decimal PerformanceS { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string DiaChi { get; set; }
        public string SoCMND { get; set; }
        public DateTime? NgayCap { get; set; }
        public string NoiCap { get; set; }
        public string ChucVu { get; set; }

    }



}

