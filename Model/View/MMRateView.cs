using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class MMRate1
    {
        public long ID { get; set; }
        public string UserRated { get; set; }
        public DateTime CreateDate{ get; set; }
        public int SumPoint { get; set; }
    }
    public class MMRate2
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int CountRated { get; set; }
        public int CountRating { get; set; }
        public int SumPoint { get; set; }
    }



}

