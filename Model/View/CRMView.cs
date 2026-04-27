using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Model.EF;
using Model.Dao;

namespace Model.View
{
    
     public class Contact01
     {
         public long ID { get; set; }
         public string Name { get; set; }
         public string CusName { get; set; }
         public string IDPIC { get; set; }
         public string Function { get; set; }
         public string Email { get; set; }
         public string Phone { get; set; }
         public string Image { get; set; }
     }
     public class Restaurant01
     {
         public long ID { get; set; }
         public string Name { get; set; }
         public string Type { get; set; }
         public string District { get; set; }
         public string City { get; set; }
         public string Cost { get; set; }
         public string Note { get; set; }
     }
     public class HisExchange01
     {
         public long ID { get; set; }
         public string ContactName { get; set; }
         public string CustomerName { get; set; }
         public DateTime Date1 { get; set; }
         public string Purpose { get; set; }
         public string Member { get; set; }
     }
     public class Customer01
     {
         public long ID { get; set; }
         public string Name { get; set; }
         public string FullName { get; set; }
         public string CodeERP { get; set; }
         public string Logo { get; set; }
     }
     public class Revenue01
     {
         public long ID { get; set; }
         public string CustomerName { get; set; }
         public decimal MoldSale { get; set; }
         public decimal PartSale { get; set; }
         public string Product { get; set; }
         public string IDPIC { get; set; }
         public DateTime? Date1 { get; set; }
     }
     public class ScheduleM01
     {
         public long ID { get; set; }
         public string ContactName { get; set; }
         public string CustomerName { get; set; }
         public DateTime Date1 { get; set; }
         public string Action { get; set; }
         public string IDPIC { get; set; }
     }
    public class CRM01
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime? FinishPlanDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public string Owner { get; set; }
    
    }
    public class CRMDetail01
    {
        public long ID { get; set; }
        public string OperName { get; set; }        
        public DateTime CreatetDate { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime? FinishDate { get; set; }
        public string Owner { get; set; }
    }
    public class CRMDetail02
    {
        public string IDOper { get; set; }
        public string OperName { get; set; }
        public int Quantity { get; set; }
        public int? SumTime { get; set; }
        public DateTime StartDate { get; set; }        
    }


}
