using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class ProposalToMaterialView1
    {
        public long ID { get; set; }
        public string FullName { get; set; }
        public string CreateBy { get; set; }
        public string Image { get; set; }
        public string Reason { get; set; }
        public string Department { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime Deadline { get; set; }
        public bool HODApproval { get; set; }
        public bool BOSSApproval { get; set; }
        public bool Finished { get; set; }
        public bool Status { get; set; }
        public string Type { get; set; }
    }
    public class MRViewStatus2
    {
        public long MRID { get; set; }
        public int MRLine { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public bool MRApprove { get; set; }
        public double QtyMR { get; set; }
        public DateTime MRCreateDate { get; set; }
        public DateTime MRDeadline { get; set; }
        public string MRCreateBy { get; set; }
        public List<WHReceivedBase1> WRinfo1 { get; set; }
        public List<WHReceivedBase1> WRinfo2 { get; set; }


    }
    public class ProposalToMaterialView5
    {
        public long ID { get; set; }
        public long No { get; set; }
        public string MaterialID { get; set; }
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public string Note { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string TypeC { get; set; }
        public string Cost1 { get; set; }
        public string Cost2 { get; set; }
        public Decimal? Price { get; set; }


    }
    public class MRToWHView
    {
        public long MRID { get; set; }
        public int MRLine { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime Deadline { get; set; }
        public string Reason { get; set; }
        public string Note { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public double QtyRequest { get; set; }
        public double QtyTranfer { get; set; }
        public double QtyNOTReceived { get; set; }

    }
    public class MRToWHReport01
    {
        public long MRID { get; set; }
        public int MRLine { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime Deadline { get; set; }
        public string Reason { get; set; }
        public string Note { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string UM { get; set; }
        public double QtyRequest { get; set; }
        public double? QtyTranfer { get; set; }
        public double? QtyReceived { get; set; }

    }
    public class MRToWHPhoneView
    {
        public long MRID { get; set; }
        public int MRLine { get; set; }
        public string Note { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string ItemImage { get; set; }
        public string UM { get; set; }
        public double QtyRequest { get; set; }
        public double QtyTranfer { get; set; }
        public double QtyNOTReceived { get; set; }

    }
   


}
