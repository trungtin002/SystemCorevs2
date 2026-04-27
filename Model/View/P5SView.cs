using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class IndexArea
    {
        public long AreaID { get; set; }
        public string Owner { get; set; }
        public string OwnerImg { get; set; }
        public string DateCheck { get; set; }
        public string Name { get; set; }
        public string OwnerFullName { get; set; }
        public int slDefect { get; set; }
        public int slDefect3 { get; set; }
        public int sumDefect { get; set; }
        public double cuPoint { get; set; }

    }
    public class IndexPoint
    {
        public long ID { get; set; }
        public long AreaID { get; set; }
        public string ArearName { get; set; }
        public long ZoneID { get; set; }
        public string ZoneName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int S1 { get; set; }
        public int S2 { get; set; }
        public int S3 { get; set; }
        public int SumDefect { get; set; }
    }
    public class IndexCheck
    {
        public long ID { get; set; }
        public long AreaID { get; set; }
        public string ArearName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public double Point { get; set; }
        public int SumDefect { get; set; }
    }
    public class IndexDefect
    {
        public long ID { get; set; }
        public long AreaID { get; set; }
        public string ArearName { get; set; }
        public long ZoneID { get; set; }
        public string ZoneName { get; set; }
        public long TypeID { get; set; }
        public string TypeName { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Note { get; set; }
        public string Img { get; set; }
        public string Img2 { get; set; }
        public string Solution { get; set; }
        public bool Status { get; set; }
        public bool Deadlined { get; set; }
        public bool Fixed { get; set; }
        public bool Checked { get; set; }

    }
    public class P5SPointDefect
    {
        public long ZoneID { get; set; }
        public long DefectID { get; set; }
        public bool Checked { get; set; }
        public string Note { get; set; }
        public string Img { get; set; }

    }
    public class P5SPointList
    {
        public long item { get; set; }
        public List<P5SPointDefect> detail { get; set; }
    }




}

