using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Model.EF
{
    [Table("CILDevice")]
    public partial class CILDevice
    {
        [Key] 
        public long Id { get; set; }
        public string Factory {  get; set; }
        public string Line {  get; set; }
        public string DeviceName { get; set; }
        public string FileCIL { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public class CILDevice1
    {
        public IEnumerable<CILDevice> Devices { get; set; }
        public CILDevice cilDevice { get; set; }
    }
}
