using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class CheckCa
    {
        public string empID { get; set; }
        public string empName { get; set; }
        public string Ca { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
    }
    public class PRView1
    {
        public string NameStop { get; set; }
        public int ValueSum { get; set; }
        public int ValueCount { get; set; }
    }
    public class TimeLine1
    {
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Tooltip { get; set; }
        public string Status { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
    public class Calendar1
    {
        public long? ID1 { get; set; }
        public string ID2 { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public DateTime Datetime1 { get; set; }
        public DateTime Datetime2 { get; set; }
        public string Status { get; set; }
    }
    public class CaInfo
    {
        public string Ca { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
    }
    public class CaInfo2
    {
        public string MaNV { get; set; }
        public string Ca { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
    }
    public partial class CheckInfo2
    {
        public string MaNV { get; set; }
        public DateTime punch_time { get; set; }
        public string area_alias { get; set; }
    }

    public partial class CheckInfo3
    {
        public string MaNV { get; set; }
        public DateTime day_time { get; set; }
        public DateTime punch_time { get; set; }
        public string area_alias { get; set; }
    }
    public class Dropdownlist1
    {
         public long ID { get; set; }
        public string Name { get; set; }
        public Dropdownlist1(long aid, string aname)
        {
            ID = aid;
            Name = aname;
        }
        public Dropdownlist1()
        {
            ID = 0;
            Name = "";
        }
    }
     public class Dropdownlist2
     {
         public string ID { get; set; }
         public string Name { get; set; }
     }
     public class Dropdownlist5
     {
         public long ID { get; set; }
         public string Name { get; set; }

     }
    public class Dropdownlist9
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

    }
    public class ListString
     {
         public List<string> chuoi { get; set; }
     }
     public class Dropdownlist3
     {
         public string Image { get; set; }
         public string Name { get; set; }

     }
     public class Dropdownlist4
     {
         public string user { get; set; }
         public string Image { get; set; }
         public string Name { get; set; }

     }
     public class Dropdownlist6
     {
         public string ItemId { get; set; }
         public string ItemName { get; set; }
         public string UnitId { get; set; }
     }
    public class ItemPhoneXK1
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string UnitId { get; set; }
        public string listLot { get; set; }
        public string listLoc { get; set; }
    }
    public class Dropdownlist7
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string UnitId { get; set; }
        public string Type2 { get; set; }
        public string Status { get; set; }
    }
    public class IntStr
    {
        public string strs { get; set; }
        public int ints { get; set; }
        public IntStr(string chuoi, int so)
        {
            strs = chuoi;
            ints = so;
        }
    }
    public class IntStr2
    {
        public string str1s { get; set; }
        public string str2s { get; set; }
        public int ints { get; set; }
        public IntStr2(string chuoi1,string chuoi2, int so)
        {
            str1s = chuoi1;
            str2s = chuoi2;
            ints = so;
        }
    }
    public class BaseView1
     {
         public long I1 { get; set; }
         public string S1 { get; set; }
         public string S2 { get; set; }
         public string S3 { get; set; }
         public BaseView1(long i1, string s1, string s2, string s3)
        {
            I1 = i1;
            S1 = s1;
            S2 = s2;
            S3 = s3;
        }
         public BaseView1()
         {
             I1 = 0;
             S1 = "";
             S2 = "";
             S3 = "";
         }
     }
     public class BaseView2
     {
         public decimal D1 { get; set; }     
         public string S1 { get; set; }            
         public string S2 { get; set; }
         public BaseView2(decimal d1, string s1, string s2)
         {
             D1 = d1;
             S1 = s1;
             S2 = s2;
         }
         public BaseView2()
         {
             D1 = 0;
             S1 = "";
             S2 = "";
         }
     }
    public class BaseView3
    {
        public double D1 { get; set; }
        public string S1 { get; set; }
        public string S2 { get; set; }
        public BaseView3(double d1, string s1, string s2)
        {
            D1 = d1;
            S1 = s1;
            S2 = s2;
        }
        public BaseView3()
        {
            D1 = 0;
            S1 = "";
            S2 = "";
        }
    }
    public class BaseView4
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
    }
    public class LongInt
    {
        public long ID { get; set; }      
        public int Value { get; set; }
    }
    public class ListBaseView4
    {
        public List<BaseView4> item { get; set; }
       
    }
    public class BaseView5
    {
        public string str1 { get; set; }
        public string str2 { get; set; }
        public string str3 { get; set; }
    }
    public class BaseUserPermission1
    {
        public long ID { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Access { get; set; }
    }
    public class listName
     {
         public string Name { get; set; }

     }
     public class eAppointmentMail
     {
         public string FromMail { set; get; }
         public string Name { set; get; }
         public string Email { set; get; }
         public string Location { set; get; }
         public DateTime StartDate { set; get; }
         public DateTime EndDate { set; get; }
         public string Subject { set; get; }
         public string Body { set; get; }
     }
    public class meetingMail
    {
        public string FromMail { set; get; }
        public string Name { set; get; }
        public string Email { set; get; }
        public string Location { set; get; }
        public DateTime StartDate { set; get; }
        public DateTime EndDate { set; get; }
        public string Subject { set; get; }
        public string Body { set; get; }
        public string UID { set; get; }
        public string Method { set; get; }
    }
    public class PersonalGR1
     {
         public PersonalGroup gr { get; set; }
         public long value1 { get; set; }
     }
    public class Material01
    {
        public string ItemID { set; get; }
        public string ItemName { set; get; }
        public string Unit { set; get; }
        public double Quantity1 { set; get; }
        public double Quantity2 { set; get; }
        public double Ratio { set; get; }
    }
    public class POBase1
    {
        public long POID { get; set; }
        public int POLine { get; set; }
        public double Qty { get; set; }
        public List<GRNBase1> GRNinfo { get; set; }
        public List<WHReceivedBase1> WHinfo { get; set; }
    }
    public class GRNBase1
    {
        public long GRNID { get; set; }
        public int GRNLine { get; set; }
        public double Qty{ get; set; }
        public DateTime ShipDate { get; set; }
    }
    public class WHReceivedBase1
    {
        public long TransID { get; set; }
        public double Qty { get; set; }
        public DateTime ShipDate { get; set; }
    }
    public class WHReceivedBase2
    {
        public long TransID { get; set; }
        public double Qty { get; set; }
        public DateTime ShipDate { get; set; }
    }
    public class MaterialMultiJOB
    {
        public string listJobID { get; set; }
        public List<Material01> listMaterial { get; set; }
        public MaterialMultiJOB(string flistjob, List<Material01> flistmal)
        {
            listJobID = flistjob;
            listMaterial = flistmal;
        }
        public MaterialMultiJOB()
        {
            listJobID = null;
            listMaterial = null;
        }
    }
    public class RecordMaterialPIndex
    {
        public long ID { get; set; }
        public string WCID { get; set; }
        public string WCName { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string LotID { get; set; }
        public string Note { get; set; }

    }
}
