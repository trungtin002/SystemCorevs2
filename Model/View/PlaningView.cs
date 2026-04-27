using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class PlaningView1
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; }
        public string Line { get; set; }
        public double SumOKOUT { get; set; }
        public double SumOKQC { get; set; }
        public double SumNG { get; set; }
        public double? InfoA9 { get; set; }
        public List<Report5> SLModeNG { get; set; }
        public long BOMID10 { get; set; }
        public long BOMID20 { get; set; }
        public long PTMID10 { get; set; }
        public long PTMID20 { get; set; }
        public string ItemImg { get; set; }
        public bool ConfirmStatus { get; set; }
        public bool ConfirmStatus1 { get; set; }
        public bool ConfirmStatus2 { get; set; }
        public DateTime? SXDate { get; set; }

    }
    public class PlaningCompare1
    {
        public string PlanID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string MaterialID { get; set; }
        public string MaterialName { get; set; }
        public string MaterialUnit { get; set; }
        public int Quantity { get; set; }
        public string Oper { get; set; }
        public string Line { get; set; }
        public double SumOKNG { get; set; }
        public double QtyNVLBOM { get; set; }
        public double QtyNVLReal { get; set; }
        //public PlaningCompare1(string sPlanID, string sItemID, string sItemName, string sMaterialID, string sMaterialName, string sMaterialUnit, int sQuantity, string sOper, string sLine, double sSumOKNG, double sQtyNVLBOM, double sQtyNVLReal)
        //{
        //    PlanID = sPlanID;
        //    ItemID = sItemID;
        //    ItemName = sItemName;
        //    MaterialID = sMaterialID;
        //    MaterialName = sMaterialName;
        //    MaterialUnit = sMaterialUnit;
        //    Quantity = sQuantity;
        //    Oper = sOper;
        //    Line = sLine;
        //    SumOKNG = sSumOKNG;
        //    QtyNVLBOM = sQtyNVLBOM;
        //    QtyNVLReal = sQtyNVLReal;
        //}

    }
    public class QCReDetail1
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }       
        public string Type { get; set; }
        public DateTime? SXDate { get; set; }
        public double SumOKQC { get; set; }
        public double SumNG { get; set; }
        public double? InfoA9 { get; set; }
        public List<Report5> SLModeNG { get; set; }

    }
    public class PlaningView2
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public long BOMID { get; set; }
    }
    public class PlaningViewPhoi
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public long BOMID { get; set; }
        public double SumSX { get; set; }
        public List<RecordMaterial1> listPhoi { get; set; }
        public int countPhoi { get; set; }
    }
    public class PlaningView3
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public double SumOKOUT { get; set; }
        public double SumOKQC { get; set; }
        public double SumNGQC { get; set; }
        public bool ConfirmQC { get; set; }

    }
    public class PlaningViewCNC
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public string Note { get; set; }
        public double SumOKQC { get; set; }
        public bool ConfirmQC { get; set; }

    }
    public class PlaningView4
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
    }
    public class PlaningView5
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Quantity { get; set; }
        public string Line { get; set; }
        public string LineName { get; set; }
        public decimal SumOKOUT { get; set; }
        public decimal SumOKQC { get; set; }
        public decimal SumNG { get; set; }
        public long PTMID { get; set; }
        public int JOBTAG { get; set; }
        public bool ConfirmStatus { get; set; }
        public string Description { get; set; }
        public double? InfoA9 { get; set; }
        public string ItemImg { get; set; }
    }
    public class PlaningView6
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public string ItemImg { get; set; }
        public IEnumerable<Dropdownlist5> BOMOper1 { get; set; }
        public IEnumerable<Dropdownlist5> BOMOper2 { get; set; }

        public long? BomID10 { get; set; }
        public long? BomID20 { get; set; }

    }
    public class FullPlaningView1
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public double SumOK { get; set; }
        public double SumNG { get; set; }
        public string Step { get; set; }

    }
    public partial class Planing2
    {
        public string ID { get; set; }
        public string ItemID { get; set; }
        public int Quantity { get; set; }
        public string Line { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Note { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        public string linkLine { get; set; }
        public string linkStart { get; set; }
        public string linkEnd { get; set; }

    }

    public partial class LPlaningC
    {

        public string Line { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Note { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        public string linkLine { get; set; }
        public string linkStart { get; set; }
        public string linkEnd { get; set; }
        public List<string> ItemID { get; set; }
        public List<int> Quantity { get; set; }

    }
    public partial class PlaningC
    {
        public string ID { get; set; }
        public string Line { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Note { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }
        //public string linkLine { get; set; }
        //public string linkStart { get; set; }
        //public string linkEnd { get; set; }
        public string ItemID { get; set; }
        public int Quantity { get; set; }
        public string Type { get; set; }

    }
    public class PlaningDetail1
    {
        public Planing job { get; set; }
        public List<BOMItem> dsOperation { get; set; }
        public List<BOMItemDetail> dsMaterial { get; set; }
        public PlaningDetail1(Planing jb, List<BOMItem> foper, List<BOMItemDetail> fmatl)
        {
            job = jb;
            dsOperation = foper;
            dsMaterial = fmatl;
        }
        public PlaningDetail1()
        {
            job = null;
            dsOperation = null;
            dsMaterial = null;
        }
        public PlaningDetail1 GetDetail(string idjob)
        {
            var full = new PlaningDetail1();
            var dao = new PlaningDao();
            var dao2 = new BOMItemDao();
            var dao3 = new BOMItemDetailDao();
            List<BOMItemDetail> dsNVL = new List<BOMItemDetail>();

            full.job = dao.ViewDetail(idjob);
            full.dsOperation = dao2.ListBomJob(idjob).ToList();
            foreach(var item in full.dsOperation)
            {
                var tem = dao3.ListID(item.ID);
                dsNVL=dsNVL.Concat(tem).ToList();
            }
            full.dsMaterial = dsNVL;
            return full;
        }
    }

}