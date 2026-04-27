namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("User")]
    public partial class User
    {
        [Key]
        [StringLength(50)]
        public string Username { get; set; }

        [StringLength(50)]
        public string Password { get; set; }

        [StringLength(250)]
        public string FullName { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string Phone { get; set; }

        public DateTime? CreateDate { get; set; }

        public bool Status { get; set; }
        public bool IsMM { get; set; }

        public long DeID { get; set; }

        [StringLength(50)]
        public string Level { get; set; }
        public string CodeID { get; set; }
        public string BossPer { get; set; }
        public bool OffMail { get; set; }
        public string MyFriend { get; set; }
        public string Token { get; set; }
    }
    public class UserAPI
    {
        public string Name { get; set; }
        public string CodeID { get; set; }
        public string Username { get; set; }
        public string Img { get; set; }
    }
}
