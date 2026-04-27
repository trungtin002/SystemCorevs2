using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class Device1
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string SerialCode1 { get; set; }
        public string SerialCode2 { get; set; }
        public string QRCode { get; set; }
        public string Type { get; set; }
        public DateTime? DateofPur { get; set; }
        public string Status { get; set; }
        public string PerID { get; set; }
        public string ItemCode { get; set; }
        public int Rank { get; set; }
    }
    public class DeviceHandover1
    {
        public long ID { get; set; }
        public long DevID { get; set; }
        public DateTime DeliveryDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string PerName { get; set; }
        public string PerID { get; set; }
        public string Model { get; set; }
        public string SerialCode1 { get; set; }
        public string SerialCode2 { get; set; }
        public string DeviceName { get; set; }
        public bool Status { get; set; }
        public bool StatusPer { get; set; }

    }
    public class Device3
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string SerialCode1 { get; set; }
        public string SerialCode2 { get; set; }
        public string Type { get; set; }
        public DateTime? DateofPur { get; set; }
        public string Status { get; set; }
        public string PerID { get; set; }
        public string PerName { get; set; }
        public string PerDept { get; set; }
        public string PerDateHOV { get; set; }
        public string PerStatus { get; set; }
        public string ItemCode { get; set; }
        public string GroupDevice { get; set; }
        public string Owner { get; set; }
    }


    public class DeviceFix1
    {
        public long ID { get; set; }
        public long DeviceID { get; set; }
        public string DeviceName { get; set; }
        public string Model { get; set; }
        public DateTime FixDate { get; set; }
        public string CreateBy { get; set; }
        public string StatusQuo { get; set; }
        public int Time { get; set; }

    }
    public class Device4
    {
        public long ID { get; set; }
        public string Model { get; set; }
        public string SerialCode1 { get; set; }
        public string SerialCode2 { get; set; }
        public string OwnerID { get; set; }
        public string OwnerName { get; set; }
        public int Rank { get; set; }
      
    }
    public class Device5
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
        public string SerialCode { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public string Position { get; set; }
        public bool mained { get; set; }

    }
    public class Device6
    {
        public long IDCate { get; set; }
        public long IDDev { get; set; }
        public string NameDevice { get; set; }
        public string Model { get; set; }
        public string SerialCode { get; set; }
        public string Type { get; set; }
        public string Position { get; set; }
        public string NameCate { get; set; }
        public int Cycle { get; set; }
        public string maxDate { get; set; }

    }
    public class Device7
    {
        public long IDCate { get; set; }
        public long IDDev { get; set; }
        public string NameDevice { get; set; }
        public string Model { get; set; }
        public string NameCate { get; set; }
        public string TypeDevice { get; set; }
        public int Cycle { get; set; }
    }
    public class CMMSPlan7
    {
        public long IDCate { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public int Status { get; set; }

    }

}
