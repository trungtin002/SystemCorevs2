namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CRMContact")]
    public partial class CRMContact
    {
        public long ID { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string Name { get; set; }
        public long IDCus { get; set; }
        public string IDPIC { get; set; }
        public string Function { get; set; }
        public string Email { get; set; }
        public string Interest { get; set; }
        public DateTime? Birthday { get; set; }
        public string Note { get; set; }
        public string Phone { get; set; }
        public string Image { get; set; }
    }
    public  class Contact01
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
}

