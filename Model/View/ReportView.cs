using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Model.View
{
    public class Report1
    {
        public string Name { get; set; }
        public long Value { get; set; }
        public Report1()
        {
            Name = null;
            Value = 0;
        }
        public Report1(string name, long value)
        {
            Name = name; 
            Value = value;
        }
    }
    public class Report2
    {
        public string Name { get; set; }
        public long Value1 { get; set; }
        public long Value2 { get; set; }
    }
    public class Report3
    {
        public string Name { get; set; }
        public long Value2 { get; set; }
        public long Value3 { get; set; }
        public Report3(string name, long value2, long value3)
        {
            Name = name; 
            Value2 = value2;
            Value3 = value3;
        }
        public Report3()
        {
            Name = null;

            Value2 = 0;
            Value3 = 0;
        }
    }
    public class Report4
    {
        public string Name { get; set; }
        public long Value1 { get; set; }
        public long Value2 { get; set; }
        public long Value3 { get; set; }
        public long Value4 { get; set; }
        public long Value5 { get; set; }
        public long Value6 { get; set; }
        public Report4()
        {
            Name = null;
            Value1 = 0; Value2 = 0; Value3 = 0; Value4 = 0; Value5 = 0; Value6 = 0;
        }
        public Report4(string name, long value1, long value2, long value3, long value4, long value5, long value6)
        {
            Name = name;
            Value1 = value1; Value2 = value2; Value3 = value3; Value4 = value4; Value5 = value5; Value6 = value6;
        }
    }
    public class Report5
    {
        public string Name { get; set; }
        public double Value1 { get; set; }
        public string Name2 { get; set; }
         public Report5()
        {
            Name = null;
            Value1 = 0;
            Name2 = null;
        }
    }

    public class Report6
    {
        public DateTime Name { get; set; }
        public double Value1 { get; set; }
        public double Value2 { get; set; }
    }
    public class Report7
    {
        public string Name { get; set; }
        public double Value1 { get; set; }
        public string Name2 { get; set; }
        public string Name3 { get; set; }
        public Report7()
        {
            Name = null;
            Value1 = 0;
            Name2 = null;
            Name3 = null;
        }
    }
    public class Report8
    {
        public long Name { get; set; }
        public long Value { get; set; }
        public Report8()
        {
            Name = 999999;
            Value = 0;
        }
        public Report8(long name, long value)
        {
            Name = name;
            Value = value;
        }
    }
    public class Report88
    {
        public long ID { get; set; }
        public long? IDParent { get; set; }
        public string Name { get; set; }
        public long Value1 { get; set; }
        public long Value2 { get; set; }
        public long Value3 { get; set; }
        public long Value4 { get; set; }
        public long Value5 { get; set; }
        public long Value6 { get; set; }
        public long Value7 { get; set; }
        public Report88()
        {
            ID = 999999;
            IDParent = null;
            Name = "";
            Value1 = 0;
            Value2 = 0;
            Value3 = 0;
            Value4 = 0;
            Value5 = 0;
            Value6 = 0;
            Value7 = 0;

        }

    }
    public class Report9
    {
        public string Name1 { get; set; }
        public string Name2 { get; set; }
        public decimal Value2 { get; set; }
        public decimal Value3 { get; set; }
        public Report9(string name1,string name2, int value2, int value3)
        {
            Name1 = name1;
            Name2 = name2;
            Value2 = value2;
            Value3 = value3;
        }
        public Report9()
        {
            Name1 = null;
            Name2 = null;
            Value2 = 0;
            Value3 = 0;
        }
    }
    public class Report10
    {
        public string Name { get; set; }
        public double Value1 { get; set; }
        public double Value2 { get; set; }
    }
}
