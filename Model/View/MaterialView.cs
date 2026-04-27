using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class MaterialView1
    {
        public long ID { get; set; }
        public string Name { get; set; }
    }
    public class ListMaterialUsed    {

        public string linkpre { get; set; }
        public List<MaterialUsed> detail { get; set; }
        public ListMaterialUsed(string flink, List<MaterialUsed> fdetail)
        {
            linkpre = flink;
            detail = fdetail;
        }
        public ListMaterialUsed()
        {
            detail = null;
        }
        public ListMaterialUsed GetDetail(string flink, string lType, string lID)
        {

            var full = new ListMaterialUsed();
            var dao = new MaterialUsedDao();
            var fdetail = dao.ListDetail(lType,lID);
            full.linkpre = flink;
            full.detail = fdetail;
            return full;
        }
    }


}

