namespace Model.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("HDLDType")]
    public partial class HDLDType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [StringLength(250)]
        public string Name { get; set; }

        [StringLength(500)]
        public string ContractFile { get; set; }

        [StringLength(500)]
        public string AppendixFile { get; set; }

        [StringLength(50)]
        public string SignerID { get; set; }

        [StringLength(250)]
        public string SignerName { get; set; }

        public long? PositionID { get; set; }

        [StringLength(250)]
        public string PositionName { get; set; }

        public bool IsLabor { get; set; }

        public bool Status { get; set; }
    }
}
