using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class DictionaryView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Des1 { get; set; }
        public string Cate { get; set; }
        public string CreateBy { get; set; }
        public DateTime ModifyDate { get; set; }

    }
}
