using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class MoldIndex1
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Product { get; set; }
        public int Cavity { get; set; }
        public string Customer { get; set; }
        public int Year { get; set; }
        public bool Status { get; set; }
    }



}

