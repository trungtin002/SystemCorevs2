using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    public class SCar1
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
        public string CarName { get; set; }
        public string Reason { get; set; }
        public string Route { get; set; }
        public bool Approval1 { get; set; }
        public bool Approval2 { get; set; }   
    }
    public class SCar2
    {
        public long ID { get; set; }
        public string Createby { get; set; }
        public string PerApp { get; set; }
        public string Color { get; set; }
        public bool Approval { get; set; }
        public DateTime TimeTo { get; set; }
        public DateTime TimeFrom { get; set; }
    }

    public class FullSCar
    {
        public ProposalSCar item { get; set; }
        public DateTime date { get; set; }
        public string time1 { get; set; }
        public string time2 { get; set; }

        public FullSCar(ProposalSCar fitem)
        {
            item = fitem;
        }
        public FullSCar()
        {
            item = null;
        }
        public FullSCar GetDetail(long id)
        {
            var full = new FullSCar();
            var dao1 = new ProposalSCarDao();        
            var fitem = dao1.ViewDetail(id);
           
            full.item = fitem;
            full.item.ID = id;
            full.date = fitem.TimeFrom;
            full.time1 = fitem.TimeFrom.ToString("HH:mm.f");
            full.time2 = fitem.TimeTo.ToString("HH:mm.f");
            return  full;
        }

        
    }
   
}

