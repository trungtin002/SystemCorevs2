using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Model.Code
{
    [Serializable]
    public class UserLogin
    {
        public string UserName { set; get; }
        public string UserID { set; get; }
        public long DeID { set; get; }
        public string Level { set; get; }
        public string UserName2 { set; get; }
        public string Level2 { set; get; }
    }
}